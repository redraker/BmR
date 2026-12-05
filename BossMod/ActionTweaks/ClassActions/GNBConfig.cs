namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class GNBConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '번개 탄환'을 너무 일찍 사용하지 않음")]
    public bool ForbidEarlyLightningShot = true;
}

