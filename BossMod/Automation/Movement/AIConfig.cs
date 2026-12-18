using Dalamud.Interface;
using System.Text.Json;

namespace BossMod.AI;

public enum AIMovementMode
{
    [PropertyDisplay("전체")]
    Full,
    [PropertyDisplay("측후면만")]
    PositionalOnly
}

readonly record struct TargetDistanceRange(float Minimum, float Maximum)
{
    public const float Limit = 30f;
    public static readonly TargetDistanceRange MeleeDefault = new(0f, 2.5f);
    public static readonly TargetDistanceRange RangedDefault = new(0f, 15f);

    public static TargetDistanceRange DefaultFor(Role role) => role is Role.Healer or Role.Ranged ? RangedDefault : MeleeDefault;

    public TargetDistanceRange Normalize(TargetDistanceRange fallback)
    {
        var maximum = float.IsFinite(Maximum) ? Math.Clamp(Maximum, 0f, Limit) : fallback.Maximum;
        var minimum = float.IsFinite(Minimum) ? Math.Clamp(Minimum, 0f, maximum) : Math.Min(fallback.Minimum, maximum);
        return new(minimum, maximum);
    }
}

readonly record struct RoleDistanceThresholds(TargetDistanceRange Tank, TargetDistanceRange Healer, TargetDistanceRange Melee, TargetDistanceRange Ranged);

[ConfigDisplay(Name = "자동 이동", Order = 7)]
sealed class AIConfig : ConfigNode
{
    [SectionStart("인터페이스", icon: FontAwesomeIcon.Desktop)]
    [PropertyDisplay("자동 이동 창 표시", tooltip: "자동 이동을 켜거나 끄고 자주 사용하는 설정을 변경합니다. /bmrai ui 명령으로도 열 수 있습니다.")]
    public bool DrawUI = false;

    [PropertyDisplay("서버 정보 표시줄에 상태 표시", tooltip: "자동 이동 상태를 표시합니다. 클릭하면 켜거나 끌 수 있습니다.")]
    public bool ShowDTR = false;

    [PropertyDisplay("채팅에 /bmrai 명령 실행 결과 표시")]
    public bool EchoToChat = true;

    [SectionStart("자동 이동", icon: FontAwesomeIcon.Robot)]
    [PropertyDisplay("따라가기", tooltip: "자동 이동이 켜지면 따라가고 지원할 파티원입니다. 일반적으로 자신을 선택합니다.", renderer: typeof(AIFollowSlotRenderer))]
    public int FollowSlot = 0;

    [PropertyDisplay("이동 방식", tooltip: "전체: 기믹을 회피하고 선택한 파티원 또는 대상을 따라가며 측후면으로 이동합니다.\n측후면만: 근접 거리에서 대상의 측면 또는 후면으로 이동합니다. 기믹 회피나 추적은 수행하지 않으며 위험 범위에 서 있을 때는 이동하지 않습니다.")]
    [PropertyRadio]
    public AIMovementMode MovementMode = AIMovementMode.Full;

    [PropertyDisplay("이동 일시 중지", tooltip: "자동 이동을 중지합니다. 대상 지정 및 프리셋은 계속 작동합니다.")]
    public bool ForbidMovement = false;

    [PropertyDisplay("탈것 탑승 중 대기", tooltip: "탈것에 탑승 중에는 이동하거나 대상을 선택하지 않습니다.")]
    public bool ForbidAIMovementMounted = false;

    [SectionStart("따라가기", icon: FontAwesomeIcon.Users)]
    [PropertyDisplay("전투 중 따라가기", tooltip: "Keep following while the followed party member is in combat. Following your target needs this too.")]
    public bool FollowDuringCombat = true;

    [PropertyDisplay("보스 전투 중 따라가기", tooltip: "Keep following while a boss module is running. When this is off, the boss module alone decides where you stand.", depends: nameof(FollowDuringCombat))]
    public bool FollowDuringActiveBossModule = true;

    [PropertyDisplay("비전투 중 따라가기")]
    public bool FollowOutOfCombat = false;

    [PropertyDisplay("따라가기 거리", tooltip: "How close to stay to the followed party member.", format: "%.1f y", step: 0.1f)]
    [PropertySlider(0f, 30f, Speed = 0.1f)]
    public float MaxDistanceToSlot = 1f;

    [PropertyDisplay("따라가는 파티원을 주시 대상으로 지정")]
    public bool FocusTargetMaster = false;

    [PropertyDisplay("공격 대상 따라가기", tooltip: "When you have a target, stay near it instead of near the followed party member. The follow switches above still decide when this happens.")]
    public bool FollowTarget = true;

    [PropertyDisplay("역할별 거리 설정", tooltip: "역할별로 대상과의 최소 및 최대 거리를 설정합니다. 최소값 0은 최소 거리 제한을 비활성화합니다.", depends: nameof(FollowTarget), tags: ["방어 역할", "회복 역할", "근거리 공격 역할", "원거리 공격 역할"], renderer: typeof(AIDistanceThresholdsRenderer))]
    public RoleDistanceThresholds DistanceThresholds = new(TargetDistanceRange.MeleeDefault, TargetDistanceRange.RangedDefault, TargetDistanceRange.MeleeDefault, TargetDistanceRange.RangedDefault);

    [SectionStart("측후면", icon: FontAwesomeIcon.Crosshairs)]
    [PropertyDisplay("공격 방향", tooltip: "Where to stand around your target. Used by Positional only movement, and by Full movement while following your target unless the preset sets a positional or target range. Flank and rear are skipped while the target is attacking you, unless it's casting.")]
    [PropertyCombo(["무관", "측면", "후면", "정면"])]
    [PropertyRadio]
    public Positional DesiredPositional = Positional.Any;

    [PropertyDisplay("RSR의 측후면 요구 사항 사용", tooltip: "Whenever Rotation Solver Reborn asks for a positional, use it instead of the one above.")]
    public bool FollowRSRDesiredPositional = true;

    [SectionStart("고급", icon: FontAwesomeIcon.Cogs)]
    [PropertyDisplay("반응 지연", tooltip: "How long to wait before moving once a new safe spot is found. Keep this low: too high and you won't reach safety in time. Fights with fast mechanics may need a lower value.", format: "%.2f s", step: 0.05f)]
    [PropertySlider(0f, 2f, Speed = 0.01f)]
    public double MoveDelay = default;

    [PropertyDisplay("위험 범위와 추가 거리", tooltip: "Prefer spots at least this far from danger zones. Capped at 3 y so pathfinding still finds a spot.", format: "%.1f y", step: 0.1f)]
    [PropertySlider(0f, 3f, Speed = 0.1f)]
    public float PreferredDistance = 0f;

    [PropertyDisplay("장애물 지도 사용", tooltip: "Obstacle maps tell pathfinding where walls and ledges are. Only turn this off if movement gets stuck, e.g. in some deep dungeons.")]
    public bool UseObstacleMaps = true;

#if DEBUG
    [PropertyDisplay("Use NavReborn for dynamic obstacle avoidance", tooltip: "When no module or obstacle map covers the area, use NavReborn's walkable terrain to plan around walls and ledges. Requires NavReborn to be loaded.", depends: nameof(UseObstacleMaps))]
    public bool UseNavReborn = true;
#else
    public bool UseNavReborn => false;
#endif

    [PropertyDisplay("다른 게임 창에 키 입력 전달", tooltip: "Only useful for multiboxing. Can cause hitching on some computers, so leave it off unless you need it.")]
    public bool BroadcastToSlaves = false;

    [SectionStart("프리셋", icon: FontAwesomeIcon.Bolt)]
    [PropertyDisplay("기술 사용", tooltip: "Lets automovement pick targets and use actions such as Sprint. With this off, automovement still moves you but leaves targeting and actions to you.")]
    public bool AllowActions = false;

    [PropertyDisplay("수동 대상 지정", tooltip: "Automovement stays on whatever you target instead of picking targets itself.")]
    public bool ManualTarget2 = true;

    [PropertyDisplay("비전투 중 자동 대기", tooltip: "Once the followed party member has stood still out of combat for a while, the AI stops picking targets. Any movement wakes it up.")]
    public bool AutoAFK = false;

    [PropertyDisplay("대기 전 시간", tooltip: "Seconds out of combat without movement before the AI goes idle.", depends: nameof(AutoAFK), format: "%.0f s", step: 1f)]
    [PropertySlider(0f, 300f)]
    public float AFKModeTimer = 10f;

    public string? PresetName;

    public TargetDistanceRange TargetDistanceFor(Role role) => (role switch
    {
        Role.Tank => DistanceThresholds.Tank,
        Role.Healer => DistanceThresholds.Healer,
        Role.Ranged => DistanceThresholds.Ranged,
        _ => DistanceThresholds.Melee
    }).Normalize(TargetDistanceRange.DefaultFor(role));

    public void SetTargetDistance(Role role, TargetDistanceRange range) => DistanceThresholds = role switch
    {
        Role.Tank => DistanceThresholds with { Tank = range },
        Role.Healer => DistanceThresholds with { Healer = range },
        Role.Ranged => DistanceThresholds with { Ranged = range },
        _ => DistanceThresholds with { Melee = range }
    };

    public override void Deserialize(JsonElement j, JsonSerializerOptions ser)
    {
        if (!j.TryGetProperty(nameof(DistanceThresholds), out _))
        {
            var legacy = TargetDistanceRange.MeleeDefault;
            var minimum = j.TryGetProperty("MinDistance", out var min) && min.ValueKind == JsonValueKind.Number && min.TryGetSingle(out var low) ? low : legacy.Minimum;
            var maximum = j.TryGetProperty("MaxDistanceToTarget", out var max) && max.ValueKind == JsonValueKind.Number && max.TryGetSingle(out var high) ? high : legacy.Maximum;
            var range = new TargetDistanceRange(minimum, maximum).Normalize(legacy);
            if (range != legacy)
            {
                DistanceThresholds = new(range, range, range, range);
            }
        }

        base.Deserialize(j, ser);
    }

    public override bool IsFieldEnabled(string fieldName) => fieldName switch
    {
        nameof(FollowDuringCombat) or nameof(FollowOutOfCombat) or nameof(MaxDistanceToSlot) or nameof(FollowTarget) => MovementMode == AIMovementMode.Full,
        nameof(DesiredPositional) or nameof(FollowRSRDesiredPositional) => MovementMode == AIMovementMode.PositionalOnly || FollowTarget,
        _ => true
    };
}
