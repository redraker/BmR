namespace BossMod.Dawntrail.Savage.M05SDancingGreen;

[ConfigDisplay(Order = 0x100, Parent = typeof(DawntrailConfig))]
public sealed class M05SDancingGreenConfig() : ConfigNode()
{
    [PropertyDisplay("이동하는 엑사플레어 패턴 표시", tooltip: "끄면 라이드 더 웨이브의 전체 엑사플레어 패턴을 처음부터 표시합니다. 켜면 일반 모드처럼 패턴이 이동합니다.")]
    public bool MovingExaflares = true;

    [PropertyDisplay("같은 순서의 모든 스포트라이트 위치 표시", tooltip: "켜면 자신의 순서와 일치하는 모든 스포트라이트 위치를 표시합니다.")]
    public bool ShowFromSameOrder = true;
    [PropertyDisplay("다른 순서의 모든 스포트라이트 위치 표시", tooltip: "켜면 자신의 순서와 일치하지 않는 모든 스포트라이트 위치를 표시합니다.")]
    public bool ShowFromDifferentOrder = false;

    [PropertyDisplay("스포트라이트 위치를 표시할 때까지 남은 시간")]
    [PropertySlider(0.1f, 34, Speed = 1)]
    public float SpotlightTimer = 34;
}

