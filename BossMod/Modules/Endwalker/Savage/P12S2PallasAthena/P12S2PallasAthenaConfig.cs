namespace BossMod.Endwalker.Savage.P12S2PallasAthena;

[ConfigDisplay(Order = 0x1C2, Parent = typeof(EndwalkerConfig))]
public sealed class P12S2PallasAthenaConfig() : ConfigNode()
{
    [PropertyDisplay("판게네시스: 탑 배정 방식")]
    [PropertyCombo("2+0: 남은 시간이 적은 색상과 불안정 0명이 첫 탑을 처리하고, 두 사람 모두 2번 탑에서 북쪽으로 이동", "2+1: 남은 시간이 적은 색상과 불안정 1명이 첫 탑을 처리하고, 두 사람은 서로 다른 2번 탑으로 이동")]
    public bool PangenesisFirstStack = true;
}

