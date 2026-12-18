namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PLDConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '성령'을 너무 일찍 사용하지 않음", tooltip: "Stops a Holy Spirit you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyHolySpirit = true;

    [PropertyDisplay("풀링 전에 '방패 던지기'를 너무 일찍 사용하지 않음 (성령을 습득하지 않은 경우)", tooltip: "Stops a Shield Lob you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyShieldLob = true;

    public enum WingsBehavior : uint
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

    [PropertyDisplay("무기 기술의 방향", tooltip: "Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public WingsBehavior Wings = WingsBehavior.Default;
}

