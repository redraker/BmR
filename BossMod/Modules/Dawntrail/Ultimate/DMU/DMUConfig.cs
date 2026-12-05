namespace BossMod.Dawntrail.Ultimate.DMU;

[ConfigDisplay(Order = 0x400, Parent = typeof(DawntrailConfig))]
public sealed class DMUConfig : ConfigNode
{
    [SectionStart("공략 설정")]
    [PropertyDisplay("P1 그레이븐 이미지 1 공략")]
    public P1GravenImage1Strategy P1GravenImage1 = P1GravenImage1Strategy.GravenImage1LPDU;

    public enum P1GravenImage1Strategy
    {
        [PropertyDisplay("사용 안 함")]
        GravenImage1None,

        [PropertyDisplay("LPDU / Kefka Bin (북미)")]
        GravenImage1LPDU,
    }

    [PropertyDisplay("P1 웨이브 캐논 일렬 배치 순서", tooltip: "일렬 배치 순서는 서쪽에서 동쪽 방향입니다.")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [3, 2, 1, 0, 4, 5, 6, 7])]
    [GroupPreset("H2 H1 MT OT M1 M2 R1 R2", [2, 3, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P1WaveCannonAssignment = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    [PropertyDisplay("P1 웨이브 캐논 안전 지점 안내", tooltip: "유도 역할의 대략적인 대기 위치를 표시합니다.")]
    public bool P1WaveCannonHints = true;

    [PropertyDisplay("P1 그레이븐 이미지 1 넉백 대기 위치 안내", tooltip: "넉백 후 도착 위치와 함께 넉백 전 대기 위치도 표시합니다.")]
    public bool P1GravenImage1KnockbackAdditionalHints = true;

    public enum P1DoubleTroubleStrategy
    {
        [PropertyDisplay("사용 안 함")]
        DoubleTroubleNone,

        [PropertyDisplay("LPDU")]
        DoubleTroubleLPDU,

        [PropertyDisplay("Kefka Bin (북미)")]
        DoubleTroubleKefkaBin
    }

    [PropertyDisplay("P1 더블 트러블 공략")]
    public P1DoubleTroubleStrategy P1DoubleTrouble = P1DoubleTroubleStrategy.DoubleTroubleLPDU;

    [PropertyDisplay("P1 더블 트러블 넉백 안전 지점 안내", tooltip: "쉐어 공격 대기 위치를 대략 표시합니다. 상황에 따라 직접 조정해야 할 수 있습니다.")]
    public bool P1DoubleTroubleKnockbackHints = true;

    public enum P1GravenImage2Strategy
    {
        [PropertyDisplay("사용 안 함")]
        GravenImage2None,

        [PropertyDisplay("LPDU - 그레이븐 이미지 2 딜 유지 공략")]
        GravenImage2LPDUUptime,

        [PropertyDisplay("Kefka Bin (북미)")]
        GravenImage2KefkaBin,
    }

    [PropertyDisplay("P1 그레이븐 이미지 2 공략")]
    public P1GravenImage2Strategy P1GravenImage2 = P1GravenImage2Strategy.GravenImage2LPDUUptime;

    public enum P1TeleTrouncingStrategy
    {
        [PropertyDisplay("사용 안 함")]
        TeleTrouncingNone,

        [PropertyDisplay("수정 Xolo 공략")]
        Modified_Xolo,

        [PropertyDisplay("프리키 애로우 시계 방향 박스 (메리고라운드)")]
        Freaky_Arrow,
    }

    [PropertyDisplay("P1 텔레트라운싱 공략")]
    public P1TeleTrouncingStrategy P1TeleTrouncing = P1TeleTrouncingStrategy.Freaky_Arrow;

    [PropertyDisplay("P1 텔레트라운싱 고정 위치")]
    public bool P1TeleTrouncingStaticSpots = true;

    [PropertyDisplay("P1 그레이븐 이미지 3 공략")]
    public P1GravenImage3Strategy P1GravenImage3 = P1GravenImage3Strategy.GravenImage3LPDU;

    public enum P1GravenImage3Strategy
    {
        [PropertyDisplay("사용 안 함")]
        GravenImage3None,

        [PropertyDisplay("LPDU")]
        GravenImage3LPDU,

        [PropertyDisplay("Kefka Bin (북미)")]
        GravenImage3KefkaBin,
    }

    public enum P2ForsakenStrategy
    {
        [PropertyDisplay("사용 안 함")]
        ForsakenNone,

        [PropertyDisplay("EU meow 간편 공략 (마커 사용 안 함)")]
        Meow_Markerless,

        [PropertyDisplay("EU meow 간편 공략 (DN ZENITH 마커 사용)")]
        Meow_DN_ZENITH_Markers,

        [PropertyDisplay("NA Kroxy-Rinon 공략 (근접 341 유동 배치)")]
        Kroxy_Rinon_Melee_Flex,
    }

    [PropertyDisplay("P2 포세이큰 공략")]
    public P2ForsakenStrategy P2Forsaken = P2ForsakenStrategy.Meow_Markerless;

    public enum P2ForsakenFinalBaitStrategy
    {
        [PropertyDisplay("8인 배치의 중앙 기준")]
        RelativeToSet8Midpoint,

        [PropertyDisplay("A 징 기준 (WTFDIG)")]
        AtWaymarkA,
    }

    [PropertyDisplay("P2 포세이큰 마지막 유도 (9인 배치)")]
    public P2ForsakenFinalBaitStrategy P2ForsakenFinalBait = P2ForsakenFinalBaitStrategy.RelativeToSet8Midpoint;

    public enum P2TrineStrategy
    {
        [PropertyDisplay("사용 안 함")]
        TrineNone,

        [PropertyDisplay("중앙 트라인 (A에서 시계 방향 첫 번째 / 1에서 반시계 방향 첫 번째)")]
        MidTrines,
    }

    [PropertyDisplay("P2 트라인 공략")]
    public P2TrineStrategy P2Trine = P2TrineStrategy.MidTrines;

    [PropertyDisplay("P3 결전에서 탱커 위치 교대", tooltip: "서브 탱커는 카오스, 메인 탱커는 엑스데스 담당으로 교대합니다.")]
    public bool P3DecisiveBattleSwapTanks = false;

    public enum P3CrystalsStrategy
    {
        [PropertyDisplay("사용 안 함")]
        CrystalsNone,

        [PropertyDisplay("Kefka Bin (북미) - 8-Stack TLB3")]
        KefkaBinLB3,

        [PropertyDisplay("LPDU (유럽)")]
        LPDU,
    }

    [PropertyDisplay("P3 크리스털 공략")]
    public P3CrystalsStrategy P3Crystals = P3CrystalsStrategy.KefkaBinLB3;

    public enum P3BlackHoleStrategy
    {
        [PropertyDisplay("사용 안 함")]
        BlackHoleNone,

        [PropertyDisplay("D>S>A (북미 Kefka Bin / 구 블랙홀 공략)")]
        DSA,

        [PropertyDisplay("S>D>A")]
        SDA,
    }

    [PropertyDisplay("P3 블랙홀 순서")]
    public P3BlackHoleStrategy P3BlackHole = P3BlackHoleStrategy.DSA;

    public enum P3BlackHoleAimStrategy
    {
        [PropertyDisplay("시계 방향")]
        Clockwise,

        [PropertyDisplay("Counter-시계 방향")]
        CounterClockwise,

        [PropertyDisplay("바깥쪽")]
        Outward,
    }

    [PropertyDisplay("P3 블랙홀 레이저 방향")]
    public P3BlackHoleAimStrategy P3BlackHoleAim = P3BlackHoleAimStrategy.Clockwise;

    public enum P3StompAMoleStrategy
    {
        [PropertyDisplay("사용 안 함")]
        StompAMoleNone,

        [PropertyDisplay("Kefka Bin (북미) - G1 Left / G2 Right")]
        KefkaBinSplit,

        [PropertyDisplay("LPDU (유럽) - Tanks+Melee Left / Healer+Ranged Right")]
        LPDURole,
    }

    [PropertyDisplay("P3 스톰프 어 몰 / 블리자드 공략")]
    public P3StompAMoleStrategy P3StompAMole = P3StompAMoleStrategy.KefkaBinSplit;

    [PropertyDisplay("P4 케프카 세이즈 안내")]
    public bool P4KefkaSaysHints = true;

    public enum P5Strategy
    {
        [PropertyDisplay("사용 안 함")]
        P5None,

        [PropertyDisplay("Kefka Bin (북미)")]
        KefkaBin,

        [PropertyDisplay("LPDU (유럽)")]
        LPDU,
    }

    [PropertyDisplay("P5 공략")]
    public P5Strategy P5Strat = P5Strategy.KefkaBin;

    [PropertyDisplay("P5 매드닝 오케스트라 2차 유도 우선순위 (왼쪽 -> 중앙 -> 오른쪽)")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("H1 H2 M1 M2 R1 R2 (Left->Right)", [6, 7, 0, 1, 2, 3, 4, 5])]
    public GroupAssignmentUnique P5MaddeningOrchestraPriority = new() { Assignments = [6, 7, 0, 1, 2, 3, 4, 5] };

    [SectionStart("AI ??")]
    [PropertyDisplay("P1 리볼팅 루인 III를 항상 정북 기준으로 처리", tooltip: "AI 및 탱크 버스터 안내에 사용합니다.")]
    public bool P1RevoltingRuinIIIAlwaysAroundTrueNorth = true;

    [PropertyDisplay("P1 리볼팅 루인 III 첫 번째 유도 담당", tooltip: "첫 리볼팅 루인 III를 유도할 탱커를 지정합니다.")]
    [PropertyCombo("MT", "OT")]
    public bool P1RevoltingRuinIIIBait1OT = false;

    [PropertyDisplay("P1 하이퍼드라이브를 항상 정북 기준으로 처리", tooltip: "AI 및 탱크 버스터 안내에 사용합니다.")]
    public bool P1HyperDriveAlwaysAroundTrueNorth = true;

    [PropertyDisplay("P1 하이퍼드라이브 첫 번째 유도 담당", tooltip: "첫 번째 하이퍼드라이브를 유도할 탱커를 지정합니다.")]
    [PropertyCombo("MT", "OT")]
    public bool P1HyperDriveBait1OT = false;

    [PropertyDisplay("P1 하이퍼드라이브 두 번째 유도 담당", tooltip: "두 번째 하이퍼드라이브를 유도할 탱커를 지정합니다.")]
    [PropertyCombo("MT", "OT")]
    public bool P1HyperDriveBait2OT = false;
}

