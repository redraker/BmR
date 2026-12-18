namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class SCHConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '기염법'을 너무 일찍 사용하지 않음", tooltip: "카운트다운 중 기염법을 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
    public bool ForbidEarlyBroil = true;
}

