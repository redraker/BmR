namespace BossMod.Dawntrail.Extreme.Ex3QueenEternal;

[ConfigDisplay(Order = 0x010, Parent = typeof(DawntrailConfig))]
sealed class Ex3QueenEternalConfig() : ConfigNode()
{
    [PropertyDisplay("절대 권위: 섬광을 무시하고 함께 모임")]
    public bool AbsoluteAuthorityIgnoreFlares = true;

    [PropertyDisplay("서쪽/동쪽 연결선 고정 다리 위치", tooltip: "서유럽/북미 파티 찾기에서는 교차하지 않는 서쪽/동쪽 늘어나는 연결선을 주로 사용하며, 일본에서는 보통 다른 방식을 사용합니다.")]
    [PropertyCombo("No crossing", "Cross (JP)")]
    public bool SideTethersCrossStrategy = false;
}

