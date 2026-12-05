namespace BossMod.Dawntrail.Savage.M07SBruteAbombinator;

[ConfigDisplay(Order = 0x120, Parent = typeof(DawntrailConfig))]
public sealed class M07SBruteAbombinatorConfig() : ConfigNode()
{
    [PropertyDisplay("씨앗 범위 공격 예측 활성화")]
    public bool EnableSeedPrediction = true;

    [PropertyDisplay("래리어트 예측 활성화")]
    public bool EnableLariatPrediction = true;
}

