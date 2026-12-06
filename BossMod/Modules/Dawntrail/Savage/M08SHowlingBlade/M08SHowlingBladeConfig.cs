namespace BossMod.Dawntrail.Savage.M08SHowlingBlade;

[ConfigDisplay(Order = 0x130, Parent = typeof(DawntrailConfig))]
public sealed class M08SHowlingBladeConfig() : ConfigNode()
{
    [PropertyDisplay("발판 번호 표시")]
    public bool ShowPlatformNumbers = true;

    [PropertyDisplay("발판 번호 색상:")]
    public Color[] PlatformNumberColors = [new(0xffffffff), new(0xffffffff), new(0xffffffff), new(0xffffffff), new(0xffffffff)];

    [PropertyDisplay("발판 번호 글꼴 크기")]
    [PropertySlider(0.1f, 100, Speed = 1)]
    public float PlatformNumberFontSize = 22;

    public enum ReignStrategy
    {
        [PropertyDisplay("현재 역할의 안전 지점 두 곳 모두 표시")]
        Any,
        [PropertyDisplay("투기장 중앙에서 보스를 바라볼 때 1파티는 왼쪽, 2파티는 오른쪽으로 간주")]
        Standard,
        [PropertyDisplay("투기장 중앙에서 보스를 바라볼 때 1파티는 오른쪽, 2파티는 왼쪽으로 간주")]
        Inverse,
        [PropertyDisplay("사용 안 함")]
        Disabled
    }

    [PropertyDisplay("레볼루셔너리/에미넌트 레인 위치 안내")]
    public ReignStrategy ReignHints = ReignStrategy.Standard;

    [PropertyDisplay("론 울프의 라멘트에서 리논/톡식 프렌즈 탑 위치 표시")]
    public bool LoneWolfsLamentHints = true;
}

