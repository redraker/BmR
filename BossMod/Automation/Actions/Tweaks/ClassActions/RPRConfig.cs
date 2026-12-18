namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class RPRConfig : ConfigNode
{
    [PropertyDisplay("전투 시작 전 하르페 조기 사용 방지", tooltip: "카운트다운 중 하르페를 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
    public bool ForbidEarlyHarpe = true;

    [PropertyDisplay("지옥 입장 및 퇴장 방향을 카메라 방향에 맞춤", tooltip: "'직접 누른 기술에 사용자 지정 입력 대기열 사용'을 켠 경우에만 작동합니다.")]
    public bool AlignDashToCamera = false;
}
