using Dalamud.Interface;

namespace BossMod;

[ConfigDisplay(Name = "기술 조정", Order = 4)]
public sealed class ActionTweaksConfig : ConfigNode
{
    [SectionStart("Actions", icon: FontAwesomeIcon.Bolt)]
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PropertyDisplay("즉시 시전 기술의 지연으로 추가된 애니메이션 잠금 제거 (툴팁 필독)", tooltip: "XivAlexander 또는 NoClippy와 함께 사용하지 마세요. 감지되면 자동으로 비활성화되어야 하지만, 반드시 직접 확인하세요!")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("애니메이션 잠금 최대 시뮬레이션 지연 (툴팁 필독)", tooltip: "Configures the maximum simulated delay in milliseconds when using animation lock removal - this is required and cannot be reduced to zero. 20ms allows triple-weaving; 26ms or more prevents it. The minimum of 20ms has been accepted by FFLogs and should not cause issues with your logs.", depends: nameof(RemoveAnimationLockDelay))]
    [PropertySlider(20, 50, Speed = 0.1f)]
    public int AnimationLockDelayMax = 20;

    [PropertyDisplay("프레임 저하로 추가되는 재사용 대기시간 제거", tooltip: "Adjusts cooldowns and animation locks so queued actions go off immediately, whatever your framerate")]
    public bool RemoveCooldownDelay = false;

    [PropertyDisplay("직접 누른 기술에 사용자 지정 입력 대기열 사용", tooltip: "Sends the actions you press through BossMod's own queue, so they don't clash with the actions BossMod presses itself (cooldown plans, automovement) and can't make you triple-weave or drift your GCD.\nRequired for smart ability targeting, dash safety on manual dashes, the camera-aligned dash options and the pre-pull safeguards in the job sections.\nActions pressed by Rotation Solver Reborn don't go through this queue.")]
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

    [SectionStart("Movement", icon: FontAwesomeIcon.Running)]
    [PropertyDisplay("시전 중 이동 방지", tooltip: "Rotation Solver Reborn의 자동 전투가 활성화된 동안에는 적용되지 않습니다.", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

    [PropertyDisplay("누르고 있는 동안 시전 중 이동 허용", tooltip: "While this is held, you can move even though movement while casting is prevented.", tags: ["slidecast"], depends: nameof(PreventMovingWhileCasting))]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("Pyretic safety threshold", tooltip: "Prevents movement, and the actions BossMod presses (custom queueing, cooldown plans, automovement), when pyretic-like mechanics are imminent. Set to 0 to disable, otherwise increase the threshold depending on your ping.", format: "%.2f s")]
    [PropertySlider(0, 10, Speed = 0.01f)]
    public float PyreticThreshold = 1.0f;

    public bool SmartTargeting = false;

    [PropertyDisplay("Auto misdirection threshold", tooltip: "Prevents movement under misdirection if the angle between normal and misdirected movement is greater than this threshold. Set to 180 to disable.", format: "%.0f°")]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180f;

    [PropertyDisplay("기술 사용 후 캐릭터 방향 복원")]
    public bool RestoreRotation = false;

    [PropertyDisplay("장판 안으로 돌진하지 않도록 방지", tooltip: "Stops BossMod from pressing a targeted dash (like WAR Onslaught) from a cooldown plan or automovement if it would move you into a dangerous area. May not work as expected in instances that do not have modules.\n\nThis option will also apply to manually pressed dashes if you have \"Use custom queueing for manually pressed actions\" enabled.")]
    public bool DashSafety = true;

    [PropertyDisplay("거리 좁히기 기술뿐 아니라 모든 돌진에 적용", tooltip: "뒤로 돌진(예: 사무라이의 야천), 순간이동(예: 닌자의 축지), 이동 거리가 고정된 돌진(예: 용기사의 교묘한 점프)도 포함합니다.", depends: nameof(DashSafety))]
    public bool DashSafetyExtra = true;

    [SectionStart("Targeting", icon: FontAwesomeIcon.Crosshairs)]
    [PropertyDisplay("마우스를 올린 대상에게 기술 사용")]
    public bool PreferMouseover = false;

    [PropertyDisplay("공격 금지 대상 허용", tooltip: "Some modules want to prevent attacking certain targets, for example to prevent an early enrage. Blocks the actions BossMod presses (including custom queueing), stops auto-attacks and cancels casts at forbidden targets. Auto-attacks and cast cancelling also apply while automovement is active, even with this off.")]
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
