using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod;

[ConfigDisplay(Name = "Action tweaks", Order = 4)]
public sealed class ActionTweaksConfig : ConfigNode
{
    // TODO: consider exposing max-delay to config; 0 would mean 'remove all delay', max-value would mean 'disable'
    [PropertyDisplay("즉시 시전 기술의 지연으로 추가된 애니메이션 잠금 제거 (툴팁 필독)", tooltip: "XivAlexander 또는 NoClippy와 함께 사용하지 마세요. 감지되면 자동으로 비활성화되어야 하지만, 반드시 직접 확인하세요!")]
    public bool RemoveAnimationLockDelay = false;

    [PropertyDisplay("애니메이션 잠금 최대 시뮬레이션 지연 (툴팁 필독)", tooltip: "애니메이션 잠금을 제거할 때 적용할 최대 시뮬레이션 지연 시간(밀리초)입니다. 필수 설정이며 0으로 줄일 수 없습니다. 자동 전투 사용 중 20ms로 설정하면 기술 3중 끼워넣기가 가능해집니다. 이를 방지하려면 최소 26ms로 설정하세요. 20ms 설정은 FFLogs에서 허용되며 로그에 문제를 일으키지 않는 것으로 알려져 있습니다.")]
    [PropertySlider(20, 50, Speed = 0.1f)]
    public int AnimationLockDelayMax = 20;

    [PropertyDisplay("프레임 저하로 추가되는 재사용 대기시간 제거", tooltip: "프레임 속도와 관계없이 대기 중인 기술이 즉시 실행되도록 재사용 대기시간과 애니메이션 잠금을 조정합니다.")]
    public bool RemoveCooldownDelay = false;

    [PropertyDisplay("시전 중 이동 방지", tooltip: "Rotation Solver Reborn의 자동 전투가 활성화된 동안에는 적용되지 않습니다.", tags: ["slidecast"])]
    public bool PreventMovingWhileCasting = false;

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

    [PropertyDisplay("누르고 있는 동안 시전 중 이동 허용", tooltip: "위의 시전 중 이동 방지 설정도 켜야 합니다.", tags: ["slidecast"])]
    public ModifierKey MoveEscapeHatch = ModifierKey.None;

    [PropertyDisplay("대상이 죽으면 시전 자동 취소")]
    public bool CancelCastOnDeadTarget = false;

    [PropertyDisplay("열광과 유사한 기믹이 임박하면 이동과 기술 실행 방지 (0이면 비활성화, 핑에 따라 임계값을 높이세요)")]
    [PropertySlider(0, 10, Speed = 0.01f)]
    public float PyreticThreshold = 1.0f;

    [PropertyDisplay("자동 방향 전환: 정상 이동 방향과 강제 이동 방향의 각도가 이 임계값을 넘으면 이동 방지 (180이면 비활성화)")]
    [PropertySlider(0, 180)]
    public float MisdirectionThreshold = 180f;

    [PropertyDisplay("기술 사용 후 캐릭터 방향 복원")]
    public bool RestoreRotation = false;

    [PropertyDisplay("마우스를 올린 대상에게 기술 사용")]
    public bool PreferMouseover = false;

    public bool SmartTargeting = false;

    [PropertyDisplay("직접 누른 기술에 사용자 지정 입력 대기열 사용", tooltip: "자동 전투와 더 잘 연동합니다. 자동 전투 도중 치유 기술을 직접 눌렀을 때 기술을 3중으로 끼워 넣거나 전역 재사용 대기시간이 밀리는 일을 방지합니다.")]
    public bool UseManualQueue = false;

    [PropertyDisplay("장판 안으로 돌진하지 않도록 방지", tooltip: "대상 지정 돌진 기술(예: 전사의 맹공격)이 위험 구역으로 이동시키는 경우 자동 사용을 막습니다. 전투 모듈이 없는 콘텐츠에서는 예상대로 동작하지 않을 수 있습니다.\n\n직접 누른 기술에 사용자 지정 입력 대기열 사용을 켜면 수동 돌진에도 적용됩니다.")]
    public bool DashSafety = true;

    [PropertyDisplay("거리 좁히기 기술뿐 아니라 모든 돌진에 적용", tooltip: "뒤로 돌진(예: 사무라이의 야천), 순간이동(예: 닌자의 축지), 이동 거리가 고정된 돌진(예: 용기사의 교묘한 점프)도 포함합니다.")]
    public bool DashSafetyExtra = true;

    [PropertyDisplay("자동 공격 관리", tooltip: "카운트다운 중 자동 공격이 일찍 시작되지 않게 하고, 전투 시작·대상 변경·자동 공격을 명시적으로 취소하지 않는 기술 사용 시 자동 공격을 시작합니다.")]
    public bool AutoAutos = false;

    [PropertyDisplay("기술 사용 시 자동으로 탈것에서 내리기")]
    public bool AutoDismount = true;

    [PropertyDisplay("공격 금지 대상 허용", tooltip: "일부 모듈은 조기 전멸을 막기 위해 특정 대상 공격을 금지합니다. AI가 켜져 있으면 이 설정은 무시됩니다.")]
    public bool PreventForbiddenTargets = true;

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

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        ImGui.AlignTextToFramePadding();
        UIMisc.HelpMarker("If the usual (mouseover/primary) target is not valid for an action, select the next best target automatically (e.g. co-tank for Shirk)");
        ImGui.SameLine();
        var rsrEnabled = IsRSREnabled();
        using var color = ImRaii.PushColor(ImGuiCol.Text, 0xFF0000FFu, rsrEnabled);
        if (ImGui.Checkbox("Smart ability targeting (Do not use with RSR)", ref SmartTargeting))
        {
            Modified.Fire();
        }
    }
}
