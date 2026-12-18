namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class DRGConfig : ConfigNode
{
    // TODO: generalize to common utility
    public enum ElusiveJumpBehavior : uint
    {
        [PropertyDisplay("게임 기본값 (캐릭터 기준, 뒤쪽)")]
        Default = 0,

        [PropertyDisplay("캐릭터 기준, 앞쪽")]
        CharacterForward = 1,

        [PropertyDisplay("카메라 기준, 뒤쪽")]
        CameraBackward = 2,

        [PropertyDisplay("카메라 기준, 앞쪽")]
        CameraForward = 3,
    }

    [PropertyDisplay("교묘한 점프 방향", tooltip: "Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public ElusiveJumpBehavior ElusiveJump = ElusiveJumpBehavior.Default;
}

