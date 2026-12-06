namespace BossMod;

[ConfigDisplay(Parent = typeof(ActionTweaksConfig))]
class RPRConfig : ConfigNode
{
    [PropertyDisplay("풀링 전에 하르페를 너무 일찍 사용하지 않음")]
    public bool ForbidEarlyHarpe = true;

    [PropertyDisplay("헬스 이그레스/인그레스 방향을 카메라 방향에 맞춤")]
    public bool AlignDashToCamera = false;
}

