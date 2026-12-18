namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class SCHConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 '기염법'을 너무 일찍 사용하지 않음", tooltip: "Stops a Broil you press during the countdown from going off too early. Only works while 'Use custom queueing for manually pressed actions' is on.")]
    public bool ForbidEarlyBroil = true;
}

