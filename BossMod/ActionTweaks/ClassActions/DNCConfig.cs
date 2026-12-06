namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DNCConfig : ConfigNode
{
    [PropertyDisplay("앙 아방의 방향을 카메라 방향에 맞춤")]
    public bool AlignDashToCamera = false;
}

