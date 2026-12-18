using BossMod.Autorotation;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using RebornMaterial;
using System.IO;
using System.Threading;

namespace BossMod.RebornUI;

public sealed class PlanEditorWindow : RebornPanelWindow
{
    private sealed class LoadProgress
    {
        public float Value;
    }

    private static readonly M3Tab[] _tabs =
    [
        new("타임라인", FontAwesomeIcon.Stream, Tooltip: "전투 타임라인에서 쿨다운 기술의 시간을 끌어서 조정합니다."),
        new("기믹별 표", FontAwesomeIcon.Table, Tooltip: "기믹별 행과 쿨다운별 열을 표시합니다. 셀을 클릭하여 기술을 배치하거나 제거합니다.")
    ];
    private static readonly string[] _executorLabels = ["자동", "BossMod", "Rotation Solver Reborn"];
    private static readonly M3DialogAction[] _deleteActions = [new("취소"), new("삭제", M3ButtonStyle.Danger, FontAwesomeIcon.Trash)];
    private static readonly M3DialogAction[] _closeActions = [new("취소"), new("취소하고 닫기", M3ButtonStyle.Danger, FontAwesomeIcon.Trash), new("저장 후 닫기", M3ButtonStyle.Filled, FontAwesomeIcon.Save)];
    private static readonly WindowSizeConstraints _constraints = new() { MinimumSize = new(900, 500), MaximumSize = new(10000, 10000) };

    private readonly PlanDatabase _db;
    private Plan _original;
    private readonly StateMachine _stateMachine;
    private readonly Timeline _timeline = new();
    private readonly ColumnStateMachineBranch _colStates;
    private readonly CooldownPlannerColumns _planner;
    private readonly PlanSheetView _sheet;
    private readonly BossModuleRegistry.Info? _info;
    private readonly string _encounterName;
    private readonly LoadProgress _replayProgress = new();
    private Task<Replay>? _replayLoad;
    private CancellationTokenSource? _replayCancel;
    private string _replayFile = "";
    private Replay.Encounter? _replayEncounter;
    private List<FileInfo>? _replayFiles;
    private string _status = "";
    private M3Severity _statusSeverity;
    private int _tab;
    private bool _helpExpanded;
    private StateMachineTree.Node? _quickAddNode;
    private bool _openQuickAdd;
    private bool _openDelete;
    private bool _openClose;

    public PlanEditorWindow(PlanDatabase db, Plan plan, StateMachine sm) : base($"Cooldown plan###planeditor{plan.Guid}", "BMR - Cooldown Plan Editor", new(1400, 900), _constraints, true)
    {
        _db = db;
        _original = plan;
        _stateMachine = sm;
        _info = BossModuleRegistry.FindByType(plan.Encounter);
        _encounterName = _info is { NameID: not 0 } ? ModuleViewer.BNpcName(_info.NameID) : plan.Encounter.Name;

        var tree = new StateMachineTree(sm);
        var phaseBranches = new List<int>(new int[tree.Phases.Count]);
        _colStates = _timeline.Columns.Add(new ColumnStateMachineBranch(_timeline, tree, phaseBranches) { TextDisplay = ColumnStateMachine.NodeTextDisplay.Name, DrawUnnamedNodes = false, ShowPhaseLabels = true });
        _planner = _timeline.Columns.Add(new CooldownPlannerColumns(plan.MakeClone(), _timeline, tree, phaseBranches, true, [], default));
        _colStates.NodeIssue = _planner.NodeIssue;
        _colStates.NodeClicked = RequestQuickAdd;
        _sheet = new(db, _planner, RequestQuickAdd);

        _timeline.MinTime = -30;
        _timeline.MaxTime = tree.TotalMaxTime;
    }

    protected override void Dispose(bool disposing)
    {
        _replayCancel?.Cancel();
        base.Dispose(disposing);
    }

    protected override string Title => $"Cooldown plan: {(_planner.Plan.Name.Length > 0 ? _planner.Plan.Name : "Unnamed plan")}";

    protected override (string Text, Vector4? Color) Status
        => ($"{_encounterName} - {_planner.Plan.Class} - level {_planner.Plan.Level}{(_planner.Modified ? " - unsaved changes" : "")}", _planner.Modified ? M3.Scheme.Warning : null);

    protected override void OnCloseRequested()
    {
        if (_planner.Modified)
        {
            _openClose = true;
            Restore();
            return;
        }
        base.OnCloseRequested();
    }

    public override void PreOpenCheck()
    {
        RespectCloseHotkey = !_planner.Modified;
        WindowName = $"Cooldown plan: {_planner.Plan.Name} - {_encounterName} ({_planner.Plan.Class}){(_planner.Modified ? " *" : "")}###planeditor{_original.Guid}";
    }

    protected override void DrawContents()
    {
        if (ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
        {
            _planner.HandleShortcuts(_tab == 1 ? () => _sheet.HoveredPressTime : null);
        }
        UpdateReplayLoad();

        DrawActions();
        DrawStatus();

        var clicked = M3Navigation.Tabs("##views", _tabs, _tab);
        if (clicked >= 0)
        {
            _tab = clicked;
        }
        ImGui.Dummy(new(0, M3.Space1));

        var inspectorWidth = 400 * M3.Scale;
        var avail = ImGui.GetContentRegionAvail();
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        using (var child = ImRaii.Child("##main", new(MathF.Max(100, avail.X - inspectorWidth - spacing), avail.Y), false, _tab == 1 ? ImGuiWindowFlags.None : ImGuiWindowFlags.HorizontalScrollbar))
        {
            if (child)
            {
                DrawMainView();
            }
        }
        ImGui.SameLine(0, spacing);
        using (var child = ImRaii.Child("##inspector", new(inspectorWidth, avail.Y)))
        {
            if (child)
            {
                DrawInspector();
            }
        }

        DrawQuickAddMenu();
        DrawDeleteDialog();
        DrawCloseDialog();
    }

    private void DrawCloseDialog()
    {
        if (_openClose)
        {
            M3Dialog.Open("##confirmclose");
            _openClose = false;
        }
        using var dialog = M3Dialog.Begin("##confirmclose", "저장하지 않고 닫으시겠습니까?", $"'{_planner.Plan.Name}' has changes that haven't been saved.", FontAwesomeIcon.ExclamationTriangle, 420f);
        if (!dialog.IsOpen)
        {
            return;
        }
        switch (M3Dialog.Actions(_closeActions))
        {
            case 1:
                IsOpen = false;
                break;
            case 2:
                Save();
                IsOpen = false;
                break;
        }
    }

    private void DrawActions()
    {
        if (M3Widgets.Button("##save", "저장", M3ButtonStyle.Filled, FontAwesomeIcon.Save, enabled: _planner.Modified, tooltip: "계획을 저장합니다. 다음 전투 시작 시 적용합니다."))
        {
            Save();
        }
        ImGui.SameLine();
        if (M3Widgets.Button("##revert", "되돌리기", M3ButtonStyle.Text, FontAwesomeIcon.UndoAlt, enabled: _planner.Modified, tooltip: "마지막 저장 이후의 모든 변경 사항을 취소합니다."))
        {
            _planner.Reset(_original.MakeClone());
        }
        ImGui.SameLine();
        if (M3Widgets.IconButton("##undo", FontAwesomeIcon.Undo, "실행 취소 (Ctrl+Z)", enabled: _planner.CanUndo))
        {
            _planner.Undo();
        }
        ImGui.SameLine();
        if (M3Widgets.IconButton("##redo", FontAwesomeIcon.Redo, "다시 실행 (Ctrl+Y)", enabled: _planner.CanRedo))
        {
            _planner.Redo();
        }

        ImGui.SameLine(0, M3.Space3);
        if (M3Widgets.Button("##starter", "기본 생존기 배치", M3ButtonStyle.Tonal, FontAwesomeIcon.Magic, tooltip: "생존기가 배치되지 않은 광역 공격에 직업별 생존기를 추가합니다. 탱커는 탱크 버스터에도 적용합니다."))
        {
            var added = _planner.AddStarterEntries();
            SetStatus(added > 0 ? $"Placed {added} cooldowns on uncovered raid-wides and tank-busters" : "Nothing to add: every mechanic the job can mitigate is already covered, or the job has no mitigation tracks", added > 0 ? M3Severity.Success : M3Severity.Info);
        }
        ImGui.SameLine();
        if (M3Widgets.Button("##replay", "리플레이와 비교", M3ButtonStyle.Tonal, FontAwesomeIcon.History, tooltip: "녹화된 전투의 기술 사용 기록을 계획 옆에 표시합니다."))
        {
            _replayFiles = null;
            M3Menu.Open("##replays");
        }
        DrawReplayMenu();
        ImGui.SameLine();
        if (M3Widgets.Button("##replaytimings", "리플레이 시간 사용", M3ButtonStyle.Outlined, FontAwesomeIcon.Stopwatch, enabled: _replayEncounter != null, tooltip: _replayEncounter != null ? "페이즈 길이를 로드한 리플레이에 맞춥니다." : "먼저 리플레이를 불러오세요."))
        {
            ApplyReplayTimings();
        }
        ImGui.SameLine();
        if (M3Widgets.Button("##party", "파티 보기", M3ButtonStyle.Outlined, FontAwesomeIcon.Users, tooltip: "이 전투에 대한 모든 직업의 활성 계획을 나란히 읽기 전용으로 표시합니다."))
        {
            _ = new PlanPartyWindow(_db, _planner.Plan.MakeClone(), _stateMachine);
        }

        ImGui.SameLine(0, M3.Space3);
        if (M3Widgets.Button("##tracks", "기술 항목", M3ButtonStyle.Outlined, FontAwesomeIcon.LayerGroup, tooltip: "현재 계획에 표시되는 모듈을 추가하거나 제거합니다."))
        {
            M3Menu.Open("##modules");
        }
        DrawModulesMenu();
        ImGui.SameLine();
        if (M3Widgets.Button("##columns", "열", M3ButtonStyle.Outlined, FontAwesomeIcon.Columns, tooltip: "타임라인에서 개별 기술 열을 표시하거나 숨깁니다."))
        {
            M3Menu.Open("##columns");
        }
        DrawColumnsMenu();

        ImGui.SameLine(MathF.Max(ImGui.GetCursorPosX(), ImGui.GetContentRegionMax().X - ImGui.GetFrameHeight()));
        if (M3Widgets.IconButton("##more", FontAwesomeIcon.EllipsisV, "Share, import or delete"))
        {
            M3Menu.Open("##more");
        }
        DrawMoreMenu();
    }

    private void DrawStatus()
    {
        ImGui.Dummy(new(0, M3.Space1));
        if (_planner.UncoveredCount == 0 && _planner.IssueCount == 0)
        {
            M3Widgets.Pill("##ok", "문제 없음", M3.Scheme.Success, FontAwesomeIcon.CheckCircle);
        }
        else
        {
            if (_planner.UncoveredCount > 0)
            {
                M3Widgets.Pill("##uncovered", $"{_planner.UncoveredCount} mechanics without mitigation", M3.Scheme.Error, FontAwesomeIcon.ExclamationCircle, "Raid-wides (and tank-busters for tanks) with nothing planned; they have red rings on the timeline and 'none' in the sheet");
            }
            if (_planner.IssueCount > 0)
            {
                if (_planner.UncoveredCount > 0)
                {
                    ImGui.SameLine();
                }
                M3Widgets.Pill("##issues", $"{_planner.IssueCount} entries with warnings", M3.Scheme.Warning, FontAwesomeIcon.ExclamationTriangle, "재사용 대기시간이 끝나기 전이거나 계획의 레벨보다 높은 기술은 빨간 테두리로 표시합니다.");
            }
        }

        if (_replayLoad != null)
        {
            ImGui.SameLine(0, M3.Space3);
            ImGui.AlignTextToFramePadding();
            M3Text.Draw($"Loading {_replayFile}...", M3TextStyle.Muted);
            ImGui.SameLine();
            M3Widgets.LinearProgress(new(160 * M3.Scale, 4 * M3.Scale), _replayProgress.Value);
        }
        else if (_status.Length > 0)
        {
            ImGui.SameLine(0, M3.Space3);
            ImGui.AlignTextToFramePadding();
            M3Text.Draw(_status, _statusSeverity switch
            {
                M3Severity.Error => M3TextStyle.Error,
                M3Severity.Warning => M3TextStyle.Warning,
                M3Severity.Success => M3TextStyle.Success,
                _ => M3TextStyle.Muted
            });
        }
        ImGui.Dummy(new(0, M3.Space1));
    }

    private void SetStatus(string text, M3Severity severity = M3Severity.Info)
    {
        _status = text;
        _statusSeverity = severity;
    }

    private void DrawMainView()
    {
        if (_tab == 1)
        {
            _sheet.Draw();
            return;
        }
        _timeline.MaxTime = _colStates.Tree.TotalMaxTime;
        _timeline.Draw();
    }

    private void DrawInspector()
    {
        using (var card = M3Card.Begin("selection", "선택한 항목", FontAwesomeIcon.MousePointer, M3.Scheme.Primary))
        {
            DrawSelection();
        }
        using (var card = M3Card.Begin("plan", "Plan", FontAwesomeIcon.ClipboardList, M3.Scheme.Secondary))
        {
            DrawPlanSettings();
        }
        using (var card = M3Card.Begin("phases", "페이즈", FontAwesomeIcon.ListOl, M3.Scheme.Tertiary, subtitle: "페이즈의 예상 길이와 표시할 기믹 순서"))
        {
            DrawPhases();
        }
        using (var card = M3ExpandableCard.Begin("help", "편집기 사용 방법", ref _helpExpanded, FontAwesomeIcon.QuestionCircle))
        {
            if (card.Expanded)
            {
                DrawHelp();
            }
        }
    }

    private void DrawSelection()
    {
        var selection = _planner.Selection;
        if (selection.Count == 0)
        {
            M3Text.Draw("항목을 클릭하여 편집하거나 기술 열을 끌어서 생성합니다. 기믹을 클릭하면 해당 쿨다운 기술을 추가합니다.", M3TextStyle.Muted, true);
            return;
        }

        if (selection.Count > 1)
        {
            M3Text.Draw($"{selection.Count} entries selected", M3TextStyle.Title);
            ImGui.Dummy(new(0, M3.Space1));
            if (M3Widgets.Button("##dupmany", "Duplicate", M3ButtonStyle.Tonal, FontAwesomeIcon.Copy))
            {
                _planner.DuplicateSelection();
            }
            ImGui.SameLine();
            if (M3Widgets.Button("##disablemany", "Disable", M3ButtonStyle.Outlined, FontAwesomeIcon.EyeSlash))
            {
                _planner.SetSelectionDisabled(true);
            }
            ImGui.SameLine();
            if (M3Widgets.Button("##enablemany", "Enable", M3ButtonStyle.Outlined, FontAwesomeIcon.Eye))
            {
                _planner.SetSelectionDisabled(false);
            }
            ImGui.SameLine();
            if (M3Widgets.Button("##deletemany", "삭제", M3ButtonStyle.Danger, FontAwesomeIcon.Trash))
            {
                _planner.DeleteSelection();
            }
            return;
        }

        var (track, element) = selection[0];
        M3Text.Draw(track.Describe(element), M3TextStyle.Title);
        if (element.Issue != null)
        {
            M3Text.Draw(element.Issue, M3TextStyle.Warning, true);
        }
        ImGui.Dummy(new(0, M3.Space1));
        PlanEntryEditor.Draw(track, element);
        ImGui.Dummy(new(0, M3.Space1));
        if (M3Widgets.Button("##dup", "Duplicate", M3ButtonStyle.Tonal, FontAwesomeIcon.Copy, tooltip: "Ctrl+D"))
        {
            _planner.DuplicateSelection();
        }
        ImGui.SameLine();
        if (M3Widgets.Button("##delete", "삭제", M3ButtonStyle.Danger, FontAwesomeIcon.Trash, tooltip: "Delete 키"))
        {
            _planner.DeleteSelection();
        }
    }

    private void DrawPlanSettings()
    {
        var plan = _planner.Plan;
        var width = ImGui.GetContentRegionAvail().X;
        M3Text.Draw("Name", M3TextStyle.Label);
        if (M3TextField.Draw("##name", "계획 이름", ref plan.Name, width))
        {
            _planner.NotifyPlanChanged();
        }

        ImGui.Dummy(new(0, M3.Space1));
        M3Text.Draw("계획된 기술 실행 주체", M3TextStyle.Label);
        ImGui.SameLine();
        M3Widgets.HelpMarker("계획된 기술은 한 플러그인에서 실행합니다.\n자동: RSR 자동 전투가 켜져 있으면 RSR, 그 외에는 BMR이 실행합니다.\nBossMod: BMR이 직접 기술을 실행합니다.\nRotation Solver Reborn: BMR은 IPC로 기술 정보를 전달합니다.");
        var executor = (int)plan.Executor;
        if (M3Widgets.Combo("##executor", ref executor, _executorLabels, width))
        {
            plan.Executor = (PlanExecutor)executor;
            _planner.NotifyPlanChanged();
        }
    }

    private void DrawPhases()
    {
        var tree = _planner.Tree;
        var fieldWidth = M3Widgets.NumberFieldWidth("0000.0", true, "s");
        for (var i = 0; i < tree.Phases.Count; ++i)
        {
            var phase = tree.Phases[i];
            using var id = ImRaii.PushId(i);
            ImGui.AlignTextToFramePadding();
            M3Text.Draw(phase.Name.Length > 0 ? phase.Name : $"Phase {i + 1}");
            ImGui.SameLine(MathF.Max(ImGui.GetCursorPosX(), ImGui.GetContentRegionAvail().X + ImGui.GetCursorPosX() - fieldWidth));
            var duration = phase.Duration;
            if (M3Widgets.NumberField("##duration", ref duration, fieldWidth, 1f, 0f, phase.MaxTime, "%.1f", "s"))
            {
                _planner.SetPhaseDuration(i, duration);
            }

            var branches = phase.StartingNode.NumBranches;
            if (branches > 1)
            {
                var segments = new M3Segment[branches];
                for (var b = 0; b < branches; ++b)
                {
                    segments[b] = new($"Order {(char)('A' + b)}", Tooltip: "이 페이즈에는 여러 기믹 순서가 있습니다. 표시할 순서를 선택하세요.");
                }
                var picked = M3Widgets.SegmentedButtons("##branch", segments, _planner.PhaseBranches[i], ImGui.GetContentRegionAvail().X);
                if (picked >= 0 && picked != _planner.PhaseBranches[i])
                {
                    _planner.SetPhaseBranch(i, picked);
                }
            }
        }
    }

    private static void DrawHelp()
    {
        M3Text.Bullet("기믹을 클릭하여 직전에 사용할 쿨다운 기술을 추가합니다.");
        M3Text.Bullet("Timeline: drag in a track to create an entry, drag an entry to move it (it snaps to mechanics; hold Alt to place it freely) and drag its bottom edge to resize the window.");
        M3Text.Bullet("클릭하여 선택하고 Ctrl+클릭으로 여러 항목을 선택합니다. 우클릭으로 비활성화하고 Shift+우클릭으로 삭제합니다.");
        M3Text.Bullet("Ctrl+Z / Ctrl+Y undo and redo, Ctrl+C / Ctrl+V copy and paste at the mouse, Ctrl+D duplicates, Delete removes the selection.");
        M3Text.Bullet("Mechanic sheet: a dot is a cooldown pressed for that mechanic, a line means one pressed earlier is still active, and a grey cell means the action would still be on cooldown. Click a cell to add or remove, Ctrl+click to select, right-click for other options. Ctrl+V pastes before the mechanic under the mouse.");
        M3Text.Bullet("주황색 모서리는 RSR에서 읽을 수 없는 항목을 표시합니다. BMR이 계획된 기술을 실행하는 경우에만 사용됩니다.");
    }

    private void RequestQuickAdd(StateMachineTree.Node node)
    {
        _quickAddNode = node;
        _openQuickAdd = true;
    }

    private void DrawQuickAddMenu()
    {
        if (_openQuickAdd)
        {
            M3Menu.Open("##quickadd");
            _openQuickAdd = false;
        }
        using var menu = M3Menu.Begin("##quickadd");
        if (!menu.IsOpen || _quickAddNode == null)
        {
            return;
        }

        var node = _quickAddNode;
        var hit = _planner.Tree.Phases[node.PhaseID].StartTime + node.Time;
        var name = node.State.Name.Length > 0 ? node.State.Name : $"state {node.State.ID:X}";
        M3Menu.Heading($"Before '{name}'{ColumnStateMachine.HintTags(node.State.EndHint)} at {hit:f1}s");

        var anySuggested = false;
        foreach (var cols in _planner.StrategyColumns)
        {
            foreach (var col in cols)
            {
                for (var oi = 1; oi < col.Config.Options.Count; ++oi)
                {
                    var opt = col.Config.Options[oi];
                    if (col.Level < opt.MinLevel || col.Level > opt.MaxLevel || !MitigationCatalog.Covers(MitigationCatalog.Classify(col.Config, oi), node.State.EndHint, _planner.Plan.Class))
                    {
                        continue;
                    }
                    anySuggested = true;
                    if (M3Menu.Item($"##s{col.GetHashCode()}_{oi}", $"{col.Config.UIName}: {opt.UIName}", FontAwesomeIcon.ShieldAlt))
                    {
                        _planner.AddForMechanic(col, oi, node);
                    }
                }
            }
        }
        if (!anySuggested)
        {
            M3Text.Draw("이 기믹에 제안할 생존기가 없습니다.", M3TextStyle.Faint);
        }

        M3Menu.Divider();
        var modules = _planner.StrategyColumns;
        for (var mi = 0; mi < modules.Count; ++mi)
        {
            if (modules[mi].Count == 0)
            {
                continue;
            }
            using var sub = M3Menu.BeginSub($"##m{mi}", _planner.ModuleName(mi));
            if (!sub.IsOpen)
            {
                continue;
            }
            foreach (var col in modules[mi])
            {
                for (var oi = 1; oi < col.Config.Options.Count; ++oi)
                {
                    var opt = col.Config.Options[oi];
                    if (col.Level >= opt.MinLevel && col.Level <= opt.MaxLevel && M3Menu.Item($"##a{col.GetHashCode()}_{oi}", $"{col.Config.UIName}: {opt.UIName}"))
                    {
                        _planner.AddForMechanic(col, oi, node);
                    }
                }
            }
        }
    }

    private void DrawModulesMenu()
    {
        using var menu = M3Menu.Begin("##modules");
        if (!menu.IsOpen)
        {
            return;
        }

        var plan = _planner.Plan;
        Action? post = null;
        M3Menu.Heading("현재 계획 포함 항목 (Shift 키를 누르면 제거)");
        var shift = ImGui.GetIO().KeyShift;
        for (var i = 0; i < plan.Modules.Count; ++i)
        {
            var m = plan.Modules[i];
            using var id = ImRaii.PushId(i);
            var index = i;
            var canUp = i > 0 && plan.Modules[i - 1].Definition.Order == m.Definition.Order;
            var canDown = i < plan.Modules.Count - 1 && plan.Modules[i + 1].Definition.Order == m.Definition.Order;
            if (M3Widgets.IconButton("##up", FontAwesomeIcon.ArrowUp, "위로 이동", enabled: canUp))
            {
                post += () => _planner.SwapModules(index, false);
            }
            ImGui.SameLine();
            if (M3Widgets.IconButton("##down", FontAwesomeIcon.ArrowDown, "아래로 이동", enabled: canDown))
            {
                post += () => _planner.SwapModules(index, true);
            }
            ImGui.SameLine();
            var added = true;
            if (M3Widgets.LabeledCheckbox(m.Definition.DisplayName, ref added, shift, tooltip: shift ? null : "제거하려면 Shift 키를 누르세요.") && !added)
            {
                post += () => _planner.RemoveModule(index);
            }
            DescribeOnHover(m.Type, m.Definition);
        }

        M3Menu.Divider();
        M3Menu.Heading("Available");
        foreach (var (mt, m) in RotationModuleRegistry.Modules)
        {
            if (m.Definition.RelatedBossModule != null && m.Definition.RelatedBossModule != plan.Encounter || !m.Definition.Classes[(int)plan.Class] || plan.Modules.Exists(pm => pm.Type == mt))
            {
                continue;
            }
            var added = false;
            var type = mt;
            var entry = m;
            if (M3Widgets.LabeledCheckbox(m.Definition.DisplayName, ref added) && added)
            {
                post += () => _planner.AddModule(type, entry);
            }
            DescribeOnHover(mt, m.Definition);
        }
        post?.Invoke();
    }

    private static void DescribeOnHover(Type type, RotationModuleDefinition definition)
    {
        if (!ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            return;
        }
        using var tooltip = ImRaii.Tooltip();
        if (tooltip.Alive)
        {
            UIRotationModule.DescribeModule(type, definition);
        }
    }

    private void DrawColumnsMenu()
    {
        using var menu = M3Menu.Begin("##columns");
        if (!menu.IsOpen)
        {
            return;
        }
        var modules = _planner.StrategyColumns;
        for (var mi = 0; mi < modules.Count; ++mi)
        {
            using var sub = M3Menu.BeginSub($"##c{mi}", _planner.ModuleName(mi));
            if (!sub.IsOpen)
            {
                continue;
            }
            foreach (var col in modules[mi])
            {
                var visible = CooldownPlannerColumns.IsTrackVisible(col);
                if (M3Widgets.LabeledCheckbox(col.Name, ref visible))
                {
                    _planner.SetTrackVisible(col, visible);
                }
            }
        }
    }

    private void DrawMoreMenu()
    {
        using var menu = M3Menu.Begin("##more");
        if (!menu.IsOpen)
        {
            return;
        }
        if (M3Menu.Item("##share", "공유 문자열 복사", FontAwesomeIcon.ShareAlt, tooltip: "다른 플레이어가 쿨다운 계획 페이지에서 가져올 수 있는 짧은 문자열"))
        {
            ImGui.SetClipboardText(PlanShare.Encode(_planner.Plan));
            SetStatus("공유 문자열을 클립보드에 복사했습니다.", M3Severity.Success);
        }
        if (M3Menu.Item("##json", "JSON 복사", FontAwesomeIcon.Code))
        {
            ImGui.SetClipboardText(PlanShare.EncodeJson(_planner.Plan));
            SetStatus("계획 JSON을 클립보드에 복사했습니다.", M3Severity.Success);
        }
        if (M3Menu.Item("##paste", "클립보드에서 가져와 교체", FontAwesomeIcon.Paste, tooltip: "클립보드의 공유 문자열 또는 JSON으로 계획을 교체합니다. 실행 취소로 복원할 수 있습니다."))
        {
            var error = _planner.ImportFromClipboard();
            SetStatus(error ?? "클립보드의 계획으로 교체했습니다.", error != null ? M3Severity.Error : M3Severity.Success);
        }
        M3Menu.Divider();
        if (M3Menu.Item("##deleteplan", "계획 삭제...", FontAwesomeIcon.Trash))
        {
            _openDelete = true;
        }
    }

    private void DrawDeleteDialog()
    {
        if (_openDelete)
        {
            M3Dialog.Open("##confirmdelete");
            _openDelete = false;
        }
        using var dialog = M3Dialog.Begin("##confirmdelete", "이 계획을 삭제하시겠습니까?", $"'{_original.Name}' for {_original.Class} will be removed from the plan database. This can't be undone.", FontAwesomeIcon.Trash);
        if (!dialog.IsOpen)
        {
            return;
        }
        if (M3Dialog.Actions(_deleteActions) == 1)
        {
            _db.ModifyPlan(_original, null);
            IsOpen = false;
        }
    }

    private void DrawReplayMenu()
    {
        using var menu = M3Menu.Begin("##replays");
        if (!menu.IsOpen)
        {
            return;
        }
        var dir = UIPlanDatabaseEditor.ReplayDirectory;
        if (dir == null || !dir.Exists)
        {
            M3Text.Draw("리플레이 폴더가 아직 없습니다. 먼저 해당 전투를 녹화하세요.", M3TextStyle.Muted);
            return;
        }
        if (_replayFiles == null)
        {
            List<FileInfo> files = [.. dir.EnumerateFiles("*.log", new EnumerationOptions { RecurseSubdirectories = true })];
            files.Sort((a, b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
            if (files.Count > 40)
            {
                files.RemoveRange(40, files.Count - 40);
            }
            _replayFiles = files;
        }
        if (_replayFiles.Count == 0)
        {
            M3Text.Draw("리플레이를 찾을 수 없습니다. 먼저 해당 전투를 녹화하세요.", M3TextStyle.Muted);
            return;
        }
        M3Menu.Heading("최근 리플레이");
        for (var i = 0; i < _replayFiles.Count; ++i)
        {
            var file = _replayFiles[i];
            if (M3Menu.Item($"##r{i}", Path.GetRelativePath(dir.FullName, file.FullName), FontAwesomeIcon.FileAlt, shortcut: file.LastWriteTime.ToString("g")))
            {
                StartReplayLoad(file);
            }
        }
    }

    private void StartReplayLoad(FileInfo file)
    {
        _replayCancel?.Cancel();
        _replayCancel = new();
        var token = _replayCancel.Token;
        _replayProgress.Value = 0;
        _replayFile = file.Name;
        var progress = _replayProgress;
        _replayLoad = Task.Run(() => ReplayParserLog.Parse(file.FullName, ref progress.Value, token), token);
    }

    private void UpdateReplayLoad()
    {
        if (_replayLoad is not { IsCompleted: true } task)
        {
            return;
        }
        _replayLoad = null;
        if (!task.IsCompletedSuccessfully)
        {
            SetStatus($"Couldn't load {_replayFile}", M3Severity.Error);
            return;
        }

        var replay = task.Result;
        Replay.Encounter? best = null;
        Replay.Participant? player = null;
        foreach (var enc in replay.Encounters)
        {
            if (enc.OID != _info?.PrimaryActorOID)
            {
                continue;
            }
            foreach (var (p, cls, _) in enc.PartyMembers)
            {
                if (cls == _planner.Plan.Class && (best == null || enc.Time.Duration > best.Time.Duration))
                {
                    best = enc;
                    player = p;
                }
            }
        }

        if (best == null || player == null)
        {
            SetStatus($"{_replayFile} has no pull of this fight with a {_planner.Plan.Class}", M3Severity.Warning);
            return;
        }

        _replayEncounter = best;
        List<Replay.Action> actions = [];
        foreach (var a in replay.EncounterActions(best))
        {
            if (a.Source == player)
            {
                actions.Add(a);
            }
        }
        _planner.SetComparison(actions, best.Time.Start);
        SetStatus($"Showing your casts (white dots on the timeline) from a {best.Time.Duration:f0}s pull in {_replayFile}", M3Severity.Success);
    }

    private void ApplyReplayTimings()
    {
        if (_replayEncounter == null)
        {
            return;
        }
        var durations = new List<float>(_colStates.Tree.Phases.Count);
        foreach (var p in _colStates.Tree.Phases)
        {
            durations.Add(p.Duration);
        }
        var phaseStart = _replayEncounter.Time.Start;
        List<Replay.EncounterPhase> phases = [.. _replayEncounter.Phases];
        phases.Sort((a, b) => a.ID.CompareTo(b.ID));
        foreach (var phase in phases)
        {
            if (phase.ID >= 0 && phase.ID < durations.Count)
            {
                durations[phase.ID] = (float)(phase.Exit - phaseStart).TotalSeconds;
            }
            phaseStart = phase.Exit;
        }
        _planner.ApplyPhaseDurations(durations);
        SetStatus("리플레이에 맞춰 페이즈 길이를 조정했습니다.", M3Severity.Success);
    }

    private void Save()
    {
        var newPlan = _planner.Plan.MakeClone();
        var stillStored = _db.GetPlans(_original.Encounter, _original.Class).Plans.Contains(_original);
        _db.ModifyPlan(stillStored ? _original : null, newPlan);
        _original = newPlan;
        _planner.Modified = false;
        SetStatus($"Saved '{newPlan.Name}'", M3Severity.Success);
    }
}
