namespace BossMod;

[ConfigDisplay(Name = "Full duty automation", Order = 6)]
public sealed class ZoneModuleConfig : ConfigNode
{
    [PropertyDisplay("지역 모듈을 불러올 최소 완성도")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.Contributed;

    [PropertyDisplay("퀘스트 전투 및 임무 지원을 자동으로 실행")]
    public bool EnableQuestBattles = false;

    [PropertyDisplay("게임 월드에 경유 지점 표시")]
    public bool ShowWaypoints = false;

    [PropertyDisplay("이동에 돌진 기술 사용 (스머지, 교묘한 점프 등)")]
    public bool UseDash = true;

    [PropertyDisplay("지역 모듈 창 이동 및 마우스 조작 잠금")]
    public bool Lock = false;

    [PropertyDisplay("지역 모듈 창을 투명하게 표시", tooltip: "지역 모듈 창의 검은 테두리를 제거합니다. 레이더를 다른 모니터로 옮기면 작동하지 않습니다.")]
    public bool TransparentMode = false;
}

