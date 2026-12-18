namespace BossMod.Endwalker.Savage.P8S2;

[ConfigDisplay(Order = 0x182, Parent = typeof(EndwalkerConfig))]
public sealed class P8S2Config() : ConfigNode()
{
    [PropertyDisplay("끝없는 파괴: 탱커/힐러는 오른쪽 사용")]
    public bool LimitlessDesolationTHRight = false;

    [PropertyDisplay("고차원 개념 1: 지속시간이 긴 디버프는 남쪽 탑 처리")]
    public bool HC1LongGoS = true;
}

