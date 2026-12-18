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
    [PropertyDisplay("전투 중 따라가기", tooltip: "따라가는 파티원이 전투 중일 때도 계속 따라갑니다. 공격 대상 추적에도 이 설정이 필요합니다.")]
    public bool FollowDuringCombat = true;

    [PropertyDisplay("보스 전투 중 따라가기", tooltip: "보스 모듈이 실행 중일 때도 계속 따라갑니다. 끄면 보스 모듈이 위치를 결정합니다.", depends: nameof(FollowDuringCombat))]
    public bool FollowDuringActiveBossModule = true;

    [PropertyDisplay("비전투 중 따라가기")]
    public bool FollowOutOfCombat = false;

    [PropertyDisplay("따라가기 거리", tooltip: "따라가는 파티원과 유지할 거리입니다.", format: "%.1f y", step: 0.1f)]
    [PropertySlider(0f, 30f, Speed = 0.1f)]
    public float MaxDistanceToSlot = 1f;

    [PropertyDisplay("따라가는 파티원을 주시 대상으로 지정")]
    public bool FocusTargetMaster = false;

    [PropertyDisplay("공격 대상 따라가기", tooltip: "대상이 있으면 파티원을 따라가는 대신 공격 대상 근처에 머무릅니다. 실행 조건은 위의 따라가기 설정을 따릅니다.")]
    public bool FollowTarget = true;

    [PropertyDisplay("역할별 거리 설정", tooltip: "역할별로 대상과의 최소 및 최대 거리를 설정합니다. 최소값 0은 최소 거리 제한을 비활성화합니다.", depends: nameof(FollowTarget), tags: ["방어 역할", "회복 역할", "근거리 공격 역할", "원거리 공격 역할"], renderer: typeof(AIDistanceThresholdsRenderer))]
    public RoleDistanceThresholds DistanceThresholds = new(TargetDistanceRange.MeleeDefault, TargetDistanceRange.RangedDefault, TargetDistanceRange.MeleeDefault, TargetDistanceRange.RangedDefault);

    [SectionStart("측후면", icon: FontAwesomeIcon.Crosshairs)]
    [PropertyDisplay("공격 방향", tooltip: "대상 주변에서 머무를 위치입니다. 측후면 전용 이동과 전체 이동의 대상 추적에 적용되며 프리셋이 지정하면 해당 설정을 따릅니다. 대상이 자신을 공격 중이면 시전 중인 경우를 제외하고 측후면 이동을 생략합니다.")]
    [PropertyCombo(["무관", "측면", "후면", "정면"])]
    [PropertyRadio]
    public Positional DesiredPositional = Positional.Any;

    [PropertyDisplay("RSR의 측후면 요구 사항 사용", tooltip: "Rotation Solver Reborn에서 측후면을 요청하면 해당 방향을 우선 사용합니다.")]
    public bool FollowRSRDesiredPositional = true;

    [PropertyDisplay("WrathCombo 측후면 자동 연동", tooltip: "WrathCombo의 다음 확정된 측후면 기술에 맞춰 이동합니다. 유효한 정보가 없거나 진북 효과가 적용된 동안에는 측후면 이동을 대기합니다. 대상 따라가기 설정과 독립적으로 작동합니다.")]
    public bool FollowWrathDesiredPositional = false;

    [PropertyDisplay("WrathCombo 측후면 경계 여유", tooltip: "측면과 후면의 경계에서 이 거리만큼 안쪽으로 이동합니다. 경계에서 위치 이동이 반복될 때 값을 높일 수 있습니다.", depends: nameof(FollowWrathDesiredPositional), format: "%.1f y", step: 0.1f)]
    [PropertySlider(0.5f, 2f, Speed = 0.1f)]
    public float WrathPositionalEdgeBuffer = 1.2f;

    [SectionStart("고급", icon: FontAwesomeIcon.Cogs)]
    [PropertyDisplay("반응 지연", tooltip: "새 안전 위치를 찾은 뒤 이동을 시작하기까지 대기할 시간입니다. 값이 너무 크면 회피가 늦어질 수 있습니다.", format: "%.2f s", step: 0.05f)]
    [PropertySlider(0f, 2f, Speed = 0.01f)]
    public double MoveDelay = default;

    [PropertyDisplay("위험 범위와 추가 거리", tooltip: "위험 범위에서 설정 거리 이상 떨어진 위치를 우선합니다. 경로 탐색을 위해 최대 3얄름으로 제한됩니다.", format: "%.1f y", step: 0.1f)]
    [PropertySlider(0f, 3f, Speed = 0.1f)]
    public float PreferredDistance = 0f;

    [PropertyDisplay("장애물 지도 사용", tooltip: "장애물 지도를 통해 벽과 낭떠러지를 확인합니다. 일부 딥 던전 등에서 이동이 멈출 때만 끄세요.")]
    public bool UseObstacleMaps = true;

#if DEBUG
    [PropertyDisplay("NavReborn으로 동적 장애물 회피", tooltip: "모듈이나 장애물 지도가 없는 지역에서 NavReborn의 이동 가능한 지형 데이터를 사용합니다. NavReborn이 로드되어 있어야 합니다.", depends: nameof(UseObstacleMaps))]
    public bool UseNavReborn = true;
#else
    public bool UseNavReborn => false;
#endif

    [PropertyDisplay("다른 게임 창에 키 입력 전달", tooltip: "여러 게임 창을 동시에 조작할 때 사용합니다. 일부 PC에서 끊김이 발생할 수 있습니다.")]
    public bool BroadcastToSlaves = false;

    [SectionStart("프리셋", icon: FontAwesomeIcon.Bolt)]
    [PropertyDisplay("기술 사용", tooltip: "자동 이동이 대상을 선택하고 전력 질주 같은 기술을 사용하도록 허용합니다. 끄면 이동만 수행하고 대상 지정 및 기술은 직접 조작합니다.")]
    public bool AllowActions = false;

    [PropertyDisplay("수동 대상 지정", tooltip: "자동 이동 중 직접 선택한 대상을 유지합니다.")]
    public bool ManualTarget2 = true;

    [PropertyDisplay("비전투 중 자동 대기", tooltip: "비전투 중 따라가는 파티원이 일정 시간 움직이지 않으면 AI의 대상 선택을 중지합니다. 다시 움직이면 재개합니다.")]
    public bool AutoAFK = false;

    [PropertyDisplay("대기 전 시간", tooltip: "비전투 중 움직이지 않은 상태에서 자동 대기하기까지의 시간(초)입니다.", depends: nameof(AutoAFK), format: "%.0f s", step: 1f)]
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
        nameof(DesiredPositional) or nameof(FollowRSRDesiredPositional) => !FollowWrathDesiredPositional && (MovementMode == AIMovementMode.PositionalOnly || FollowTarget),
        _ => true
    };
}
