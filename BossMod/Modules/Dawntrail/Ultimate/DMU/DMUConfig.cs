namespace BossMod.Dawntrail.Ultimate.DMU;

[ConfigDisplay(Order = 0x400, Parent = typeof(DawntrailConfig))]
public sealed class DMUConfig : ConfigNode
{
    [SectionStart("공략 설정")]
    [PropertyDisplay("WTFDIG 공략 사용 (Kefkabin 또는 LPDU)", tooltip: "아래 공략 및 배정 설정을 재정의합니다. 파티 역할 배정이 필요합니다.")]
    public bool UseNAUR;

    public enum NAURArrows
    {
        [PropertyDisplay("Merry-Go-Round (큰 사각형, 시계 방향)")]
        MerryGoRound,

        [PropertyDisplay("Filipino (대각선의 작은 사각형 4개)")]
        Filipino,

        [PropertyDisplay("Static Freaky (큰 사각형, 화살표 고리 안에서 넉백 쉐어)")]
        StaticFreaky,
    }

    public enum NAURForsaken
    {
        [PropertyDisplay("Kroxy-Rinon (AAABBBBA, tanks/melees flex)")]
        KroxyRinon,

        [PropertyDisplay("South Adjust (AAABBBBA, rear player in the tower flexes)")]
        SouthAdjust,

        [PropertyDisplay("p3Z / Meow (AAABBBBA, set 1 stack follows buddy)")]
        P3Z,

        [PropertyDisplay("LPDU (AAABBBBA, fixed set 1, melees flex)")]
        LPDU,
    }

    public enum NAURBowels
    {
        [PropertyDisplay("3단계 리미트 브레이크 공략")]
        LB3Cheese,

        [PropertyDisplay("SG3K (리미트 브레이크 미사용)")]
        SG3K,

        [PropertyDisplay("Eq0 (Walldeath)")]
        Eq0,

        [PropertyDisplay("LPDU (Middeath)")]
        LPDU,
    }

    public enum NAURBlackHole
    {
        [PropertyDisplay("D>S>A (old)")]
        DSA,

        [PropertyDisplay("DSA Double (1·4번 세트의 이중 연결을 각각 한 명이 담당)")]
        DSADouble,

        [PropertyDisplay("S>D>A")]
        SDA,

        [PropertyDisplay("LPDU (D>S>A, role stomps)")]
        LPDU,
    }

    [PropertyDisplay("WTFDIG 1페이즈 화살표", depends: nameof(UseNAUR))]
    public NAURArrows NAURArrowsStrategy = NAURArrows.MerryGoRound;

    [PropertyDisplay("WTFDIG 2페이즈 Forsaken", depends: nameof(UseNAUR))]
    public NAURForsaken NAURForsakenStrategy = NAURForsaken.KroxyRinon;

    [PropertyDisplay("WTFDIG 3페이즈 Bowels/LC", depends: nameof(UseNAUR))]
    public NAURBowels NAURBowelsStrategy = NAURBowels.LB3Cheese;

    [PropertyDisplay("WTFDIG 3페이즈 블랙홀", depends: nameof(UseNAUR))]
    public NAURBlackHole NAURBlackHoleStrategy = NAURBlackHole.DSA;

    [PropertyDisplay("P1 그레이븐 이미지 1 공략", separator: true)]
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

        [PropertyDisplay("Static Freaky (CW box, knockback stack inside the arrow ring)")]
        Static_Freaky,

        [PropertyDisplay("Filipino (four small boxes on the intercards, fixed tether spots)")]
        Filipino_Box,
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

        [PropertyDisplay("NA South Adjust (rear player in the tower flexes)")]
        South_Adjust,

        [PropertyDisplay("LPDU (fixed set 1, melees flex)")]
        LPDU,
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

        [PropertyDisplay("LPDU (EU) - Middeath")]
        LPDU,

        [PropertyDisplay("SG3K (리미트 브레이크 미사용)")]
        SG3K,

        [PropertyDisplay("Eq0 (EU) - Walldeath")]
        Eq0,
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

        [PropertyDisplay("DSA Double (1st DPS takes both set 1 tethers, 3rd support both set 4 tethers)")]
        DSADouble,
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

    public P1GravenImage1Strategy GravenImage1 => UseNAUR ? P1GravenImage1Strategy.GravenImage1LPDU : P1GravenImage1;
    public GroupAssignmentUnique WaveCannonAssignment => UseNAUR ? DMUNaur.WaveCannon : P1WaveCannonAssignment;
    public P1DoubleTroubleStrategy DoubleTrouble => UseNAUR ? P1DoubleTroubleStrategy.DoubleTroubleKefkaBin : P1DoubleTrouble;
    public P1GravenImage2Strategy GravenImage2 => UseNAUR ? P1GravenImage2Strategy.GravenImage2KefkaBin : P1GravenImage2;
    public P1TeleTrouncingStrategy TeleTrouncing => !UseNAUR ? P1TeleTrouncing : NAURArrowsStrategy switch
    {
        NAURArrows.Filipino => P1TeleTrouncingStrategy.Filipino_Box,
        NAURArrows.StaticFreaky => P1TeleTrouncingStrategy.Static_Freaky,
        _ => P1TeleTrouncingStrategy.Freaky_Arrow
    };
    public bool TeleTrouncingStaticSpots => UseNAUR || P1TeleTrouncingStaticSpots || P1TeleTrouncing == P1TeleTrouncingStrategy.Filipino_Box;
    public P1GravenImage3Strategy GravenImage3 => UseNAUR ? P1GravenImage3Strategy.GravenImage3KefkaBin : P1GravenImage3;
    public P2ForsakenStrategy Forsaken => !UseNAUR ? P2Forsaken : NAURForsakenStrategy switch
    {
        NAURForsaken.SouthAdjust => P2ForsakenStrategy.South_Adjust,
        NAURForsaken.P3Z => P2ForsakenStrategy.Meow_Markerless,
        NAURForsaken.LPDU => P2ForsakenStrategy.LPDU,
        _ => P2ForsakenStrategy.Kroxy_Rinon_Melee_Flex
    };
    public P2ForsakenFinalBaitStrategy ForsakenFinalBait => UseNAUR ? P2ForsakenFinalBaitStrategy.AtWaymarkA : P2ForsakenFinalBait;
    public P2TrineStrategy Trine => UseNAUR ? P2TrineStrategy.MidTrines : P2Trine;
    public bool DecisiveBattleSwapTanks => !UseNAUR && P3DecisiveBattleSwapTanks;
    public P3CrystalsStrategy Crystals => !UseNAUR ? P3Crystals : NAURBowelsStrategy switch
    {
        NAURBowels.SG3K => P3CrystalsStrategy.SG3K,
        NAURBowels.Eq0 => P3CrystalsStrategy.Eq0,
        NAURBowels.LPDU => P3CrystalsStrategy.LPDU,
        _ => P3CrystalsStrategy.KefkaBinLB3
    };
    public P3BlackHoleStrategy BlackHole => !UseNAUR ? P3BlackHole : NAURBlackHoleStrategy switch
    {
        NAURBlackHole.DSADouble => P3BlackHoleStrategy.DSADouble,
        NAURBlackHole.SDA => P3BlackHoleStrategy.SDA,
        _ => P3BlackHoleStrategy.DSA
    };
    public P3BlackHoleAimStrategy BlackHoleAim => UseNAUR ? P3BlackHoleAimStrategy.Clockwise : P3BlackHoleAim;
    public P3StompAMoleStrategy StompAMole => !UseNAUR ? P3StompAMole : NAURBlackHoleStrategy == NAURBlackHole.LPDU ? P3StompAMoleStrategy.LPDURole : P3StompAMoleStrategy.KefkaBinSplit;
    public P5Strategy FinalPhaseStrat => UseNAUR ? P5Strategy.KefkaBin : P5Strat;
    public GroupAssignmentUnique MaddeningOrchestraPriority => UseNAUR ? DMUNaur.MaddeningOrchestra : P5MaddeningOrchestraPriority;

    public override bool IsFieldEnabled(string fieldName) => !UseNAUR || fieldName switch
    {
        nameof(P1GravenImage1) or nameof(P1WaveCannonAssignment) or nameof(P1DoubleTrouble) or nameof(P1GravenImage2) or nameof(P1TeleTrouncing) or nameof(P1TeleTrouncingStaticSpots)
            or nameof(P1GravenImage3) or nameof(P2Forsaken) or nameof(P2ForsakenFinalBait) or nameof(P2Trine) or nameof(P3DecisiveBattleSwapTanks) or nameof(P3Crystals)
            or nameof(P3BlackHole) or nameof(P3BlackHoleAim) or nameof(P3StompAMole) or nameof(P5Strat) or nameof(P5MaddeningOrchestraPriority) => false,
        _ => true
    };
}

