namespace BossMod.Dawntrail.Ultimate.DMU;

[ConfigDisplay(Order = 0x400, Parent = typeof(DawntrailConfig))]
public sealed class DMUConfig : ConfigNode
{
    [SectionStart("?? ??")]
    [PropertyDisplay("P1 ???? ??? 1 ??")]
    public P1GravenImage1Strategy P1GravenImage1 = P1GravenImage1Strategy.GravenImage1LPDU;

    public enum P1GravenImage1Strategy
    {
        [PropertyDisplay("?? ? ?")]
        GravenImage1None,

        [PropertyDisplay("LPDU / Kefka Bin (??)")]
        GravenImage1LPDU,
    }

    [PropertyDisplay("P1 ??? ?? ?? ?? ??", tooltip: "?? ?? ??? ???? ?? ?????.")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [3, 2, 1, 0, 4, 5, 6, 7])]
    [GroupPreset("H2 H1 MT OT M1 M2 R1 R2", [2, 3, 1, 0, 4, 5, 6, 7])]
    public GroupAssignmentUnique P1WaveCannonAssignment = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    [PropertyDisplay("P1 ??? ?? ?? ?? ??", tooltip: "?? ??? ???? ?? ??? ?????.")]
    public bool P1WaveCannonHints = true;

    [PropertyDisplay("P1 ???? ??? 1 ?? ?? ?? ??", tooltip: "?? ? ?? ??? ?? ?? ? ?? ??? ?????.")]
    public bool P1GravenImage1KnockbackAdditionalHints = true;

    public enum P1DoubleTroubleStrategy
    {
        [PropertyDisplay("?? ? ?")]
        DoubleTroubleNone,

        [PropertyDisplay("LPDU")]
        DoubleTroubleLPDU,

        [PropertyDisplay("Kefka Bin (??)")]
        DoubleTroubleKefkaBin
    }

    [PropertyDisplay("P1 ?? ??? ??")]
    public P1DoubleTroubleStrategy P1DoubleTrouble = P1DoubleTroubleStrategy.DoubleTroubleLPDU;

    [PropertyDisplay("P1 ?? ??? ?? ?? ?? ??", tooltip: "?? ?? ?? ??? ?? ?????. ??? ?? ?? ???? ? ? ????.")]
    public bool P1DoubleTroubleKnockbackHints = true;

    public enum P1GravenImage2Strategy
    {
        [PropertyDisplay("?? ? ?")]
        GravenImage2None,

        [PropertyDisplay("LPDU - ???? ??? 2 ? ?? ??")]
        GravenImage2LPDUUptime,

        [PropertyDisplay("Kefka Bin (??)")]
        GravenImage2KefkaBin,
    }

    [PropertyDisplay("P1 ???? ??? 2 ??")]
    public P1GravenImage2Strategy P1GravenImage2 = P1GravenImage2Strategy.GravenImage2LPDUUptime;

    public enum P1TeleTrouncingStrategy
    {
        [PropertyDisplay("?? ? ?")]
        TeleTrouncingNone,

        [PropertyDisplay("?? Xolo ??")]
        Modified_Xolo,

        [PropertyDisplay("??? ??? ?? ?? ?? (??????)")]
        Freaky_Arrow,
    }

    [PropertyDisplay("P1 ?????? ??")]
    public P1TeleTrouncingStrategy P1TeleTrouncing = P1TeleTrouncingStrategy.Freaky_Arrow;

    [PropertyDisplay("P1 ?????? ?? ??")]
    public bool P1TeleTrouncingStaticSpots = true;

    [PropertyDisplay("P1 ???? ??? 3 ??")]
    public P1GravenImage3Strategy P1GravenImage3 = P1GravenImage3Strategy.GravenImage3LPDU;

    public enum P1GravenImage3Strategy
    {
        [PropertyDisplay("?? ? ?")]
        GravenImage3None,

        [PropertyDisplay("LPDU")]
        GravenImage3LPDU,

        [PropertyDisplay("Kefka Bin (??)")]
        GravenImage3KefkaBin,
    }

    public enum P2ForsakenStrategy
    {
        [PropertyDisplay("?? ? ?")]
        ForsakenNone,

        [PropertyDisplay("EU meow ?? ?? (?? ?? ? ?)")]
        Meow_Markerless,

        [PropertyDisplay("EU meow ?? ?? (DN ZENITH ?? ??)")]
        Meow_DN_ZENITH_Markers,

        [PropertyDisplay("NA Kroxy-Rinon ?? (?? 341 ?? ??)")]
        Kroxy_Rinon_Melee_Flex,
    }

    [PropertyDisplay("P2 ???? ??")]
    public P2ForsakenStrategy P2Forsaken = P2ForsakenStrategy.Meow_Markerless;

    public enum P2ForsakenFinalBaitStrategy
    {
        [PropertyDisplay("8? ??? ?? ??")]
        RelativeToSet8Midpoint,

        [PropertyDisplay("A ? ?? (WTFDIG)")]
        AtWaymarkA,
    }

    [PropertyDisplay("P2 ???? ??? ?? (9? ??)")]
    public P2ForsakenFinalBaitStrategy P2ForsakenFinalBait = P2ForsakenFinalBaitStrategy.RelativeToSet8Midpoint;

    public enum P2TrineStrategy
    {
        [PropertyDisplay("?? ? ?")]
        TrineNone,

        [PropertyDisplay("?? ??? (A?? ?? ?? ? ?? / 1?? ??? ?? ? ??)")]
        MidTrines,
    }

    [PropertyDisplay("P2 ??? ??")]
    public P2TrineStrategy P2Trine = P2TrineStrategy.MidTrines;

    [PropertyDisplay("P3 ???? ?? ?? ??", tooltip: "?? ??? ???, ?? ??? ???? ???? ?????.")]
    public bool P3DecisiveBattleSwapTanks = false;

    public enum P3CrystalsStrategy
    {
        [PropertyDisplay("?? ? ?")]
        CrystalsNone,

        [PropertyDisplay("Kefka Bin (??) - 8-Stack TLB3")]
        KefkaBinLB3,

        [PropertyDisplay("LPDU (??)")]
        LPDU,
    }

    [PropertyDisplay("P3 ???? ??")]
    public P3CrystalsStrategy P3Crystals = P3CrystalsStrategy.KefkaBinLB3;

    public enum P3BlackHoleStrategy
    {
        [PropertyDisplay("?? ? ?")]
        BlackHoleNone,

        [PropertyDisplay("D>S>A (?? Kefka Bin / ? ??? ??)")]
        DSA,

        [PropertyDisplay("S>D>A")]
        SDA,
    }

    [PropertyDisplay("P3 ??? ??")]
    public P3BlackHoleStrategy P3BlackHole = P3BlackHoleStrategy.DSA;

    public enum P3BlackHoleAimStrategy
    {
        [PropertyDisplay("?? ??")]
        Clockwise,

        [PropertyDisplay("Counter-?? ??")]
        CounterClockwise,

        [PropertyDisplay("???")]
        Outward,
    }

    [PropertyDisplay("P3 ??? ??? ??")]
    public P3BlackHoleAimStrategy P3BlackHoleAim = P3BlackHoleAimStrategy.Clockwise;

    public enum P3StompAMoleStrategy
    {
        [PropertyDisplay("?? ? ?")]
        StompAMoleNone,

        [PropertyDisplay("Kefka Bin (??) - G1 Left / G2 Right")]
        KefkaBinSplit,

        [PropertyDisplay("LPDU (??) - Tanks+Melee Left / Healer+Ranged Right")]
        LPDURole,
    }

    [PropertyDisplay("P3 ??? ? ? / ???? ??")]
    public P3StompAMoleStrategy P3StompAMole = P3StompAMoleStrategy.KefkaBinSplit;

    [PropertyDisplay("P4 ??? ??? ??")]
    public bool P4KefkaSaysHints = true;

    public enum P5Strategy
    {
        [PropertyDisplay("?? ? ?")]
        P5None,

        [PropertyDisplay("Kefka Bin (??)")]
        KefkaBin,

        [PropertyDisplay("LPDU (??)")]
        LPDU,
    }

    [PropertyDisplay("P5 ??")]
    public P5Strategy P5Strat = P5Strategy.KefkaBin;

    [PropertyDisplay("P5 ??? ????? 2? ?? ???? (?? -> ?? -> ???)")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("H1 H2 M1 M2 R1 R2 (Left->Right)", [6, 7, 0, 1, 2, 3, 4, 5])]
    public GroupAssignmentUnique P5MaddeningOrchestraPriority = new() { Assignments = [6, 7, 0, 1, 2, 3, 4, 5] };

    [SectionStart("AI ??")]
    [PropertyDisplay("P1 RevoltingRuinIII always around true north?", tooltip: "AI ? ?? ??? ??? ?????.")]
    public bool P1RevoltingRuinIIIAlwaysAroundTrueNorth = true;

    [PropertyDisplay("P1 ??? ?? III ? ?? ?? ??", tooltip: "? ??? ?? III? ??? ??? ?????.")]
    [PropertyCombo("MT", "OT")]
    public bool P1RevoltingRuinIIIBait1OT = false;

    [PropertyDisplay("P1 HyperDrive always around true north?", tooltip: "AI ? ?? ??? ??? ?????.")]
    public bool P1HyperDriveAlwaysAroundTrueNorth = true;

    [PropertyDisplay("P1 ??????? ? ?? ?? ??", tooltip: "? ?? ???????? ??? ??? ?????.")]
    [PropertyCombo("MT", "OT")]
    public bool P1HyperDriveBait1OT = false;

    [PropertyDisplay("P1 ??????? ? ?? ?? ??", tooltip: "? ?? ???????? ??? ??? ?????.")]
    [PropertyCombo("MT", "OT")]
    public bool P1HyperDriveBait2OT = false;
}

