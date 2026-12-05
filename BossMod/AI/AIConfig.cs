namespace BossMod.AI;

public enum AIMovementMode
{
    [PropertyDisplay("전체")]
    Full,
    [PropertyDisplay("방향 맞춤 전용")]
    PositionalOnly
}

[ConfigDisplay(Name = "Automovement", Order = 7)]
sealed class AIConfig : ConfigNode
{
    [PropertyDisplay("따라갈 파티원", tooltip: "자동 이동을 켰을 때 AI가 따라가고 지원할 파티원입니다. 보통 자신을 선택합니다.", renderer: typeof(AIFollowSlotRenderer))]
    public int FollowSlot = 0;

    [PropertyDisplay("이동 방식", tooltip: "전체: 기믹을 피하고, 선택한 파티원이나 대상을 따라가며, 방향 맞춤 위치로 이동합니다.\n방향 맞춤 전용: 근접 거리에서 대상의 측면이나 후방으로만 이동합니다. 기믹 회피, 파티원 추적, 대상까지 이동은 하지 않으며 위험 구역에 있어도 이동시키지 않습니다.")]
    [PropertyRadio]
    public AIMovementMode MovementMode = AIMovementMode.Full;

    [PropertyDisplay("이동 일시 중지", tooltip: "모든 자동 이동을 중지합니다. 대상 지정과 AI 자동 전투 프리셋은 계속 작동합니다. 다른 플러그인이 일시적으로 이 기능을 켤 수 있습니다.")]
    public bool ForbidMovement = false;

    [PropertyDisplay("탈것에 탔을 때 대기", tooltip: "탈것에 타고 있는 동안 AI가 이동하거나 대상을 선택하지 않습니다.")]
    public bool ForbidAIMovementMounted = false;

    [PropertyDisplay("전투 중에도 따라가기", tooltip: "따라가는 파티원이 전투 중일 때도 계속 추적합니다. 대상 추적에도 이 설정이 필요합니다.")]
    public bool FollowDuringCombat = true;

    [PropertyDisplay("보스 전투 중에도 따라가기", tooltip: "보스 모듈이 실행 중일 때도 계속 추적합니다. 끄면 보스 모듈만으로 위치를 결정합니다.")]
    public bool FollowDuringActiveBossModule = true;

    [PropertyDisplay("비전투 중 따라가기")]
    public bool FollowOutOfCombat = false;

    [PropertyDisplay("추적 거리", tooltip: "따라가는 파티원과 유지할 거리입니다.")]
    [PropertySlider(0f, 30f, Speed = 0.1f)]
    public float MaxDistanceToSlot = 1f;

    [PropertyDisplay("따라가는 파티원을 주시 대상으로 지정")]
    public bool FocusTargetMaster = false;

    [PropertyDisplay("현재 대상을 따라가기", tooltip: "대상이 있으면 따라가는 파티원 대신 대상 근처에 머뭅니다. 위의 추적 설정에 따라 동작 시점이 결정됩니다.")]
    public bool FollowTarget = true;

    [PropertyDisplay("대상과의 거리", tooltip: "대상의 피격 판정 범위 가장자리부터 유지할 거리입니다.")]
    [PropertySlider(0f, 30f, Speed = 0.1f)]
    public float MaxDistanceToTarget = 2.6f;

    [PropertyDisplay("대상과의 최소 거리", tooltip: "대상의 피격 판정 범위 가장자리에서 이 거리보다 가까워지지 않습니다. 0이면 비활성화됩니다.")]
    [PropertySlider(0f, 25f, Speed = 0.1f)]
    public float MinDistance = 0f;

    [PropertyDisplay("방향 위치", tooltip: "대상 주변에서 설 위치입니다. 방향 맞춤 전용 이동, 또는 AI 자동 전투 프리셋 없이 대상을 추적하는 전체 이동에서 사용됩니다. 대상이 시전 중이 아니라면 자신을 공격하는 동안 측면과 후방은 선택하지 않습니다.")]
    [PropertyCombo(["모두", "측면", "후방", "전방"])]
    [PropertyRadio]
    public Positional DesiredPositional = Positional.Any;

    [PropertyDisplay("Rotation Solver Reborn의 방향 위치 사용", tooltip: "Rotation Solver Reborn이 방향 위치를 요청할 때 위 설정보다 우선 사용합니다.")]
    public bool FollowRSRDesiredPositional = true;

    [PropertyDisplay("기술 사용 안 함", tooltip: "AI 자동 전투 프리셋이 대상을 선택하거나 기술을 사용하지 않습니다. 이동은 계속 작동합니다.")]
    public bool ForbidActions = false;

    [PropertyDisplay("대상 직접 지정", tooltip: "AI 자동 전투 프리셋이 대상을 직접 고르는 대신 플레이어가 지정한 대상을 공격합니다.")]
    public bool ManualTarget = false;

    [PropertyDisplay("비전투 중 일정 시간 후 대기", tooltip: "따라가는 파티원이 비전투 상태에서 한동안 멈춰 있으면 AI가 대상 지정과 자동 전투 프리셋 사용을 중지합니다. 움직이면 다시 활성화됩니다.")]
    public bool AutoAFK = false;

    [PropertyDisplay("대기 전 비전투 시간", tooltip: "AI가 대기 상태가 되기까지 움직이지 않고 비전투 상태로 있어야 하는 시간(초)입니다.")]
    [PropertySlider(0f, 300f)]
    public float AFKModeTimer = 10f;

    [PropertyDisplay("자동 이동 창 표시", tooltip: "자동 이동을 켜고 끄거나 자주 사용하는 설정을 바꾸는 작은 창입니다. /bmrai ui 명령으로도 열 수 있습니다.")]
    public bool DrawUI = false;

    [PropertyDisplay("서버 정보 표시줄에 상태 표시", tooltip: "자동 이동이 켜져 있는지 표시합니다. 클릭하면 자동 이동을 켜거나 끕니다.")]
    public bool ShowDTR = false;

    [PropertyDisplay("채팅에 /bmrai 명령 결과 표시")]
    public bool EchoToChat = true;

    [PropertyDisplay("반응 지연", tooltip: "새 안전 지대를 찾은 뒤 이동하기까지 기다리는 시간입니다. 값을 높이면 제때 안전 지대에 도달하지 못할 수 있습니다. 기믹이 빠른 전투에서는 낮게 설정하세요.")]
    [PropertySlider(0f, 2f, Speed = 0.01f)]
    public double MoveDelay = default;

    [PropertyDisplay("위험 구역에서 추가로 떨어질 거리", tooltip: "위험 구역에서 최소 이 거리만큼 떨어진 위치를 선호합니다. 경로 탐색이 위치를 찾을 수 있도록 최대 3얄름으로 제한됩니다.")]
    [PropertySlider(0f, 3f, Speed = 0.1f)]
    public float PreferredDistance = 0f;

    [PropertyDisplay("장애물 지도 불러오지 않기", tooltip: "장애물 지도는 경로 탐색에 벽과 절벽 위치를 알려줍니다. 일부 심층 던전에서 이동이 막히는 경우에만 켜세요.")]
    public bool DisableObstacleMaps = false;

    [PropertyDisplay("다른 게임 창에 키 입력 전달", tooltip: "여러 게임 클라이언트를 동시에 실행할 때만 유용합니다. 일부 컴퓨터에서 끊김을 일으킬 수 있으니 필요할 때만 켜세요.")]
    public bool BroadcastToSlaves = false;

    public string? AIAutorotPresetName;
}
