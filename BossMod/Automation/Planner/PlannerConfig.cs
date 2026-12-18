using Dalamud.Interface;

namespace BossMod.Autorotation;

[ConfigDisplay(Name = "쿨다운 플래너", Order = 5)]
public sealed class PlannerConfig : ConfigNode
{
    [SectionStart("인터페이스", icon: FontAwesomeIcon.Desktop)]
    [PropertyDisplay("쿨다운 계획 창 표시")]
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

    [PropertyDisplay("서버 정보 표시줄에 프리셋 및 계획 상태 표시")]
    [PropertyRadio]
    public DtrStatus ShowDTR = DtrStatus.None;

    [PropertyDisplay("게임 화면에 측후면 힌트 표시", tooltip: "측후면 기술 사용 시 대상의 측면 또는 후면으로 이동해야 하는지 표시합니다.")]
    public bool ShowPositionals = false;

    [SectionStart("자동 일시 중지", icon: FontAwesomeIcon.PauseCircle)]
    [PropertyDisplay("사망 시 쿨다운 계획 일시 중지")]
    public bool SuspendPlanOnDeath = true;

    [PropertyDisplay("유인 함정 발동 시 쿨다운 계획 일시 중지", tooltip: "딥 던전에서만 적용됩니다.")]
    public bool SuspendPlanOnLuring = false;

    [PropertyDisplay("전투 종료 시 일시 중지된 쿨다운 계획 재개")]
    public bool ResumePlanOnCombatEnd = true;

    [SectionStart("전투 시작 보호", icon: FontAwesomeIcon.ShieldAlt)]
    [PropertyDisplay("조기 전투 시작 기준", tooltip: "카운트다운이 이 값보다 많이 남았을 때 전투가 시작되면 쿨다운 계획을 일시 중지합니다.", format: "%.1f s")]
    [PropertySlider(0, 30, Speed = 1)]
    public float EarlyPullThreshold = 1.5f;

    [PropertyDisplay("카운트다운 없이 전투 시작 시 쿨다운 계획 일시 중지", tooltip: "쿨다운 계획이 활성화된 경우에 적용됩니다.")]
    public bool PlannedPullSafety = true;
}
