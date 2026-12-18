namespace BossMod.Endwalker.Savage.P12S1Athena;

[ConfigDisplay(Order = 0x1C1, Parent = typeof(EndwalkerConfig))]
public sealed class P12S1AthenaConfig() : ConfigNode()
{
    public enum EngravementOfSouls1Strategy
    {
        None,

        [PropertyDisplay("서포터는 북쪽부터 시계 방향으로 배치하며, 최종 위치에서 처음 만나는 인원을 찾습니다.")]
        Default,
    }

    [PropertyDisplay("영혼 각인 1 처리 안내")]
    public EngravementOfSouls1Strategy Engravement1Hints = EngravementOfSouls1Strategy.Default;
}

