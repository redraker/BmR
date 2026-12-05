namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class SCHConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '기염법'을 너무 일찍 사용하지 않음")]
    public bool ForbidEarlyBroil = true;
}

