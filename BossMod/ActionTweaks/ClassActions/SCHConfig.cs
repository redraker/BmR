namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class SCHConfig : ConfigNode
{
    [PropertyDisplay("?? ?? '???'? ?? ?? ???? ??")]
    public bool ForbidEarlyBroil = true;
}

