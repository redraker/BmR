namespace BossMod.Dawntrail.Chaotic.Ch01CloudOfDarkness;

[ConfigDisplay(Order = 0x020, Parent = typeof(DawntrailConfig))]
sealed class Ch01CloudOfDarknessConfig() : ConfigNode()
{
    [PropertyDisplay("점유된 타일을 레이더에 표시", tooltip: "AI가 점유된 타일을 밟지 않도록 하는 데 필요합니다.")]
    public bool ShowOccupiedTiles = true;
}

