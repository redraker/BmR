namespace BossMod.Dawntrail.Extreme.Ex6GuardianArkveld;

[ConfigDisplay(Order = 0x150, Parent = typeof(DawntrailConfig))]
public class Ex6GuardianArkveldConfig : ConfigNode
{
    public enum LimitCutStrategy
    {
        [PropertyDisplay("정방위에서 교대 (1번은 서쪽/동쪽)")]
        Circle,
        [PropertyDisplay("짝수는 북쪽, 홀수는 남쪽")]
        EvenNorth,
    }

    [PropertyDisplay("리밋 컷 위치 안내")]
    public LimitCutStrategy LimitCutHints = LimitCutStrategy.Circle;
}

