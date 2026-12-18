using System.Globalization;

namespace BossMod.AI;

sealed class AICommands : IDisposable
{
    public static readonly (string, string)[] Help =
    [
        ("on", "자동 이동을 켭니다."),
        ("off", "자동 이동을 끕니다."),
        ("toggle", "자동 이동을 켜거나 끕니다."),
        ("ui", "자동 이동 창을 표시하거나 숨깁니다."),
        ("follow slotX", "지정한 파티 슬롯의 파티원을 따라갑니다. 예: follow slot1."),
        ("follow name", "지정한 이름의 파티원을 따라갑니다."),
        ("movement", "전체 이동과 측후면 전용 이동을 전환합니다."),
        ("movement full/positional", "전체 또는 측후면 전용 이동을 설정합니다."),
        ("forbidmovement", "이동을 일시 중지하거나 재개합니다."),
        ("forbidmovement on/off", "이동을 일시 중지(on) 또는 재개(off)합니다."),
        ("idlewhilemounted", "탈것 탑승 중 대기 기능을 전환합니다."),
        ("idlewhilemounted on/off", "탈것 탑승 중 대기 기능을 켜거나 끕니다."),
        ("followcombat", "전투 중 따라가기 기능을 전환합니다. 끄면 보스 전투 중에도 따라가지 않습니다."),
        ("followcombat on/off", "전투 중 따라가기 기능을 켜거나 끕니다. 끄면 보스 전투 중에도 따라가지 않습니다."),
        ("followmodule", "보스 전투 중 따라가기 기능을 전환합니다. 켜면 전투 중 따라가기도 활성화합니다."),
        ("followmodule on/off", "보스 전투 중 따라가기 기능을 켜거나 끕니다. 켜면 전투 중 따라가기도 활성화합니다."),
        ("followoutofcombat", "비전투 중 따라가기를 전환합니다."),
        ("followoutofcombat on/off", "비전투 중 따라가기를 켜거나 끕니다."),
        ("followtarget", "공격 대상 따라가기를 전환합니다."),
        ("followtarget on/off", "공격 대상 따라가기를 켜거나 끕니다."),
        ("targetmaster", "따라가는 파티원을 주시 대상으로 지정하는 기능을 전환합니다."),
        ("positional X", "공격 방향을 설정합니다. any(무관), flank(측면), rear(후면), front(정면)."),
        ("wrathpositional on/off", "WrathCombo 측후면 자동 연동을 켜거나 끕니다."),
        ("maxdistancetarget X", "현재 역할의 최대 대상 거리를 얄름 단위로 설정합니다."),
        ("maxdistanceslot X", "따라가기 거리를 얄름 단위로 설정합니다. (기본값 1)"),
        ("mindistance X", "현재 역할의 최소 대상 거리를 얄름 단위로 설정합니다. (기본값 0)"),
        ("prefdistance X", "위험 범위와 추가 거리를 얄름 단위로 설정합니다. (기본값 0)"),
        ("movedelay X", "반응 지연을 초 단위로 설정합니다. (기본값 0)"),
        ("useactions", "자동 이동의 대상 선택 및 기술 사용을 전환합니다."),
        ("useactions on/off", "자동 이동의 대상 선택 및 기술 사용을 켜거나 끕니다."),
        ("manualtarget", "자동 이동의 수동 대상 지정을 전환합니다."),
        ("manualtarget on/off", "자동 이동의 수동 대상 지정을 켜거나 끕니다."),
        ("obstaclemaps", "장애물 지도 불러오기를 전환합니다."),
        ("obstaclemaps on/off", "장애물 지도 불러오기를 켜거나 끕니다."),
        ("setpresetname X", "프리셋을 설정하고 자동 이동을 켭니다. 예: setpresetname movement only. null로 해제합니다."),
    ];

    private readonly record struct Toggle(string Name, string Label, Func<AIConfig, bool> Get, Action<AIConfig, bool> Set);
    private readonly record struct Number(string Name, string Label, string Unit, string Kind, Func<AIConfig, Role, float, float> Set);

    private static readonly Toggle[] _toggles =
    [
        new("FORBIDMOVEMENT", "이동 금지", c => c.ForbidMovement, (c, v) => c.ForbidMovement = v),
        new("IDLEWHILEMOUNTED", "탈것 탑승 중 대기", c => c.ForbidAIMovementMounted, (c, v) => c.ForbidAIMovementMounted = v),
        new("FOLLOWOUTOFCOMBAT", "비전투 중 따라가기", c => c.FollowOutOfCombat, (c, v) => c.FollowOutOfCombat = v),
        new("FOLLOWCOMBAT", "전투 중 따라가기", c => c.FollowDuringCombat, (c, v) =>
        {
            c.FollowDuringCombat = v;
            if (!v)
            {
                c.FollowDuringActiveBossModule = false;
            }
        }),
        new("FOLLOWMODULE", "보스 전투 중 따라가기", c => c.FollowDuringActiveBossModule, (c, v) =>
        {
            c.FollowDuringActiveBossModule = v;
            if (v)
            {
                c.FollowDuringCombat = true;
            }
        }),
        new("FOLLOWTARGET", "공격 대상 따라가기", c => c.FollowTarget, (c, v) => c.FollowTarget = v),
        new("WRATHPOSITIONAL", "WrathCombo 측후면 자동 연동", c => c.FollowWrathDesiredPositional, (c, v) => c.FollowWrathDesiredPositional = v),
        new("USEACTIONS", "기술 사용", c => c.AllowActions, (c, v) => c.AllowActions = v),
        new("FORBIDACTIONS", "기술 사용 금지", c => !c.AllowActions, (c, v) => c.AllowActions = !v),
        new("MANUALTARGET", "수동 대상 지정", c => c.ManualTarget2, (c, v) => c.ManualTarget2 = v),
        new("OBSTACLEMAPS", "장애물 지도", c => c.UseObstacleMaps, (c, v) => c.UseObstacleMaps = v),
#if DEBUG
        new("NAVREBORN", "NavReborn 장애물 회피", c => c.UseNavReborn, (c, v) => c.UseNavReborn = v),
#endif
    ];

    private static readonly Number[] _numbers =
    [
        new("MAXDISTANCETARGET", "대상 최대 거리", "y", "distance", (c, role, v) => SetTargetDistance(c, role, v, false)),
        new("MAXDISTANCESLOT", "파티원 최대 거리", "y", "distance", (c, _, v) => c.MaxDistanceToSlot = v),
        new("MINDISTANCE", "대상 최소 거리", "y", "distance", (c, role, v) => SetTargetDistance(c, role, v, true)),
        new("PREFDISTANCE", "위험 범위와 추가 거리", "y", "distance", (c, _, v) => c.PreferredDistance = v),
        new("MOVEDELAY", "반응 지연", "s", "delay", (c, _, v) => (float)(c.MoveDelay = v)),
    ];

    private static readonly AIConfig _config = Service.Config.Get<AIConfig>();
    private readonly AIManager _ai;

    public AICommands(AIManager ai)
    {
        _ai = ai;
        Service.CommandManager.AddHandler("/bmrai", new Dalamud.Game.Command.CommandInfo(OnCommand) { HelpMessage = "자동 이동 모드 전환" });
    }

    public void Dispose() => Service.CommandManager.RemoveHandler("/bmrai");

    private static void Echo(string message)
    {
        if (_config.EchoToChat)
        {
            Service.ChatGui.Print(message);
        }
    }

    private void OnCommand(string cmd, string message)
    {
        var args = message.Split(' ');
        if (args.Length == 0)
        {
            return;
        }

        var name = args[0].ToUpperInvariant();
        if (Array.FindIndex(_toggles, t => t.Name == name) is var toggleIndex && toggleIndex >= 0)
        {
            Fire(HandleToggle(_toggles[toggleIndex], args));
            return;
        }

        if (Array.FindIndex(_numbers, n => n.Name == name) is var numberIndex && numberIndex >= 0)
        {
            Fire(HandleNumber(_numbers[numberIndex], args));
            return;
        }

        switch (name)
        {
            case "ON":
                _ai.SwitchToFollow(_config.FollowSlot);
                break;
            case "OFF":
                _ai.SwitchToIdle();
                break;
            case "TOGGLE":
                if (_ai.Beh == null)
                {
                    _ai.SwitchToFollow(_config.FollowSlot);
                }
                else
                {
                    _ai.SwitchToIdle();
                }
                break;
            case "TARGETMASTER":
                _config.FocusTargetMaster = !_config.FocusTargetMaster;
                Fire(true);
                break;
            case "UI":
                _config.DrawUI = !_config.DrawUI;
                Echo($"[BMRAI] Automovement window is now {(_config.DrawUI ? "shown" : "hidden")}");
                Fire(true);
                break;
            case "FOLLOW":
                Fire(HandleFollow(args));
                break;
            case "MOVEMENT":
                Fire(HandleMovementMode(args));
                break;
            case "POSITIONAL":
                Fire(HandlePositional(args));
                break;
            case "SETPRESETNAME":
                Fire(HandleSetPreset(args));
                break;
            default:
                Echo($"[BMRAI] Unknown command: {args[0]}");
                break;
        }
    }

    private static void Fire(bool modified)
    {
        if (modified)
        {
            _config.Modified.Fire();
        }
    }

    private static bool HandleToggle(Toggle toggle, string[] args)
    {
        var before = toggle.Get(_config);
        bool value;
        if (args.Length == 1)
        {
            value = !before;
        }
        else
        {
            switch (args[1].ToUpperInvariant())
            {
                case "ON":
                    value = true;
                    break;
                case "OFF":
                    value = false;
                    break;
                default:
                    Echo($"[BMRAI] Unknown {toggle.Name.ToLowerInvariant()} command: {args[1]}");
                    return false;
            }
        }

        var snapshot = (_config.FollowDuringCombat, _config.FollowDuringActiveBossModule);
        toggle.Set(_config, value);
        Echo($"[BMRAI] {toggle.Label} is now {(toggle.Get(_config) ? "enabled" : "disabled")}");
        return before != toggle.Get(_config) || snapshot != (_config.FollowDuringCombat, _config.FollowDuringActiveBossModule);
    }

    private bool HandleNumber(Number number, string[] args)
    {
        if (args.Length < 2)
        {
            Echo($"[BMRAI] Missing {number.Kind} value.");
            return false;
        }

        if (!float.TryParse(args[1].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !float.IsFinite(value))
        {
            Echo($"[BMRAI] Invalid {number.Kind} value.");
            return false;
        }

        value = number.Set(_config, _ai.WorldState.Party.Player()?.Role ?? Role.None, value);
        Echo($"[BMRAI] {number.Label} set to {value.ToString(CultureInfo.InvariantCulture)}{number.Unit}");
        return true;
    }

    private static float SetTargetDistance(AIConfig config, Role role, float value, bool minimum)
    {
        var range = config.TargetDistanceFor(role);
        value = minimum ? Math.Clamp(value, 0f, range.Maximum) : Math.Clamp(value, range.Minimum, TargetDistanceRange.Limit);
        config.SetTargetDistance(role, minimum ? range with { Minimum = value } : range with { Maximum = value });
        return value;
    }

    private bool HandleFollow(string[] args)
    {
        if (args.Length < 2)
        {
            Echo("[BMRAI] Missing follow target.");
            return false;
        }

        var before = _config.FollowSlot;
        if (args[1].StartsWith("Slot", StringComparison.OrdinalIgnoreCase) && int.TryParse(args[1].AsSpan(4), out var slot) && slot is >= 1 and <= 8)
        {
            _ai.SwitchToFollow(slot - 1);
            _config.FollowSlot = slot - 1;
            return before != _config.FollowSlot;
        }

        var memberName = string.Join(' ', args, 1, args.Length - 1);
        var memberIndex = FindPartyMemberByName(memberName);
        if (memberIndex < 0)
        {
            Echo($"[BMRAI] Unknown party member: {memberName}");
            return false;
        }

        _ai.SwitchToFollow(memberIndex);
        _config.FollowSlot = memberIndex;
        return before != _config.FollowSlot;
    }

    private static bool HandleMovementMode(string[] args)
    {
        var before = _config.MovementMode;
        if (args.Length == 1)
        {
            _config.MovementMode = _config.MovementMode == AIMovementMode.Full ? AIMovementMode.PositionalOnly : AIMovementMode.Full;
        }
        else
        {
            switch (args[1].ToUpperInvariant())
            {
                case "FULL":
                    _config.MovementMode = AIMovementMode.Full;
                    break;
                case "POSITIONAL":
                case "POSITIONALS":
                case "POSITIONALONLY":
                    _config.MovementMode = AIMovementMode.PositionalOnly;
                    break;
                default:
                    Echo($"[BMRAI] Unknown movement mode: {args[1]}");
                    return false;
            }
        }
        Echo($"[BMRAI] Movement is now {(_config.MovementMode == AIMovementMode.Full ? "full" : "positional only")}");
        return before != _config.MovementMode;
    }

    private static bool HandlePositional(string[] args)
    {
        if (args.Length < 2)
        {
            Echo("[BMRAI] Missing positional type.");
            return false;
        }

        Positional? positional = args[1].ToUpperInvariant() switch
        {
            "ANY" => Positional.Any,
            "FLANK" => Positional.Flank,
            "REAR" => Positional.Rear,
            "FRONT" => Positional.Front,
            _ => null
        };
        if (positional == null)
        {
            Echo($"[BMRAI] Unknown positional: {args[1]}");
            return false;
        }

        var before = _config.DesiredPositional;
        _config.DesiredPositional = positional.Value;
        Echo($"[BMRAI] Desired positional set to {_config.DesiredPositional}");
        return before != _config.DesiredPositional;
    }

    private bool HandleSetPreset(string[] args)
    {
        if (args.Length < 2)
        {
            Echo("프리셋 이름을 지정하세요.");
            return false;
        }

        var before = _config.PresetName;
        var userInput = string.Join(" ", args, 1, args.Length - 1).Trim();
        if (userInput == "null" || string.IsNullOrWhiteSpace(userInput))
        {
            _ai.SetPreset(null, true);
            Echo("프리셋을 해제했습니다.");
            return before != _config.PresetName;
        }

        var preset = _ai.FindPreset(userInput);
        if (preset == null)
        {
            if (_config.EchoToChat)
            {
                Service.ChatGui.PrintError($"Failed to find preset '{userInput}'");
            }
            return false;
        }

        Echo($"Changed preset from '{_ai.Preset?.Name ?? "<n/a>"}' to '{preset.Name}'");
        _ai.SetPreset(preset, true);
        return before != _config.PresetName;
    }

    private int FindPartyMemberByName(string name)
    {
        for (var i = 0; i < PartyState.MaxPartySize; ++i)
        {
            var member = _ai.WorldState.Party[i];
            if (member != null && member.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }
}
