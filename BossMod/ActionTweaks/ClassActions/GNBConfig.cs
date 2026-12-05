namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class GNBConfig : ConfigNode
{
    [PropertyDisplay("?? ?? '?? ??'? ?? ?? ???? ??")]
    public bool ForbidEarlyLightningShot = true;
}

