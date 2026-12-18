using Dalamud.Interface;

namespace BossMod;

[ConfigDisplay(Name = "기술 조정", Order = 4)]
public sealed class ActionTweaksConfig : ConfigNode
{
    [SectionStart("기술", icon: FontAwesomeIcon.Bolt)]
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PropertyDisplay("즉시 시전 기술의 지연으로 추가된 애니메이션 잠금 제거 (툴팁 필독)", tooltip: "XivAlexander 또는 NoClippy와 함께 사용하지 마세요. 감지되면 자동으로 비활성화되어야 하지만, 반드시 직접 확인하세요!")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("애니메이션 잠금 최대 시뮬레이션 지연 (툴팁 필독)", tooltip: "애니메이션 잠금 제거 시 최대 시뮬레이션 지연을 밀리초 단위로 설정합니다. 필수 설정이며 0으로 줄일 수 없습니다. 20ms는 3중 논글쿨 입력을 허용하고 26ms 이상은 방지합니다. 개발자 안내상 최소값 20ms는 FFLogs에서 허용됩니다.", depends: nameof(RemoveAnimationLockDelay))]
    [PropertySlider(20, 50, Speed = 0.1f)]
    public int AnimationLockDelayMax = 20;

    [PropertyDisplay("프레임 저하로 추가되는 재사용 대기시간 제거", tooltip: "프레임 속도와 관계없이 입력 대기열의 기술이 즉시 실행되도록 재사용 대기시간과 애니메이션 잠금을 조정합니다.")]
    public bool RemoveCooldownDelay = false;

    [PropertyDisplay("직접 누른 기술에 사용자 지정 입력 대기열 사용", tooltip: "직접 입력한 기술을 BMR 대기열에서 처리하여 쿨다운 계획 및 자동 이동 기술과 충돌하거나 3중 논글쿨 입력 또는 GCD 지연이 발생하는 것을 방지합니다.\n스마트 대상 지정, 수동 돌진 안전 기능, 카메라 방향 돌진, 직업별 전투 시작 보호에 필요합니다.\nRotation Solver Reborn이 사용하는 기술은 이 대기열을 거치지 않습니다.")]
    public bool UseManualQueue2 = false;

    public enum ModifierKey
    {
        [PropertyDisplay("없음")]
        None,
        [PropertyDisplay("컨트롤")]
        Ctrl,
        [PropertyDisplay("알트")]
        Alt,
        [PropertyDisplay("시프트")]
        Shift,
        [PropertyDisplay("마우스 왼쪽 + 오른쪽 버튼")]
        M12
    }

    [PropertyDisplay("자동 공격 관리", tooltip: "카운트다운 중 자동 공격이 일찍 시작되지 않게 하고, 전투 시작·대상 변경·자동 공격을 명시적으로 취소하지 않는 기술 사용 시 자동 공격을 시작합니다.")]
    public bool AutoAutos = false;

    [PropertyDisplay("기술 사용 시 자동으로 탈것에서 내리기")]
    public bool AutoDismount = true;

    [PropertyDisplay("대상이 죽으면 시전 자동 취소")]
    public bool CancelCastOnDeadTarget = false;

    [SectionStart("이동", icon: FontAwesomeIcon.Running)]
    [PropertyDisplay("시전 중 이동 방지", tooltip: "Rotation Solver Reborn의 자동 전투가 활성화된 동안에는 적용되지 않습니다.", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

    [PropertyDisplay("누르고 있는 동안 시전 중 이동 허용", tooltip: "이 키를 누르고 있는 동안 시전 중 이동 방지 기능을 일시 해제합니다.", tags: ["slidecast"], depends: nameof(PreventMovingWhileCasting))]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("열기 기믹 안전 시간", tooltip: "열기와 유사한 기믹이 임박하면 이동 및 BMR이 실행하는 기술을 방지합니다. 0으로 비활성화하며, 지연 시간에 따라 안전 시간을 늘릴 수 있습니다.", format: "%.2f s")]
    [PropertySlider(0, 10, Speed = 0.01f)]
    public float PyreticThreshold = 1.0f;

    public bool SmartTargeting = false;

    [PropertyDisplay("이동 방향 혼란 자동 제한 각도", tooltip: "정상 이동 방향과 혼란 상태의 실제 이동 방향 차이가 설정 각도를 넘으면 이동을 방지합니다. 180도로 비활성화합니다.", format: "%.0f°")]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180f;

    [PropertyDisplay("기술 사용 후 캐릭터 방향 복원")]
    public bool RestoreRotation = false;

    [PropertyDisplay("장판 안으로 돌진하지 않도록 방지", tooltip: "쿨다운 계획 또는 자동 이동 중 위험 지역으로 돌진할 가능성이 있으면 BMR이 대상 지정 돌진 기술을 사용하지 않도록 합니다. 모듈이 없는 임무에서는 예상대로 동작하지 않을 수 있습니다.\n\n사용자 지정 입력 대기열을 활성화하면 직접 입력한 돌진 기술에도 적용됩니다.")]
    public bool DashSafety = true;

    [PropertyDisplay("거리 좁히기 기술뿐 아니라 모든 돌진에 적용", tooltip: "뒤로 돌진(예: 사무라이의 야천), 순간이동(예: 닌자의 축지), 이동 거리가 고정된 돌진(예: 용기사의 교묘한 점프)도 포함합니다.", depends: nameof(DashSafety))]
    public bool DashSafetyExtra = true;

    [SectionStart("대상 지정", icon: FontAwesomeIcon.Crosshairs)]
    [PropertyDisplay("마우스를 올린 대상에게 기술 사용")]
    public bool PreferMouseover = false;

    [PropertyDisplay("공격 금지 대상 허용", tooltip: "일부 모듈은 조기 전멸기 등을 방지하기 위해 특정 대상을 공격하지 않도록 설정합니다. 공격 금지 대상에 대한 BMR 기술, 자동 공격 및 시전을 중단합니다. 자동 이동 중에는 이 옵션을 꺼도 자동 공격과 시전 중단이 적용됩니다.")]
    public bool PreventForbiddenTargets2 = false;

    public enum GroundTargetingMode
    {
        [PropertyDisplay("추가 클릭으로 위치 직접 지정 (게임 기본 동작)")]
        Manual,

        [PropertyDisplay("현재 마우스 위치에 시전")]
        AtCursor,

        [PropertyDisplay("선택한 대상 위치에 시전")]
        AtTarget
    }
    [PropertyDisplay("지면 지정 기술의 대상 위치 자동 선택")]
    public GroundTargetingMode GTMode = GroundTargetingMode.Manual;

    public bool ActivateAnticheat = true;

    private static bool _rsrEnabled;
    private static long _rsrNextCheck;

    internal static bool IsRSREnabled()
    {
        var now = Environment.TickCount64;
        if (now < _rsrNextCheck)
        {
            return _rsrEnabled;
        }

        _rsrNextCheck = now + 1000;
        _rsrEnabled = false;
        try
        {
            const string rsrName = "Rotation Solver Reborn";
            foreach (var p in Service.PluginInterface.InstalledPlugins)
            {
                if ((p.Name.Equals(rsrName, StringComparison.OrdinalIgnoreCase) || p.InternalName.Equals(rsrName, StringComparison.OrdinalIgnoreCase)) && p.IsLoaded)
                {
                    _rsrEnabled = true;
                    break;
                }
            }
        }
        catch
        {

        }
        return _rsrEnabled;
    }
}
