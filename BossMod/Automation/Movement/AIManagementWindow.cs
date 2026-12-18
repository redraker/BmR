using Dalamud.Interface;
using RebornMaterial;

namespace BossMod.AI;

sealed class AIManagementWindow : UIWindow
{
    private static readonly AIConfig _config = Service.Config.Get<AIConfig>();
    private const string _windowID = "###AI debug window";
    private static readonly M3Segment[] _positionalSegments = [new("무관"), new("측면"), new("후면"), new("정면")];
    private static readonly M3Segment[] _modeSegments =
    [
        new("전체", FontAwesomeIcon.Running, "기믹을 회피하고 대상을 따라가며 지정한 방향을 잡습니다."),
        new("측후면만", FontAwesomeIcon.Crosshairs, "근접 거리에서 대상의 측면 또는 후면으로 이동합니다. 기믹을 회피하거나 대상을 따라가지는 않습니다."),
    ];

    private readonly AIManager _manager;
    private readonly EventSubscriptions _subscriptions;
    private bool _distancesExpanded;

    public AIManagementWindow(AIManager manager) : base(_windowID, false, new(100f, 100f))
    {
        WindowName = $"자동 이동: 꺼짐{_windowID}";
        _manager = manager;
        _subscriptions = new
        (
            _config.Modified.ExecuteAndSubscribe(() => IsOpen = _config.DrawUI)
        );
        RespectCloseHotkey = false;
    }

    protected override void Dispose(bool disposing)
    {
        _subscriptions.Dispose();
        base.Dispose(disposing);
    }

    public void SetVisible(bool vis)
    {
        if (_config.DrawUI != vis)
        {
            _config.DrawUI = vis;
            _config.Modified.Fire();
        }
    }

    public override void Draw()
    {
        if (M3.IsInitialized)
        {
            DrawThemed();
        }
    }

    public override void OnClose() => SetVisible(false);

    public void UpdateTitle() => WindowName = $"자동 이동: {(_manager.Beh != null ? "켜짐" : "꺼짐")}{_windowID}";

    private void DrawThemed()
    {
        var full = _config.MovementMode == AIMovementMode.Full;
        var positionalsUsed = !_config.FollowWrathDesiredPositional && (!full || _config.FollowTarget);
        var modified = false;

        AIControls.EnabledRow(_manager, false);
        modified |= AIControls.FollowRow(AIControls.Label(nameof(AIConfig.FollowSlot)), null, _config, _manager.WorldState);

        var mode = (int)_config.MovementMode;
        if (M3Widgets.RowSegmented($"{AIControls.Label(nameof(AIConfig.MovementMode))}###ai_mode", ref mode, _modeSegments) && mode != (int)_config.MovementMode)
        {
            _config.MovementMode = (AIMovementMode)mode;
            modified = true;
        }

        AIControls.PresetRow(_manager, null);

        M3Widgets.SectionLabel("빠른 전환");
        var flow = new M3Flow();
        modified |= ToggleChip(ref flow, "##ai_pause", "이동 일시 정지", FontAwesomeIcon.Pause, ref _config.ForbidMovement, nameof(AIConfig.ForbidMovement));
        modified |= ToggleChip(ref flow, "##ai_follow_target", "대상 따라가기", FontAwesomeIcon.Crosshairs, ref _config.FollowTarget, nameof(AIConfig.FollowTarget), full);
        modified |= ToggleChip(ref flow, "##ai_mounted", "탈것 탑승 중 대기", FontAwesomeIcon.Horse, ref _config.ForbidAIMovementMounted, nameof(AIConfig.ForbidAIMovementMounted));
        modified |= ToggleChip(ref flow, "##ai_actions", "기술 사용", FontAwesomeIcon.Bolt, ref _config.AllowActions, nameof(AIConfig.AllowActions));
        modified |= ToggleChip(ref flow, "##ai_manual_target", "수동 대상 지정", FontAwesomeIcon.MousePointer, ref _config.ManualTarget2, nameof(AIConfig.ManualTarget2));

        M3Widgets.SectionLabel("공격 방향");
        var positional = (int)_config.DesiredPositional;
        if (M3Widgets.RowSegmented($"{AIControls.Label(nameof(AIConfig.DesiredPositional))}###ai_positional", ref positional, _positionalSegments, enabled: positionalsUsed) && positional != (int)_config.DesiredPositional)
        {
            _config.DesiredPositional = (Positional)positional;
            modified = true;
        }
        modified |= M3Widgets.RowSwitch($"{AIControls.Label(nameof(AIConfig.FollowRSRDesiredPositional))}###ai_rsr", ref _config.FollowRSRDesiredPositional, enabled: positionalsUsed);
        modified |= M3Widgets.RowSwitch($"{AIControls.Label(nameof(AIConfig.FollowWrathDesiredPositional))}###ai_wrath", ref _config.FollowWrathDesiredPositional, AIControls.Tooltip(nameof(AIConfig.FollowWrathDesiredPositional)));
        if (_config.FollowWrathDesiredPositional)
        {
            var direction = _manager.WrathPositional switch { Positional.Flank => "측면", Positional.Rear => "후면", _ => "대기 중" };
            M3Text.Draw($"WrathCombo 측후면: {direction}", M3TextStyle.Label);
            modified |= M3Widgets.RowDragFloat($"{AIControls.Label(nameof(AIConfig.WrathPositionalEdgeBuffer))}###ai_wrath_buffer", ref _config.WrathPositionalEdgeBuffer, 0.5f, 2f, "%.1f y", AIControls.Tooltip(nameof(AIConfig.WrathPositionalEdgeBuffer)), step: 0.1f);
        }

        using (var card = M3ExpandableCard.Begin("ai_distances", "거리 및 타이밍", ref _distancesExpanded, FontAwesomeIcon.RulerHorizontal))
        {
            if (card.Expanded)
            {
                modified |= Slider(nameof(AIConfig.MaxDistanceToSlot), ref _config.MaxDistanceToSlot, 30f, "%.1f y", 0.1f, full);
                modified |= Slider(nameof(AIConfig.PreferredDistance), ref _config.PreferredDistance, 3f, "%.1f y", 0.1f, true);
                var delay = (float)_config.MoveDelay;
                if (Slider(nameof(AIConfig.MoveDelay), ref delay, 2f, "%.2f s", 0.05f, true))
                {
                    _config.MoveDelay = delay;
                    modified = true;
                }
                modified |= M3Widgets.RowSwitch($"{AIControls.Label(nameof(AIConfig.UseObstacleMaps))}###ai_obstacles", ref _config.UseObstacleMaps);
#if DEBUG
                modified |= M3Widgets.RowSwitch($"{AIControls.Label(nameof(AIConfig.UseNavReborn))}###ai_navreborn", ref _config.UseNavReborn, enabled: _config.UseObstacleMaps);
                M3Tooltip.Hovered(AIControls.Tooltip(nameof(AIConfig.UseNavReborn)));
#endif
                modified |= AIControls.DistanceThresholdRows(_config, full && _config.FollowTarget);
            }
        }

        M3Text.Draw(NavigationText(), M3TextStyle.Faint);

        if (modified)
        {
            _config.Modified.Fire();
        }
    }

    private static bool ToggleChip(ref M3Flow flow, string id, string label, FontAwesomeIcon icon, ref bool value, string field, bool enabled = true)
    {
        flow.Next(M3Widgets.ChipWidth(label, icon));
        if (!M3Widgets.Chip(id, label, value, icon, AIControls.Tooltip(field), enabled: enabled))
        {
            return false;
        }

        value = !value;
        return true;
    }

    private static bool Slider(string field, ref float value, float max, string format, float step, bool enabled)
        => M3Widgets.RowDragFloat($"{AIControls.Label(field)}###ai_{field}", ref value, 0f, max, format, enabled: enabled, step: step);

    private string NavigationText()
    {
        if (_manager.Controller.NaviTargetPos is not { } destination)
        {
            return "이동 중 아님";
        }

        var player = _manager.WorldState.Party.Player();
        return player != null
            ? $"{destination.X:f1}, {destination.Z:f1}(까지 {(destination - player.Position).Length():f1} y) 이동 중"
            : $"{destination.X:f1}, {destination.Z:f1}로 이동 중";
    }
}
