namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class GNBConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '번개 탄환'을 너무 일찍 사용하지 않음", tooltip: "카운트다운 중 번개 탄환을 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
    public bool ForbidEarlyLightningShot = true;
}

