namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class WHMConfig : ConfigNode
{
    [PropertyDisplay("에테르 이동 방향을 카메라 방향에 맞춤")]
    public bool AlignDashToCamera = false;
}

