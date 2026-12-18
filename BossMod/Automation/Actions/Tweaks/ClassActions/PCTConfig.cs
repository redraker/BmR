namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PCTConfig : ConfigNode
{
    [PropertyDisplay("스머지 방향을 카메라 방향에 맞춤", tooltip: "Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool AlignDashToCamera = false;
}

