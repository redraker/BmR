namespace BossMod.Endwalker.Savage.P4S2Hesperos;

[ConfigDisplay(Order = 0x142, Parent = typeof(EndwalkerConfig))]
public sealed class P4S2Config() : ConfigNode()
{
    [PropertyDisplay("4막: 어둠 디버프가 있는 탑을 처리하려면 반시계 방향으로 1/8 이동")]
    public bool Act4DarkSoakCCW = false;

    [PropertyDisplay("4막: 물 연결선을 끊으려면 반시계 방향으로 3/8 이동")]
    public bool Act4WaterBreakCCW = false;

    [PropertyDisplay("마지막 기믹: 딜러가 먼저 디버프 해제")]
    public bool CurtainCallDDFirst = false;
}

