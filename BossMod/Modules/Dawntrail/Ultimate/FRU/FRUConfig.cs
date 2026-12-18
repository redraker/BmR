namespace BossMod.Dawntrail.Ultimate.FRU;

[ConfigDisplay(Order = 0x200, Parent = typeof(DawntrailConfig))]
public sealed class FRUConfig() : ConfigNode()
{
    public enum NAURUtopianSkyTethers
    {
        [PropertyDisplay("Role + fixed tethers (short tether S, long tether N, T1/M1 flex)")]
        RoleFixedTethers,

        [PropertyDisplay("Role only (T1/M1 swap with the highest priority tethered player)")]
        RoleOnly
    }

    public enum NAURFallOfFaithConga
    {
        [PropertyDisplay("Light party conga R1-H1-M1-T1-T2-M2-H2-R2 (G1 W, G2 E)")]
        LightParty,

        [PropertyDisplay("Role conga H1-H2-T1-T2-M1-M2-R1-R2 (supports W, DPS E)")]
        Role
    }

    public enum NAURAkhMorn
    {
        [PropertyDisplay("7-1 (party center, tank out)")]
        TankOut,

        [PropertyDisplay("6-2 (both tanks stack, rest of party stack)")]
        TanksTogether,

        [PropertyDisplay("4-4 light party stacks (G1 N, G2 S)")]
        LightParties,

        [PropertyDisplay("1-1-6 (each tank takes their own alone, party stacks center)")]
        TanksSolo
    }

    public enum NAURDarkestDance
    {
        [PropertyDisplay("OT baits")]
        OffTank,

        [PropertyDisplay("MT baits")]
        MainTank
    }

    public enum NAURSomberDance
    {
        [PropertyDisplay("Split (MT baits the far hit, OT takes the close hit)")]
        Split,

        [PropertyDisplay("MT invulns and takes both hits")]
        MainTankInvuln,

        [PropertyDisplay("OT invulns and takes both hits")]
        OffTankInvuln
    }

    [PropertyDisplay("Use NAUR strats (North American PF, naurffxiv.com/ultimate/fru)", tooltip: "Overrides the assignment settings below with NAUR role positions and draws NAUR position indicators and hint text for your role. Needs party roles to be assigned.")]
    public bool UseNAUR;

    [PropertyDisplay("NAUR P1 Utopian Sky tethers", depends: nameof(UseNAUR))]
    public NAURUtopianSkyTethers NAURUtopianSkyTetherStrategy = NAURUtopianSkyTethers.RoleFixedTethers;

    [PropertyDisplay("NAUR P1 Fall of Faith conga", depends: nameof(UseNAUR))]
    public NAURFallOfFaithConga NAURFallOfFaithCongaStrategy = NAURFallOfFaithConga.LightParty;

    [PropertyDisplay("NAUR P3 Darkest Dance baiter", depends: nameof(UseNAUR))]
    public NAURDarkestDance NAURDarkestDanceBaiter = NAURDarkestDance.OffTank;

    [PropertyDisplay("NAUR P4 Somber Dance", depends: nameof(UseNAUR))]
    public NAURSomberDance NAURSomberDanceStrategy = NAURSomberDance.Split;

    [PropertyDisplay("NAUR P4 Akh Morn", depends: nameof(UseNAUR))]
    public NAURAkhMorn NAURAkhMornStrategy = NAURAkhMorn.TankOut;

    // TODO: fixed tethers option
    [PropertyDisplay("P1 신앙의 속박 (4인 파티 연결선): 파티 배정 및 유동 우선순위 (숫자가 낮을수록 유동 담당)", separator: true)]
    [GroupDetails(["북쪽 우선순위 1", "북쪽 우선순위 2", "북쪽 우선순위 3", "북쪽 우선순위 4", "남쪽 우선순위 1", "남쪽 우선순위 2", "남쪽 우선순위 3", "남쪽 우선순위 4"])]
    [GroupPreset("서포터 북쪽, 딜러 남쪽", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("1파티 북쪽, 2파티 남쪽, 탱커-근접-힐러-원거리", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P1BoundOfFaithAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P1 신앙의 종말 (부채꼴 연결선): 일렬 배치 우선순위 (연결선이 없는 두 명 중 우선순위가 낮은 인원이 홀수 파티에 합류)")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("HHTTMMRR", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("HRMTTMRH", [3, 4, 0, 7, 2, 5, 1, 6])]
    [GroupPreset("NAUR light party R1H1M1T1T2M2H2R2", [3, 4, 1, 6, 2, 5, 0, 7])]
    public GroupAssignmentUnique P1FallOfFaithAssignment = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P1 신앙의 종말 (부채꼴 연결선): 홀수 파티는 북쪽 대신 서쪽으로 이동")]
    public bool P1FallOfFaithEW = false;

    [PropertyDisplay("P1 폭발: 탑 처리 우선순위 (숫자가 낮을수록 북쪽)")]
    [GroupDetails(["탱커 북쪽", "탱커 남쪽", "고정 북쪽", "고정 중앙", "고정 남쪽", "유동 1", "유동 2", "유동 3"])]
    [GroupPreset("힐러1-원거리2-힐러2 고정, 근접1-근접2-원거리1 유동", [0, 1, 2, 4, 5, 6, 7, 3])]
    public GroupAssignmentUnique P1ExplosionsAssignment = new() { Assignments = [0, 1, 2, 4, 5, 6, 7, 3] };

    [PropertyDisplay("P1 폭발: 유동 역할은 본래 담당 탑이 1번일 때만 3/4번 탑을 채움 (일렬 배치 대신)")]
    public bool P1ExplosionsPriorityFill;

    [PropertyDisplay("P1 폭발: 탱크 버스터를 탱커끼리 함께 맞음 (생존기 사용 시 생존 가능, 딜 유지가 쉬워짐)")]
    public bool P1ExplosionsTankbusterCheese;

    [PropertyDisplay("P2 다이아몬드 더스트: 정방위 배정")]
    [GroupDetails(["서포터 북쪽", "서포터 동쪽", "서포터 남쪽", "서포터 서쪽", "딜러 북쪽", "딜러 동쪽", "딜러 남쪽", "딜러 서쪽"])]
    [GroupPreset("기본값", [0, 2, 3, 1, 7, 6, 4, 5])]
    [GroupPreset("NAUR color buddies", [0, 1, 3, 2, 7, 6, 4, 5])]
    public GroupAssignmentUnique P2DiamondDustCardinals = new() { Assignments = [0, 2, 3, 1, 7, 6, 4, 5] };

    [PropertyDisplay("P2 다이아몬드 더스트: 서포터가 반시계 방향 대각선으로 이동")]
    public bool P2DiamondDustSupportsCCW;

    [PropertyDisplay("P2 다이아몬드 더스트: 딜러가 반시계 방향 대각선으로 이동")]
    public bool P2DiamondDustDDCCW;

    [PropertyDisplay("P2 다이아몬드 더스트: 넉백 조")]
    [GroupDetails(["1파티 (북쪽에서 반시계 방향)", "2파티 (북동쪽에서 시계 방향)"])]
    public GroupAssignmentLightParties P2DiamondDustKnockbacks = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P2 빛의 폭주: 일렬 배치 위치 (숫자가 낮을수록 서쪽, 시계 방향 회전 기준)")]
    [GroupDetails(["N1", "N2", "N3", "N4", "S1", "S2", "S3", "S4"])]
    [GroupPreset("HHTT/RRMM", [2, 3, 0, 1, 6, 7, 4, 5])]
    public GroupAssignmentUnique P2LightRampantAssignment = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 궁극의 상대성: 위치 배정 (숫자가 낮을수록 북서쪽/남서쪽)")]
    [GroupDetails(["1", "2", "3", "4"])]
    [GroupPreset("HTTH/RMMR", [1, 2, 0, 3, 1, 2, 0, 3])]
    [GroupPreset("NAUR (G1 adjusts)", [2, 3, 1, 0, 2, 3, 1, 0])]
    public GroupAssignmentDDSupportPairs P3UltimateRelativityAssignment = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("P3 아포칼립스: 위치 배정 (1파티는 북쪽에서 반시계, 2파티는 북동쪽에서 시계 방향; 겹치면 숫자가 낮은 쪽이 유동 담당)")]
    [GroupDetails(["1파티 우선순위 1", "1파티 우선순위 2", "1파티 우선순위 3", "1파티 우선순위 4", "2파티 우선순위 1", "2파티 우선순위 2", "2파티 우선순위 3", "2파티 우선순위 4"])]
    [GroupPreset("TTHH/MMRR", [0, 1, 2, 3, 4, 5, 6, 7])]
    [GroupPreset("TMRH/TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P3ApocalypseAssignments = GroupAssignmentUnique.DefaultRoles();

    [PropertyDisplay("P3 아포칼립스: 딜 유지 목적 교대 (1/2번 및 3/4번 우선순위끼리만 교대하며 각각 근접/원거리라고 가정)")]
    public bool P3ApocalypseUptime;

    [PropertyDisplay("P3 아포칼립스: 교대를 무시하고 산개 시 처음 정한 위치 사용")]
    public bool P3ApocalypseStaticSpreads;

    [PropertyDisplay("P4 어둠에 물든 용시: 위치 배정 (우선순위가 낮을수록 시계 방향, 가장 낮은 서포터가 북쪽 탑 담당)")]
    [GroupDetails(["서포터 우선순위 1", "서포터 우선순위 2", "서포터 우선순위 3", "서포터 우선순위 4", "딜러 우선순위 1", "딜러 우선순위 2", "딜러 우선순위 3", "딜러 우선순위 4"])]
    [GroupPreset("기본값 (힐러 북쪽)", [2, 3, 0, 1, 4, 5, 6, 7])]
    public GroupAssignmentUnique P4DarklitDragonsongAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P4 결정화 시간: 발톱 위치 배정 (우선순위가 낮을수록 서쪽)")]
    [GroupDetails(["우선순위 1", "우선순위 2", "우선순위 3", "우선순위 4", "우선순위 5", "우선순위 6", "우선순위 7", "우선순위 8"])]
    [GroupPreset("기본값 탱커-힐러-근접-원거리", [3, 2, 1, 0, 4, 5, 6, 7])]
    [GroupPreset("NAUR supports W, G1 adjusts", [2, 0, 3, 1, 4, 6, 5, 7])]
    public GroupAssignmentUnique P4CrystallizeTimeAssignments = new() { Assignments = [3, 2, 1, 0, 4, 5, 6, 7] };

    // ai-only settings
    [SectionStart("AI 전용 설정")]
    [PropertyDisplay("P1 사이클론 브레이크 (산개 공격): 시계 방향 유도 위치 (짝 처리 시 서포터는 딜러 근처에 위치)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("기본값", [0, 4, 6, 2, 5, 3, 7, 1])]
    [GroupPreset("NAUR (H2 S, T2 E)", [0, 2, 6, 4, 5, 3, 7, 1])]
    public GroupAssignmentUnique P1CyclonicBreakSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P1 사이클론 브레이크 (산개 공격): 짝 회피 방향", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("서포터 시계 방향, 딜러 반시계 방향", "서포터 반시계 방향, 딜러 시계 방향")]
    public bool P1CyclonicBreakStackSupportsCCW = true;

    [PropertyDisplay("P1 사이클론 브레이크 (산개 공격): 서포터 산개 회피 방향", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("시계 방향", "C시계 방향")]
    public bool P1CyclonicBreakSpreadSupportsCCW;

    [PropertyDisplay("P1 사이클론 브레이크 (산개 공격): 딜러 산개 회피 방향", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("시계 방향", "C시계 방향")]
    public bool P1CyclonicBreakSpreadDDCCW;

    [PropertyDisplay("P1 유토피아의 하늘: 첫 시계 방향 위치 (탱크 버스터 처리를 위해 메인 탱커는 서브 탱커 근처에 위치)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("기본값", [0, 1, 6, 2, 5, 3, 7, 4])]
    [GroupPreset("NAUR (T2/R2 swap)", [0, 1, 6, 4, 5, 3, 7, 2])]
    public GroupAssignmentUnique P1UtopianSkyInitialSpots = new() { Assignments = [0, 1, 6, 2, 5, 3, 7, 4] };

    [PropertyDisplay("P1 Utopian Sky: spread spots (G1 C시계 방향 from N, G2 시계 방향 from NE)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["1파티 가까이", "1파티 멀리 중앙", "1파티 멀리 왼쪽", "1파티 멀리 오른쪽", "2파티 가까이", "2파티 멀리 중앙", "2파티 멀리 왼쪽", "2파티 멀리 오른쪽"])]
    [GroupPreset("기본값", [1, 5, 0, 4, 2, 6, 3, 7])]
    public GroupAssignmentUnique P1UtopianSkySpreadSpots = new() { Assignments = [1, 5, 0, 4, 2, 6, 3, 7] };

    [PropertyDisplay("P2 미러 미러: 첫 산개 공격 위치 (보스에서 파란 거울을 바라보는 기준)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["보스 반대편 오른쪽", "보스 반대편 왼쪽", "보스 쪽 오른쪽", "보스 쪽 왼쪽", "거울 대각선 오른쪽", "거울 대각선 왼쪽", "거울 벽 오른쪽", "거울 벽 왼쪽"])]
    [GroupPreset("기본값", [0, 1, 4, 5, 2, 3, 6, 7])]
    public GroupAssignmentUnique P2MirrorMirror1SpreadSpots = new() { Assignments = [0, 1, 4, 5, 2, 3, 6, 7] };

    [PropertyDisplay("P2 Mirror Mirror: spread spots for second proteans (looking toward red mirror, if both red mirrors are symmetrical assume 시계 방향 rotation)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["보스 벽 반대편", "보스 벽에서 서로 마주 보는 쪽", "보스 중앙", "보스 대각선", "거울 벽 오른쪽", "거울 벽 왼쪽", "거울 중앙 오른쪽", "거울 중앙 왼쪽"])]
    [GroupPreset("기본값", [1, 0, 6, 7, 2, 3, 4, 5])]
    public GroupAssignmentUnique P2MirrorMirror2SpreadSpots = new() { Assignments = [1, 0, 6, 7, 2, 3, 4, 5] };

    [PropertyDisplay("P2 빛의 폭주 후 배니시: 산개 시계 방향 위치 (짝 처리 시 서포터는 딜러 근처에 위치)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("기본값", [0, 4, 6, 2, 5, 3, 7, 1])]
    [GroupPreset("NAUR (H2 S, T2 E)", [0, 2, 6, 4, 5, 3, 7, 1])]
    public GroupAssignmentUnique P2Banish2SpreadSpots = new() { Assignments = [0, 4, 6, 2, 5, 3, 7, 1] };

    [PropertyDisplay("P2 빛의 폭주 후 배니시: 짝 처리를 위해 기본 산개 위치에서 이동할 역할", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("딜러", "서포터")]
    public bool P2Banish2SupportsMoveToStack = true;

    [PropertyDisplay("P2 빛의 폭주 후 배니시: 짝 처리를 위해 이동할 방향", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("시계 방향", "C시계 방향")]
    public bool P2Banish2MoveCCWToStack = true;

    [PropertyDisplay("P2 휴식 구간: 시계 방향 위치 (정방위는 각자 수정을 우선하고 대각선은 유도 담당)", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["N", "NE", "E", "SE", "S", "SW", "W", "NW"])]
    [GroupPreset("기본값", [0, 2, 5, 3, 4, 6, 7, 1])]
    [GroupPreset("NAUR (T/M cardinals, H/R intercardinals)", [0, 2, 5, 3, 6, 4, 7, 1])]
    public GroupAssignmentUnique P2IntermissionClockSpots = new() { Assignments = [0, 2, 5, 3, 4, 6, 7, 1] };

    [PropertyDisplay("P3 아포칼립스: 1파티 어둠의 물 1 방향 (2파티는 반대 방향)", tooltip: "AI에서만 사용합니다.")]
    [PropertySlider(-180, 180)]
    public float P3ApocalypseDarkWater1ReferenceDirection = -90;

    [PropertyDisplay("P3 가장 어두운 춤: 유도 담당", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("MT", "OT")]
    public bool P3DarkestDanceOTBait;

    [PropertyDisplay("P4 침울한 춤: 유도 담당", tooltip: "AI에서만 사용합니다.")]
    [PropertyCombo("MT", "OT")]
    public bool P4SomberDanceOTBait = true;

    [PropertyDisplay("P5 아크 몬: 좌우 배정", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["왼쪽 (보스를 바라본 기준)", "오른쪽 (보스를 바라본 기준)"])]
    public GroupAssignmentLightParties P5AkhMornAssignments = GroupAssignmentLightParties.DefaultLightParties();

    [PropertyDisplay("P5 극성 타격: 유도 순서", tooltip: "AI에서만 사용합니다.")]
    [GroupDetails(["왼쪽 1", "왼쪽 2", "왼쪽 3", "왼쪽 4", "오른쪽 1", "오른쪽 2", "오른쪽 3", "오른쪽 4"])]
    [GroupPreset("TMRH", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P5PolarizingStrikesAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };

    public GroupAssignmentUnique FallOfFaithAssignment => UseNAUR ? NAURFallOfFaithCongaStrategy == NAURFallOfFaithConga.Role ? FRUNaur.FallOfFaithRole : FRUNaur.FallOfFaithLightParty : P1FallOfFaithAssignment;
    public bool FallOfFaithEW => UseNAUR || P1FallOfFaithEW;
    public GroupAssignmentUnique ExplosionsAssignment => UseNAUR ? FRUNaur.Explosions : P1ExplosionsAssignment;
    public bool ExplosionsPriorityFill => !UseNAUR && P1ExplosionsPriorityFill;
    public GroupAssignmentUnique DiamondDustCardinals => UseNAUR ? FRUNaur.DiamondDustCardinals : P2DiamondDustCardinals;
    public bool DiamondDustSupportsCCW => UseNAUR || P2DiamondDustSupportsCCW;
    public bool DiamondDustDDCCW => UseNAUR || P2DiamondDustDDCCW;
    public GroupAssignmentLightParties DiamondDustKnockbacks => UseNAUR ? FRUNaur.LightParties : P2DiamondDustKnockbacks;
    public GroupAssignmentUnique LightRampantAssignment => UseNAUR ? FRUNaur.LightRampant : P2LightRampantAssignment;
    public GroupAssignmentDDSupportPairs UltimateRelativityAssignment => UseNAUR ? FRUNaur.UltimateRelativity : P3UltimateRelativityAssignment;
    public GroupAssignmentUnique ApocalypseAssignments => UseNAUR ? FRUNaur.Apocalypse : P3ApocalypseAssignments;
    public bool ApocalypseUptime => !UseNAUR && P3ApocalypseUptime;
    public bool ApocalypseStaticSpreads => UseNAUR || P3ApocalypseStaticSpreads;
    public float ApocalypseDarkWater1ReferenceDirection => UseNAUR ? -90f : P3ApocalypseDarkWater1ReferenceDirection;
    public GroupAssignmentUnique CrystallizeTimeAssignments => UseNAUR ? FRUNaur.CrystallizeTimeClaws : P4CrystallizeTimeAssignments;
    public GroupAssignmentUnique CyclonicBreakSpots => UseNAUR ? FRUNaur.Clocks : P1CyclonicBreakSpots;
    public bool CyclonicBreakStackSupportsCCW => UseNAUR || P1CyclonicBreakStackSupportsCCW;
    public bool CyclonicBreakSpreadSupportsCCW => UseNAUR || P1CyclonicBreakSpreadSupportsCCW;
    public bool CyclonicBreakSpreadDDCCW => !UseNAUR && P1CyclonicBreakSpreadDDCCW;
    public GroupAssignmentUnique UtopianSkyInitialSpots => UseNAUR ? FRUNaur.UtopianSkyInitialSpots : P1UtopianSkyInitialSpots;
    public GroupAssignmentUnique Banish2SpreadSpots => UseNAUR ? FRUNaur.Clocks : P2Banish2SpreadSpots;
    public bool Banish2SupportsMoveToStack => UseNAUR || P2Banish2SupportsMoveToStack;
    public bool Banish2MoveCCWToStack => UseNAUR || P2Banish2MoveCCWToStack;
    public GroupAssignmentUnique IntermissionClockSpots => UseNAUR ? FRUNaur.IntermissionClocks : P2IntermissionClockSpots;
    public bool SomberDanceOTBait => UseNAUR ? NAURSomberDanceStrategy == NAURSomberDance.OffTankInvuln : P4SomberDanceOTBait;
    public bool SomberDanceInvuln => UseNAUR && NAURSomberDanceStrategy != NAURSomberDance.Split;
    public bool DarkestDanceOTBait => UseNAUR ? NAURDarkestDanceBaiter == NAURDarkestDance.OffTank : P3DarkestDanceOTBait;
    public GroupAssignmentLightParties AkhMornAssignments => UseNAUR ? FRUNaur.LightParties : P5AkhMornAssignments;
    public GroupAssignmentUnique PolarizingStrikesAssignments => UseNAUR ? FRUNaur.PolarizingStrikes : P5PolarizingStrikesAssignments;

    public override bool IsFieldEnabled(string fieldName) => !UseNAUR || fieldName switch
    {
        nameof(P1BoundOfFaithAssignment) or nameof(P1FallOfFaithAssignment) or nameof(P1FallOfFaithEW) or nameof(P1ExplosionsAssignment) or nameof(P1ExplosionsPriorityFill)
            or nameof(P2DiamondDustCardinals) or nameof(P2DiamondDustSupportsCCW) or nameof(P2DiamondDustDDCCW) or nameof(P2DiamondDustKnockbacks) or nameof(P2LightRampantAssignment)
            or nameof(P3UltimateRelativityAssignment) or nameof(P3ApocalypseAssignments) or nameof(P3ApocalypseUptime) or nameof(P3ApocalypseStaticSpreads)
            or nameof(P4DarklitDragonsongAssignments) or nameof(P4CrystallizeTimeAssignments) or nameof(P1CyclonicBreakSpots) or nameof(P1CyclonicBreakStackSupportsCCW)
            or nameof(P1CyclonicBreakSpreadSupportsCCW) or nameof(P1CyclonicBreakSpreadDDCCW) or nameof(P1UtopianSkyInitialSpots) or nameof(P2MirrorMirror1SpreadSpots)
            or nameof(P2MirrorMirror2SpreadSpots) or nameof(P2Banish2SpreadSpots) or nameof(P2Banish2SupportsMoveToStack) or nameof(P2Banish2MoveCCWToStack)
            or nameof(P2IntermissionClockSpots) or nameof(P3ApocalypseDarkWater1ReferenceDirection) or nameof(P4SomberDanceOTBait) or nameof(P3DarkestDanceOTBait) or nameof(P5AkhMornAssignments)
            or nameof(P5PolarizingStrikesAssignments) => false,
        _ => true
    };
}

