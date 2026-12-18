using Dalamud.Interface;

namespace BossMod;

[ConfigDisplay(Name = "지역 콘텐츠 자동 진행", Order = 6)]
public sealed class ZoneModuleConfig : ConfigNode
{
    [SectionStart("General", icon: FontAwesomeIcon.None)]
    [PropertyCombo(["Dummy (dev work only)", "Work in progress", "Contributed", "Verified", "AI support"])]
    [PropertyDisplay("지역 모듈을 불러올 최소 완성도")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.Contributed;

    [PropertyDisplay("퀘스트 전투 및 임무 지원을 자동으로 실행")]
    public bool EnableQuestBattles = false;

    [PropertyDisplay("이동에 돌진 기술 사용 (스머지, 교묘한 점프 등)")]
    public bool UseDash = true;

    [SectionStart("Display", icon: FontAwesomeIcon.WindowMaximize)]
    [PropertyDisplay("게임 월드에 경유 지점 표시")]
    public bool ShowWaypoints = false;

    [PropertyDisplay("지역 모듈 창 이동 및 마우스 조작 잠금")]
    public bool Lock = false;

    [PropertyDisplay("지역 모듈 창을 투명하게 표시", tooltip: "Removes the black background from zone module windows. Transparency works only on the game's monitor.")]
    public bool TransparentMode = false;
}

