namespace BossMod.Endwalker.Savage.P8S2;

[ConfigDisplay(Order = 0x182, Parent = typeof(EndwalkerConfig))]
public sealed class P8S2Config() : ConfigNode()
{
    [PropertyDisplay("한계 없는 황폐: 탱커/힐러는 오른쪽 사용")]
    public bool LimitlessDesolationTHRight = false;

    [PropertyDisplay("하이 컨셉 1: 지속시간이 긴 디버프는 남쪽 탑 처리")]
    public bool HC1LongGoS = true;
}

