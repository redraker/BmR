namespace BossMod.Endwalker.Savage.P1SErichthonios;

[ConfigDisplay(Order = 0x110, Parent = typeof(EndwalkerConfig))]
public sealed class P1SConfig() : ConfigNode()
{
    public enum Corner { NW, NE, SE, SW }

    [PropertyDisplay("절제: 대칭이 아닌 패턴에서 북쪽과 교대할 모서리")]
    public Corner IntemperanceAsymmetricalSwapCorner = Corner.NW;
}

