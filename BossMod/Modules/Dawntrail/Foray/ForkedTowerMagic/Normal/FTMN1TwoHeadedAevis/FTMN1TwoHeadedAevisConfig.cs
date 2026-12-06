namespace BossMod.Dawntrail.Foray.ForkedTowerMagic.Normal.FTMN1TwoHeadedAevis;

[ConfigDisplay(Order = 0x171, Parent = typeof(DawntrailConfig))]
public sealed class FTMN1TwoHeadedAevisConfig : ConfigNode
{
    [PropertyDisplay("AI가 지정된 머리를 대상으로 지정")]
    public bool ForceTargeting = false;
}

