namespace BossMod.Endwalker.VariantCriterion.C03AAI.C033Statice;

[ConfigDisplay(Order = 0x333, Parent = typeof(EndwalkerConfig))]
public sealed class C033SStaticeConfig() : ConfigNode()
{
    [PropertyDisplay("다트 2: 서포터는 서쪽 기준, 딜러는 동쪽 기준")]
    public bool Fireworks2Invert = false;
}

