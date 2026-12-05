namespace BossMod.Autorotation;

[ConfigDisplay(Name = "자동 전투 (Combat Reborn 미지원)", Order = 5)]
public sealed class AutorotationConfig : ConfigNode
{
    [PropertyDisplay("게임 내 UI 표시")]
    public bool ShowUI = false;

    public enum DtrStatus
    {
        [PropertyDisplay("사용 안 함")]
        None,
        [PropertyDisplay("텍스트만")]
        TextOnly,
        [PropertyDisplay("아이콘 포함")]
        Icon
    }

    [PropertyDisplay("서버 정보 표시줄에 활성 프리셋 표시")]
    [PropertyRadio]
    public DtrStatus ShowDTR = DtrStatus.None;

    [PropertyDisplay("VBM 기본 프리셋 숨기기", tooltip: "기본 제공되는 VBM Default, VBM AI, VBM Multibox 프리셋이 필요하지 않으면 자동 전투, AI, 프리셋 편집기 창에서 숨깁니다.")]
    public bool HideDefaultPresets = true;

    public bool SuggestHealerAI = true;

    [PropertyDisplay("월드에 방향 위치 힌트 표시", tooltip: "대상의 측면이나 후방으로 이동해야 하는 방향 위치 기술의 힌트를 표시합니다.")]
    public bool ShowPositionals = false;

    [PropertyDisplay("RotationSolverReborn이 지정한 방향 위치 사용", tooltip: "켜면 'Misc AI: 지정한 방향 위치로 이동' 자동 전투 모듈이 방향 위치 설정을 덮어쓰고 IPC로 전달된 RotationSolverReborn의 요청을 사용합니다. 허수아비에는 적용되지 않습니다.")]
    public bool FollowRSRDesiredPositional = true;

    [PropertyDisplay("사망 시 자동 전투 비활성화")]
    public bool ClearPresetOnDeath = true;

    [PropertyDisplay("전투 종료 시 자동 전투 비활성화")]
    public bool ClearPresetOnCombatEnd = false;

    [PropertyDisplay("유인 함정 발동 시 자동 전투 비활성화", tooltip: "심층 던전에서만 적용됩니다.")]
    public bool ClearPresetOnLuring = false;

    [PropertyDisplay("전투 종료 시 강제 비활성화된 자동 전투 다시 활성화")]
    public bool ClearForceDisableOnCombatEnd = true;

    [PropertyDisplay("조기 전투 시작 임계값", tooltip: "카운트다운이 이 값보다 많이 남은 상태에서 누군가 보스와 전투를 시작하면 기습 전투 시작으로 간주해 자동 전투를 강제로 비활성화합니다.")]
    [PropertySlider(0, 30, Speed = 1)]
    public float EarlyPullThreshold = 1.5f;

    [PropertyDisplay("카운트다운 없이 보스 전투 시작 시 자동 전투 비활성화", tooltip: "쿨다운 계획이 활성화된 경우에만 적용됩니다.")]
    public bool PlannedPullSafety = true;
}
