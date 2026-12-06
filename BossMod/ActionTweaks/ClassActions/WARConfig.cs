namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class WARConfig : ConfigNode
{
    [PropertyDisplay("자신을 대상으로 하는 일대일 결투를 우선합니다. 스마트 대상 지정이 필요하며 마우스 오버 대상으로 변경할 수 있습니다.")]
    public bool HolmgangSelf = true;

    [PropertyDisplay("풀링 전에 도끼 던지기를 너무 일찍 사용하지 않음")]
    public bool ForbidEarlyTomahawk = true;
}

