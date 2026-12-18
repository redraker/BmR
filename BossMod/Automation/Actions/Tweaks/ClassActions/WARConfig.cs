namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class WARConfig : ConfigNode
{
    [PropertyDisplay("일대일 결투를 자신에게 우선 사용 (스마트 대상 지정 필요, 마우스오버로 변경 가능)", tooltip: "사용자 지정 입력 대기열을 켠 경우에만 작동합니다. RSR이 로드된 동안에는 스마트 대상 지정이 비활성화됩니다.")]
    public bool HolmgangSelf = true;

    [PropertyDisplay("전투 시작 전 도끼 던지기 조기 사용 방지", tooltip: "카운트다운 중 도끼 던지기를 너무 일찍 사용하지 않도록 합니다. 사용자 지정 입력 대기열을 켠 경우에만 작동합니다.")]
    public bool ForbidEarlyTomahawk = true;
}
