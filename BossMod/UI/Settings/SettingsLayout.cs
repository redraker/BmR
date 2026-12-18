using BossMod.AI;
using BossMod.Autorotation;
using BossMod.ClassShared;
using BossMod.Pathfinding;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;

namespace BossMod.RebornUI;

internal static class SettingsLayout
{
    public static readonly Action<ConfigNode, UITree, WorldState> NoCustom = static (_, _, _) => { };

    public sealed record class Node
    {
        public string? Name { get; init; }
        public FontAwesomeIcon Icon { get; init; }
        public string? Description { get; init; }
        public string[] Tags { get; init; } = [];
        public (M3Severity Severity, FontAwesomeIcon Icon, string Text)? Notice { get; init; }
        public Dictionary<string, Field> Fields { get; init; } = [];
        public Action<ConfigNode, UITree, WorldState>? Custom { get; init; }
        public Action<ConfigNode, string, UITree, WorldState>? SectionLead { get; init; }
        public Action<ConfigNode, string, UITree, WorldState>? SectionExtras { get; init; }
    }

    public sealed record class Field(M3ColorChoice[]? Choices = null);

    internal static readonly M3ColorChoice[] AccentChoices = M3Appearance.AccentPresets("Teal", M3ColorMath.FromRgb(0x5BA7B7));

    private const string AIMovementSection = "자동 이동";
    private const string AIFollowingSection = "따라가기";
    private const string AIPresetSection = "프리셋";

    public static Node? For(Type type) => _nodes.GetValueOrDefault(type);

    private static readonly Dictionary<Type, Node> _nodes = new()
    {
        [typeof(InterfaceConfig)] = new()
        {
            Name = "외관",
            Icon = FontAwesomeIcon.Palette,
            Description = "강조 색상, 크기, 여백, 애니메이션 및 배치",
            Tags = ["interface", "theme", "accent", "scale", "size", "material", "animation", "motion", "window", "opacity", "blur"],
            Fields = new() { [nameof(InterfaceConfig.AccentColor)] = new(Choices: AccentChoices) },
        },

        [typeof(BossModuleConfig)] = new()
        {
            Name = "레이더 및 힌트",
            Icon = FontAwesomeIcon.Bullseye,
            Description = "레이더 창, 힌트 표시 및 보스 모듈 동작 설정",
            Tags = ["boss modules and radar", "radar", "hints", "arena", "3d"],

            Custom = NoCustom,
            SectionExtras = static (node, section, _, _) =>
            {
                if (section == "레이더 창" && M3Widgets.RowButton("레이더 창 위치###recenter", "중앙으로 이동",
                    "레이더 창을 화면 중앙으로 이동합니다. /bmr radar reset 명령으로도 실행할 수 있습니다.", icon: FontAwesomeIcon.Crosshairs))
                {
                    Service.BossModWindow?.RecenterWindow();
                }
                else if (section == "힌트")
                {
                    var config = (BossModuleConfig)node;
                    ImGui.TextUnformatted("힌트 미리 보기");
                    using (ImRaii.PushColor(ImGuiCol.Text, MaterialUI.TextColor(Colors.TextColor11)))
                    {
                        UIText.DrawHint("광역 공격이 곧 발생합니다.", config);
                    }

                    using (ImRaii.PushColor(ImGuiCol.Text, MaterialUI.TextColor(Colors.Danger)))
                    {
                        UIText.DrawHint("장판에서 벗어나세요!", config);
                    }

                    using (ImRaii.PushColor(ImGuiCol.Text, MaterialUI.TextColor(Colors.Safe)))
                    {
                        UIText.DrawHint("안전 위치에 있습니다.", config);
                    }
                }
            },
        },

        [typeof(ModuleConfig)] = new()
        {
            Name = "콘텐츠별 설정",
            Icon = FontAwesomeIcon.SlidersH,
            Description = "개별 전투의 공략, 역할 배정 및 힌트",
            Tags = ["encounter-specific settings", "strategy"],
            Notice = (M3Severity.Info, FontAwesomeIcon.InfoCircle, "개별 전투의 공략 및 힌트 설정입니다. 지원 콘텐츠에서 각 전투 옆의 톱니바퀴 버튼으로 열 수 있습니다."),
        },

        [typeof(PartyRolesConfig)] = new()
        {
            Name = "파티 역할",
            Icon = FontAwesomeIcon.Users,
            Description = "공략에 필요한 파티원별 담당 역할 배정",
            Tags = ["party roles assignment", "mt", "ot", "h1", "h2"],
            Custom = static (node, _, ws) => PartyRolesPanel.Draw((PartyRolesConfig)node, ws),
        },

        [typeof(ColorConfig)] = new()
        {
            Name = "색상",
            Icon = FontAwesomeIcon.Palette,
            Description = "레이더, 쿨다운 플래너 및 디버그 화면의 색상을 변경합니다.",
            Tags = ["color scheme", "colour"],
        },

        [typeof(ActionTweaksConfig)] = new()
        {
            Icon = FontAwesomeIcon.Wrench,
            Description = "직접 입력 또는 BMR이 실행하는 기술의 대기열, 대상 지정 및 실행 방식을 설정합니다.",

            Custom = NoCustom,
            SectionExtras = static (node, section, _, _) =>
            {
                if (section == "대상 지정")
                {
                    SmartTargetingRow((ActionTweaksConfig)node);
                }
            },
        },

        [typeof(SmartRotationConfig)] = new() { Icon = FontAwesomeIcon.Compass },
        [typeof(OutOfCombatActionsConfig)] = new()
        {
            Icon = FontAwesomeIcon.Walking,
        },
        [typeof(SharedActionsConfig)] = new() { Icon = FontAwesomeIcon.ExchangeAlt },

        [typeof(AIConfig)] = new()
        {
            Icon = FontAwesomeIcon.Robot,
            Description = "파티원 따라가기, 모듈이 찾은 안전지대 이동 또는 측후면 전용 이동을 설정합니다.",
            Tags = ["ai", "follow", "positional", "movement"],
            SectionLead = static (_, section, _, _) =>
            {
                if (AIManager.Instance is not { } ai)
                {
                    return;
                }

                if (section == AIMovementSection)
                {
                    AIControls.EnabledRow(ai, true);
                }
                else if (section == AIFollowingSection && Service.Config.Get<AIConfig>().MovementMode != AIMovementMode.Full)
                {
                    M3Widgets.Banner("##ai_following_off", "측후면 전용 이동을 선택하면 따라가기 기능이 비활성화됩니다.", M3Severity.Info, FontAwesomeIcon.InfoCircle);
                    ImGui.Dummy(new(0f, M3.Space1));
                }
                else if (section == AIPresetSection)
                {
                    AIControls.PresetRow(ai, "프리셋을 지정하면 프리셋의 이동 및 대상 지정 모듈이 현재 설정을 우선합니다. 현재 설정을 사용하려면 없음으로 두세요.");
                }
            },
        },

        [typeof(PlannerConfig)] = new()
        {
            Name = "쿨다운 플래너",
            Icon = FontAwesomeIcon.CalendarAlt,
            Description = "쿨다운 계획의 실행, 일시 중지 및 재개 설정",
            Tags = ["plan", "planner", "cooldown"],
        },

        [typeof(ZoneModuleConfig)] = new()
        {
            Name = "임무 자동화",
            Icon = FontAwesomeIcon.Route,
            Description = "퀘스트 전투 및 솔로 임무를 수행하는 지역 모듈",
            Tags = ["full duty automation", "zone", "quest"],
        },

        [typeof(ReplayManagementConfig)] = new()
        {
            Icon = FontAwesomeIcon.Film,
            Description = "오류 보고, 모듈 개발 및 쿨다운 계획을 위한 전투 녹화",
            Tags = ["record", "log", "upload"],
            SectionExtras = static (_, section, _, _) =>
            {
                if (section == "업로드")
                {
                    Service.ReplayUploader?.Draw();
                }
            },
        },

        [typeof(DeveloperConfig)] = new()
        {
            Name = "개발자",
            Icon = FontAwesomeIcon.Code,
            Description = "BossMod Reborn 개발 관련 설정",
            Tags = ["developer settings", "obstacle", "replay library", "download", "packets", "dump"],
            SectionExtras = static (_, section, _, _) =>
            {
                if (section == "리플레이 보관함")
                {
                    Service.ReplayLibrary?.Draw();
                }
            },
        },
    };

    private static void SmartTargetingRow(ActionTweaksConfig config)
    {
        var rsrEnabled = ActionTweaksConfig.IsRSREnabled();
        const string supporting = "기존 대상(마우스오버/주 대상)이 기술의 유효한 대상이 아니면 적절한 대상을 자동으로 선택합니다. 예를 들어 기피는 다른 탱커에게 사용합니다.";
        var row = M3SettingRow.Begin("스마트 기술 대상 지정", rsrEnabled ? $"{supporting}\nRotation Solver Reborn이 로드되어 현재 적용되지 않습니다." : $"{supporting}\n사용자 지정 입력 대기열을 켠 경우에만 작동하며 RSR이 로드된 동안에는 적용되지 않습니다.",
            M3Widgets.SwitchSize(), rsrEnabled ? M3.Scheme.Error : null);
        ImGui.SetCursorScreenPos(row.ControlPosition);
        if (M3Widgets.Switch("##SmartTargeting", ref config.SmartTargeting))
        {
            config.Modified.Fire();
        }
        M3SettingRow.End(row);
    }
}
