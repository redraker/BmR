namespace BossMod.Dawntrail.Foray.ForkedTowerMagic.Normal.FTMN4Index;

[ConfigDisplay(Order = 0x174, Parent = typeof(DawntrailConfig))]
public sealed class FTMN4IndexConfig : ConfigNode
{
    [PropertyDisplay("소환 시 AI가 가장 가까운 추가 적을 대상으로 지정")]
    public bool ForceAddTargeting = false;

    [PropertyDisplay("추가 적과 현재 대상이 없으면 AI가 보스를 대상으로 지정")]
    public bool ForceBossTargeting = false;
}

