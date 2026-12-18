namespace BossMod.Endwalker.Ultimate.DSW2;

[ConfigDisplay(Order = 0x201, Parent = typeof(EndwalkerConfig))]
public sealed class DSW2Config() : ConfigNode()
{
    [PropertyDisplay("P2 성역의 서약 (돌진): 파티 배정")]
    [GroupDetails(["서쪽/건너편", "동쪽/후방"])]
    [GroupPreset("기본 4인 파티", [0, 1, 0, 1, 0, 1, 0, 1])]
    [GroupPreset("반전 4인 파티", [1, 0, 1, 0, 1, 0, 1, 0])]
    public GroupAssignmentLightParties P2SanctityGroups = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 성역의 서약 (돌진): 절대 방향 (서쪽/동쪽) 대신 암흑기사 기준 (건너편/후방)으로 파티 배정")]
    public bool P2SanctityRelative = false;

    [PropertyDisplay("P2 성역의 서약 (돌진): 파티 인원 배치를 맞출 역할 (지정하지 않으면 같은 역할과 교대)")]
    public Role P2SanctitySwapRole;

    [PropertyDisplay("P2 성역의 서약 (메테오): 필요하면 넉백 무효 기술 자동 사용")]
    public bool P2Sanctity2AutomaticAntiKB = true;

    [PropertyDisplay("P2 성역의 서약 (메테오): 짝 배정")]
    [GroupDetails(["북쪽", "동쪽", "남쪽", "서쪽"])]
    [GroupPreset("메인 탱커/원거리1 북쪽, 서브 탱커/원거리2 남쪽, 힐러1/근접1 동쪽, 힐러2/근접2 서쪽", [0, 2, 1, 3, 1, 3, 0, 2])]
    [GroupPreset("메인 탱커/원거리1 북쪽, 서브 탱커/원거리2 남쪽, 힐러1/근접1 서쪽, 힐러2/근접2 동쪽", [0, 2, 3, 1, 3, 1, 0, 2])]
    public GroupAssignmentDDSupportPairs P2Sanctity2Pairs = GroupAssignmentDDSupportPairs.DefaultOneMeleePerPair();

    public enum P2PreyCardinals
    {
        [PropertyDisplay("항상 북쪽/남쪽")]
        AlwaysNS,

        [PropertyDisplay("항상 동쪽/서쪽")]
        AlwaysEW,

        [PropertyDisplay("두 유도가 동쪽/서쪽에서 시작하지 않으면 북쪽/남쪽")]
        PreferNS,

        [PropertyDisplay("두 유도가 북쪽/남쪽에서 시작하지 않으면 동쪽/서쪽")]
        PreferEW,
    }

    [PropertyDisplay("P2 성역의 서약 (메테오): 유도 대상이 우선할 정방위")]
    public P2PreyCardinals P2Sanctity2PreyCardinals;

    [PropertyDisplay("P2 성역의 서약 (메테오): 120도 패턴에서도 우선 정방위를 강제 (교대는 단순해지지만 이동이 까다로움)")]
    public bool P2Sanctity2ForcePreferredPrey = true;

    public enum P2PreySwapDirection
    {
        [PropertyDisplay("모든 유도 역할이 시계 방향으로 회전")]
        RotateCW,

        [PropertyDisplay("모든 유도 역할이 반시계 방향으로 회전")]
        RotateCCW,

        [PropertyDisplay("쌍별 교대: 북쪽 <-> 동쪽, 남쪽 <-> 서쪽")]
        PairsNE,

        [PropertyDisplay("쌍별 교대: 북쪽 <-> 서쪽, 남쪽 <-> 동쪽")]
        PairsNW,
    }

    [PropertyDisplay("P2 성역의 서약 (메테오): 두 유도 대상이 모두 잘못된 정방위에 있으면 교대 방향 변경")]
    public P2PreySwapDirection P2Sanctity2SwapDirection;

    [PropertyDisplay("P2 성역의 서약 (메테오): 유도 역할이 우선할 외곽 탑")]
    [PropertyCombo("반시계 방향 (바깥을 볼 때 가장 왼쪽)", "시계 방향 (바깥을 볼 때 가장 오른쪽)")]
    public bool P2Sanctity2PreferCWTowerAsPrey = true;

    public enum P2OuterTowers
    {
        [PropertyDisplay("외곽 탑 배정 안 함")]
        None,

        [PropertyDisplay("항상 우선 방향 사용")]
        AlwaysPreferred,

        [PropertyDisplay("두 유도 대상은 더 나은 각도가 나오면 같은 반대 방향 사용; 유도 대상이 없는 사분면은 계속 우선 방향 사용")]
        SynchronizedTargets,

        [PropertyDisplay("두 유도 대상은 더 나은 각도가 나오면 같은 반대 방향 사용; 모든 사분면이 같은 방향 사용")]
        SynchronizedRole,

        [PropertyDisplay("유도 대상은 가장 좋은 각도를 만드는 방향 사용; 유도 대상이 없는 사분면은 우선 방향 사용")]
        Individual
    }

    [PropertyDisplay("P2 성역의 서약 (메테오): 외곽 탑 배정 방식")]
    public P2OuterTowers P2Sanctity2OuterTowers = P2OuterTowers.Individual;

    public enum P2InnerTowers
    {
        [PropertyDisplay("내곽 탑 배정 안 함")]
        None,

        [PropertyDisplay("겹치지 않는 가장 가까운 내곽 탑 배정")]
        Closest,

        [PropertyDisplay("더 가까운 인원에게 배정되지 않은 첫 시계 방향 탑 배정")]
        CW,
    }

    [PropertyDisplay("P2 성역의 서약 (메테오): 내곽 탑 배정 방식")]
    public P2InnerTowers P2Sanctity2InnerTowers = P2InnerTowers.CW;

    [PropertyDisplay("P2 성역의 서약 (메테오): 두 번째 탑에서 유도 역할이 아닌 인원의 대각선 방향")]
    [PropertyCombo("반시계 방향", "시계 방향")]
    public bool P2Sanctity2NonPreyTowerCW = false;

    [PropertyDisplay("P3 은총의 강림: 동쪽 대신 서쪽에서 화살을 확인 (앞 화살은 동쪽, 뒤 화살은 서쪽 위치 사용)")]
    public bool P3DiveFromGraceLookWest = false;

    [PropertyDisplay("P3 열거 탑: 배정")]
    [GroupDetails(["북서쪽 유동", "북동쪽 유동", "남동쪽 유동", "남서쪽 유동", "북서쪽 고정", "북동쪽 고정", "남동쪽 고정", "남서쪽 고정"])]
    [GroupPreset("LPDU", [1, 3, 6, 0, 2, 4, 5, 7])]
    [GroupPreset("LPDU but 반시계 방향", [0, 2, 5, 7, 1, 3, 4, 6])]
    [GroupPreset("NA", [1, 3, 4, 6, 0, 2, 5, 7])]
    public GroupAssignmentUnique P3DarkdragonDiveCounterGroups = GroupAssignmentUnique.Default();

    [PropertyDisplay("P3 enumeration towers: prefer flexing to 반시계 방향 tower (rather than to 시계 방향)")]
    public bool P3DarkdragonDiveCounterPreferCCWFlex = false;

    public enum P5HeavensflameStrategy
    {
        [PropertyDisplay("LPDU: 고정 모양 위치")]
        LPDU,

        [PropertyDisplay("NAUR / APD: 파멸 대상은 고정, 나머지는 조정")]
        NAUR,
    }

    [PropertyDisplay("P5 하늘의 죽음: 플레이스테이션 위치")]
    public P5HeavensflameStrategy P5HeavensflamePositions = P5HeavensflameStrategy.LPDU;

    public enum P6MortalVow
    {
        [PropertyDisplay("순서를 가정하지 않음")]
        None,

        [PropertyDisplay("LPDU: 메인 탱커->서브 탱커->근접1 (대체: 근접2)->원거리1")]
        TanksMeleeR1,

        [PropertyDisplay("LPDU: 메인 탱커->서브 탱커->근접1 (대체: 근접2)->원거리2")]
        TanksMeleeR2,
    }

    [PropertyDisplay("P6 필멸의 맹세 전달 순서")]
    public P6MortalVow P6MortalVowOrder = P6MortalVow.None;

    [PropertyDisplay("P6 Wroth Flames: assign a personal NAUR spread/stack position")]
    public bool P6WrothNaurAssignments = false;

    [PropertyDisplay("P6 Wroth Flames: west-to-east priority within each debuff group")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("NAUR: M1 M2 R1 R2 H1 H2 MT OT", [6, 7, 4, 5, 0, 1, 2, 3])]
    public GroupAssignmentUnique P6WrothPriority = new() { Assignments = [6, 7, 4, 5, 0, 1, 2, 3] };

    [PropertyDisplay("P6 Wroth Flames: respect overhead attack and bind/ignore markers")]
    public bool P6WrothRespectSigns = true;
}

