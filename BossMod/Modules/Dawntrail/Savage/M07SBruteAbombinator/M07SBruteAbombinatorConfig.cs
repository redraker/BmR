namespace BossMod.Dawntrail.Savage.M07SBruteAbombinator;

[ConfigDisplay(Order = 0x120, Parent = typeof(DawntrailConfig))]
public sealed class M07SBruteAbombinatorConfig() : ConfigNode()
{
    [PropertyDisplay("?? ?? ?? ?? ???")]
    public bool EnableSeedPrediction = true;

    [PropertyDisplay("???? ?? ???")]
    public bool EnableLariatPrediction = true;
}

