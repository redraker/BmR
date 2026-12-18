namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DNCConfig : ConfigNode
{
    [PropertyDisplay("앙 아방의 방향을 카메라 방향에 맞춤", tooltip: "'직접 누른 기술에 사용자 지정 입력 대기열 사용'을 켠 경우에만 작동합니다.")]
    public bool AlignDashToCamera = false;
}

