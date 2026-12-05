namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DRGConfig : ConfigNode
{
    // TODO: generalize to common utility
    public enum ElusiveJumpBehavior : uint
    {
        [PropertyDisplay("?? ??? (??? ??, ??)")]
        Default = 0,

        [PropertyDisplay("??? ??, ??")]
        CharacterForward = 1,

        [PropertyDisplay("??? ??, ??")]
        CameraBackward = 2,

        [PropertyDisplay("??? ??, ??")]
        CameraForward = 3,
    }

    [PropertyDisplay("??? ?? ??")]
    public ElusiveJumpBehavior ElusiveJump = ElusiveJumpBehavior.Default;
}

