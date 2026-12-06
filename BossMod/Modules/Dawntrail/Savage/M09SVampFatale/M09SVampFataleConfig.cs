namespace BossMod.Dawntrail.Savage.M09SVampFatale;

[ConfigDisplay(Order = 0x140, Parent = typeof(DawntrailConfig))]
public sealed class M09SVampFataleConfig : ConfigNode
{
    //[PropertyDisplay("추가 적 강제 대상 지정 활성화", tooltip: "데들리 도어네일을 우선 대상으로 지정합니다. 장판이 커지면 근접 역할은 도리깨로 이동합니다.")]
    //public bool EnableForcedTarget = false;

    [PropertyDisplay("에테르 방출 고정 위치 표시 (북미 / Hector)", tooltip: "파티 역할을 설정한 경우 플레이어 위치만 표시합니다.")]
    public bool ShowStaticAetherletting = false;

    [PropertyDisplay("AI 에테르 방출 고정 산개 위치 활성화 (북미 / Hector)", tooltip: "파티 역할을 설정해야 작동합니다.")]
    public bool EnableStaticAetherlettingPuddle = false;

    [PropertyDisplay("헬 인 어 셀 탑 처리 순서 표시 (북쪽부터 시계 방향 / Hector)", tooltip: "파티 역할을 설정한 경우 담당 탑만 표시합니다.")]
    public bool ShowTowerOrder = false;

    [PropertyDisplay("AI 헬 인 어 셀 탑 처리 순서 활성화 (북쪽부터 시계 방향 / Hector)", tooltip: "파티 역할을 설정해야 작동합니다.")]
    public bool EnableTowerOrder = false;

    //[PropertyDisplay("울트라소닉 앰프/산개 유도 위치 표시 (북미 / Hector)")]
    //public bool ShowUltrasonicBait = false;

    [PropertyDisplay("AI 언데드 데스매치 활성화 (첫 빛 파티 북쪽/서쪽)", tooltip: "파티 역할을 설정해야 작동합니다.")]
    public bool EnableDeathmatch = false;
}

