namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PCTConfig : ConfigNode
{
    [PropertyDisplay("스머지 방향을 카메라 방향에 맞춤")]
    public bool AlignDashToCamera = false;
}

