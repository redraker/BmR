namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
public sealed class MCHConfig : ConfigNode
{
    [PropertyDisplay("화염방사 시전 중 자동 전투 일시 정지")]
    public bool PauseForFlamethrower = false;
}

