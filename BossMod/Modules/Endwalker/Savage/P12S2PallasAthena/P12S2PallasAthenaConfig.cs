namespace BossMod.Endwalker.Savage.P12S2PallasAthena;

[ConfigDisplay(Order = 0x1C2, Parent = typeof(EndwalkerConfig))]
public sealed class P12S2PallasAthenaConfig() : ConfigNode()
{
    [PropertyDisplay("판게네시스: 탑 배정 방식")]
    [PropertyCombo("2+0: 첫 탑은 짧은 색상과 불안정 0명이 처리하고, 두 사람 모두 두 번째 탑에서 북쪽으로 이동", "2+1: 첫 탑은 짧은 색상과 불안정 1명이 처리하고, 두 사람은 서로 다른 두 번째 탑으로 이동")]
    public bool PangenesisFirstStack = true;
}

