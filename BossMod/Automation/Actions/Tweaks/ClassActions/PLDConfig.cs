namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class PLDConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '성령'을 너무 일찍 사용하지 않음", tooltip: "카운트다운 중 성령을 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
    public bool ForbidEarlyHolySpirit = true;

    [PropertyDisplay("풀링 전에 '방패 던지기'를 너무 일찍 사용하지 않음 (성령을 습득하지 않은 경우)", tooltip: "카운트다운 중 방패 던지기를 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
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

    [PropertyDisplay("무기 기술의 방향", tooltip: "'직접 누른 기술에 사용자 지정 입력 대기열 사용'을 켠 경우에만 작동합니다.")]
    public WingsBehavior Wings = WingsBehavior.Default;
}

