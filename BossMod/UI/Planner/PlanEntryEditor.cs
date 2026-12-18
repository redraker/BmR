using BossMod.Autorotation;
using RebornMaterial;

namespace BossMod.RebornUI;

public static class PlanEntryEditor
{
    private const string PriorityHelp = """
        Priority decides which candidate action BossMod presses first; use a base and add a small offset to order several actions.
        Very Low (1000): only when there is nothing else to press.
        Low (2000): won't delay any damage action.
        Medium (3000): next free oGCD slot, without delaying the GCD or important oGCDs.
        High (4000): next oGCD slot; won't delay the GCD but can break the rotation if used carelessly.
        Very High (5000): as soon as possible, delaying the GCD if needed.
        """;

    public static void Draw(ColumnPlannerTrack track, ColumnPlannerTrack.Element e)
    {
        var modified = false;
        switch (track)
        {
            case ColumnPlannerTrackStrategy strategy when e.Value is StrategyValueTrack value:
                M3Widgets.SectionLabel("Action");
                modified |= DrawOption(strategy, value);
                modified |= DrawTarget(value, strategy.Config.Options[value.Option].SupportedTargets, strategy.ModuleInfo);
                modified |= M3Widgets.RowText("메모", ref value.Comment, "툴팁에 표시할 메모", maxLength: 512);
                break;
            case ColumnPlannerTrackTarget target when e.Value is StrategyValueTrack value:
                M3Widgets.SectionLabel("Target");
                modified |= DrawTarget(value, ActionTargets.All, target.ModuleInfo);
                modified |= M3Widgets.RowText("메모", ref value.Comment, "툴팁에 표시할 메모", maxLength: 512);
                break;
        }

        M3Widgets.SectionLabel("Timing");
        modified |= DrawTiming(track, e);

        if (track is ColumnPlannerTrackStrategy && e.Value is StrategyValueTrack priorityValue)
        {
            M3Widgets.SectionLabel("Advanced");
            modified |= DrawPriority(priorityValue);
        }

        if (modified)
        {
            track.UpdateElement(e);
            track.Commit();
        }
    }

    private static bool DrawOption(ColumnPlannerTrackStrategy track, StrategyValueTrack value)
    {
        List<int> indices = [];
        List<string> labels = [];
        var current = -1;
        for (var i = 0; i < track.Config.Options.Count; ++i)
        {
            var opt = track.Config.Options[i];
            if (track.Level < opt.MinLevel || track.Level > opt.MaxLevel)
            {
                continue;
            }
            if (i == value.Option)
            {
                current = indices.Count;
            }
            indices.Add(i);
            labels.Add(opt.UIName);
        }
        if (current < 0)
        {
            current = indices.Count;
            indices.Add(value.Option);
            labels.Add($"{track.Config.Options[value.Option].UIName} (not available at level {track.Level})");
        }

        var selected = track.Config.Options[value.Option];
        var supporting = selected.Cooldown > 0 || selected.Effect > 0 ? $"Cooldown {selected.Cooldown:f0}s, effect {selected.Effect:f0}s" : null;
        if (!M3Widgets.RowCombo("Option", ref current, labels, supporting) || indices[current] == value.Option)
        {
            return false;
        }
        value.Option = indices[current];
        return true;
    }

    private static bool DrawTarget(StrategyValueTrack value, ActionTargets supported, BossModuleRegistry.Info? moduleInfo)
    {
        var modified = false;
        List<StrategyTarget> targets = [];
        List<string> labels = [];
        var current = -1;
        for (var t = StrategyTarget.Automatic; t < StrategyTarget.Count; ++t)
        {
            if (t != value.Target && !UIStrategyValue.AllowTarget(t, supported, moduleInfo))
            {
                continue;
            }
            if (t == value.Target)
            {
                current = targets.Count;
            }
            targets.Add(t);
            labels.Add(UIStrategyValue.TargetName(t));
        }
        if (M3Widgets.RowCombo("Target", ref current, labels) && targets[current] != value.Target)
        {
            value.Target = targets[current];
            value.TargetParam = 0;
            modified = true;
        }

        switch (value.Target)
        {
            case StrategyTarget.PartyByAssignment:
                modified |= ParamCombo<PartyRolesConfig.Assignment>("Role", ref value.TargetParam);
                break;
            case StrategyTarget.PartyWithLowestHP:
            case StrategyTarget.PartyByFilter:
                if ((supported & ActionTargets.Self) != 0)
                {
                    modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.IncludeSelf, "자신 허용", false);
                }
                modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.ExcludeTanks, "탱커 허용", true);
                modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.ExcludeHealers, "힐러 허용", true);
                modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.ExcludeMelee, "근접 딜러 허용", true);
                modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.ExcludeRanged, "원거리 딜러 허용", true);
                modified |= ParamFlag(ref value.TargetParam, StrategyPartyFiltering.ExcludeNoPredictedDamage, "피해를 받을 것으로 예상되는 플레이어만", false);
                break;
            case StrategyTarget.EnemyWithHighestPriority:
                modified |= ParamCombo<StrategyEnemySelection>("Criterion", ref value.TargetParam);
                break;
            case StrategyTarget.EnemyByOID when moduleInfo?.ObjectIDType != null:
                var oid = GeneratedEnumMetadata.ValueByRaw(moduleInfo.ObjectIDType, (uint)value.TargetParam);
                if (M3Widgets.RowCombo("Enemy", moduleInfo.ObjectIDType, ref oid, search: true))
                {
                    value.TargetParam = (int)(uint)(object)oid;
                    modified = true;
                }
                break;
            case StrategyTarget.PointWaymark:
                modified |= ParamCombo<Waymark>("Waymark", ref value.TargetParam);
                break;
        }

        if ((supported & ActionTargets.Area) != 0)
        {
            if (value.Target == StrategyTarget.PointAbsolute)
            {
                modified |= M3Widgets.RowNumber("X", ref value.Offset1, 0.5f, format: "%.1f");
                modified |= M3Widgets.RowNumber("Z", ref value.Offset2, 0.5f, format: "%.1f");
            }
            else
            {
                modified |= M3Widgets.RowNumber("오프셋", ref value.Offset1, 0.5f, 0, 30, "%.1f", "y", "대상 위치에서의 거리");
                modified |= M3Widgets.RowNumber("Direction", ref value.Offset2, 5f, -180, 180, "%.0f", "°", "0 is south and it turns counter-clockwise: 90 east, 180 north, -90 west");
            }
        }
        return modified;
    }

    private static bool ParamCombo<E>(string label, ref int param) where E : struct, Enum
    {
        var value = (E)(object)param;
        if (!M3Widgets.RowCombo(label, ref value))
        {
            return false;
        }
        param = (int)(object)value;
        return true;
    }

    private static bool ParamFlag(ref int param, StrategyPartyFiltering flag, string label, bool inverted)
    {
        var on = ((StrategyPartyFiltering)param & flag) != 0 != inverted;
        if (!M3Widgets.RowSwitch(label, ref on))
        {
            return false;
        }
        param ^= (int)flag;
        return true;
    }

    private static bool DrawTiming(ColumnPlannerTrack track, ColumnPlannerTrack.Element e)
    {
        var modified = false;
        M3Text.Draw(track.TimingSummary(e), M3TextStyle.Muted, true);

        var start = e.Window.TimeSinceGlobalStart(track.Tree);
        if (M3Widgets.RowNumber("실행 시점", ref start, 0.5f, -30, track.Tree.TotalMaxTime, "%.1f", "s", "전투 시작 후 경과 시간(초)"))
        {
            (e.Window.AttachNode, e.Window.Delay) = track.Tree.AbsoluteTimeToNodeAndDelay(start, track.PhaseBranches);
            modified = true;
        }

        var phaseId = e.Window.AttachNode.PhaseID;
        var phase = track.Tree.Phases[phaseId];
        var startPhase = e.Window.TimeSincePhaseStart();
        if (M3Widgets.RowNumber("실행 시점##phase", ref startPhase, 0.5f, 0, phase.MaxTime, "%.1f", "s", $"Seconds after {(phase.Name.Length > 0 ? phase.Name : $"phase {phaseId + 1}")} starts"))
        {
            (e.Window.AttachNode, e.Window.Delay) = track.Tree.PhaseTimeToNodeAndDelay(startPhase, phaseId, track.PhaseBranches);
            modified = true;
        }

        if (M3Widgets.RowNumber("창", ref e.WindowLength, 0.5f, 0.1f, 600f, "%.1f", "s", "BMR이 기술 사용을 시도하는 지속 시간"))
        {
            e.WindowLength = Math.Max(e.WindowLength, 0.1f);
            modified = true;
        }

        if (M3Widgets.RowCombo("조건", ref e.ConditionType, "조건이 충족될 때만 이 항목을 사용합니다."))
        {
            modified = true;
        }
        if (e.ConditionType == StrategyCondition.AssignedRole)
        {
            var role = (PartyRolesConfig.Assignment)e.ConditionParam;
            if (M3Widgets.RowCombo("역할##condition", ref role, "배정된 파티 역할"))
            {
                e.ConditionParam = (int)role;
                modified = true;
            }
        }

        var enabled = !e.Disabled;
        if (M3Widgets.RowSwitch("활성화", ref enabled, "비활성화된 항목은 계획에 남지만 실행하지 않습니다."))
        {
            e.Disabled = !enabled;
            modified = true;
        }
        return modified;
    }

    private static bool DrawPriority(StrategyValueTrack value)
    {
        var modified = false;
        var custom = !float.IsNaN(value.PriorityOverride);
        if (M3Widgets.RowSwitch("사용자 지정 우선순위", ref custom, out var hovered, "BMR이 해당 기술을 사용하는 상대적인 우선순위를 변경합니다. 마우스를 올려 상세 내용을 확인하세요."))
        {
            value.PriorityOverride = custom ? ActionQueue.Priority.Low : float.NaN;
            modified = true;
        }
        if (hovered)
        {
            M3Tooltip.Show(PriorityHelp);
        }
        if (!custom)
        {
            return modified;
        }

        var baselines = UIStrategyValue.PriorityBaselines;
        var upper = Array.FindIndex(baselines, b => b.Value > value.PriorityOverride);
        var index = upper switch
        {
            -1 => baselines.Length - 1,
            0 => 0,
            _ => upper - 1
        };
        var delta = value.PriorityOverride - baselines[index].Value;
        var names = Array.ConvertAll(baselines, b => b.Name);
        if (M3Widgets.RowCombo("기본 우선순위", ref index, names))
        {
            value.PriorityOverride = baselines[index].Value + delta;
            modified = true;
        }
        if (M3Widgets.RowNumber("보정값##priority", ref delta, 1f, -999f, 999f, "%.0f", supporting: "기본 우선순위가 같은 기술의 순서를 조정하는 값입니다."))
        {
            value.PriorityOverride = baselines[index].Value + delta;
            modified = true;
        }
        return modified;
    }
}
