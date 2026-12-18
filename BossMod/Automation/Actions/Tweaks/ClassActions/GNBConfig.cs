namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class GNBConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '번개 탄환'을 너무 일찍 사용하지 않음", tooltip: "Stops a Lightning Shot you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyLightningShot = true;
}

