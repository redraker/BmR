namespace BossMod.Dawntrail.Extreme.Ex6GuardianArkveld;

[ConfigDisplay(Order = 0x150, Parent = typeof(DawntrailConfig))]
public class Ex6GuardianArkveldConfig : ConfigNode
{
    public enum LimitCutStrategy
    {
        [PropertyDisplay("????? ?? (1?? ??/??)")]
        Circle,
        [PropertyDisplay("??? ??, ??? ??")]
        EvenNorth,
    }

    [PropertyDisplay("?? ? ?? ??")]
    public LimitCutStrategy LimitCutHints = LimitCutStrategy.Circle;
}

