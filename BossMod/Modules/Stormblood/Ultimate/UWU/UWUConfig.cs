namespace BossMod.Stormblood.Ultimate.UWU;

[ConfigDisplay(Order = 0x210, Parent = typeof(StormbloodConfig))]
public sealed class UWUConfig() : ConfigNode()
{
    [PropertyDisplay("비욘드 리미츠 장판 담당 배정")]
    [GroupDetails(["가루다", "이프리트", "타이탄"])]
    [GroupPreset("H1 -> R2 -> M1", [-1, -1, 0, -1, 2, -1, -1, 1])]
    public GroupAssignment3 BeyondLimits = new() { Assignments = [-1, -1, 0, -1, 2, -1, -1, 1] };

    [PropertyDisplay("P1: 서멀 로우 해제 순서")]
    [GroupDetails(["1", "2", "3"])]
    [GroupPreset("M1 -> M2 -> OT", [-1, 2, -1, -1, 0, 1, -1, -1])]
    public GroupAssignment3 P1Friction = new() { Assignments = [-1, 2, -1, -1, 0, 1, -1, -1] };

    [PropertyDisplay("P1: 빠른 각성 안내 표시 (프릭션 중)")]
    public bool P1FastAwaken;

    [PropertyDisplay("미스트랄 송 2 고정 위치 표시")]
    public bool P1MistralSongFixedLocation = true;

    [PropertyDisplay("P1: 미스트랄 송 2 공략")]
    public MistralSong2Strategy P1MistralSong2 = MistralSong2Strategy.NA;

    public enum MistralSong2Strategy
    {
        [PropertyDisplay("북미 공략: 메인 탱커가 북쪽부터 시계 방향 첫 번째 자매, 서브 탱커가 다른 자매를 맡고 파티는 남동쪽에 모입니다.")]
        NA,

        [PropertyDisplay("파티가 두 자매의 사거리 밖으로 이동")]
        Outrange,
    }

    [PropertyDisplay("P1: 메조하이 동쪽 차단 담당", tooltip: "서멀 로우 중첩이 1개 있어야 합니다. 해당 인원이 없으면 중첩이 1개인 아무 딜러로 대체합니다.")]
    public PartyRolesConfig.Assignment P1MesohighEast = PartyRolesConfig.Assignment.R2;

    [PropertyDisplay("P2: 인페르널 네일 처치 순서")]
    public NailKillOrder P2NailOrder = NailKillOrder.ZNails;

    public enum NailKillOrder
    {
        [PropertyDisplay("Z 네일 (북미): 먼 쌍 먼저, 가까운 쌍 마지막, 대각선 방향을 정방위보다 먼저 처리")]
        ZNails,

        [PropertyDisplay("순서 무관")]
        Any,
    }

    [PropertyDisplay("타이탄 gaols priorities (close < far)")]
    [GroupDetails(["0", "1", "2", "3", "4", "5", "6", "7"])]
    public GroupAssignmentUnique P3GaolPriorities = GroupAssignmentUnique.Default();

    [PropertyDisplay("타이탄 gaols: use head markers 1-3 (automarker) when present", tooltip: "마커가 없으면 위 우선순위를 사용합니다.")]
    public bool P3GaolsUseSigns = true;

    [PropertyDisplay("얼티마 원시신 소환: 분화 유도 담당")]
    public EruptionBaiters P4EruptionBaiters = EruptionBaiters.R1R2;

    public enum EruptionBaiters
    {
        [PropertyDisplay("원거리 1 + 원거리 2 (북미)")]
        R1R2,

        [PropertyDisplay("힐러 2 + 원거리 1")]
        H2R1,
    }

    [PropertyDisplay("얼티밋 애니힐레이션: 구슬 처리")]
    public AnnihilationOrbs P4AnnihilationOrbs = AnnihilationOrbs.Orbs2211;

    public enum AnnihilationOrbs
    {
        [PropertyDisplay("2-2-1-1: 두 탱커가 1~2번 구슬을 받고 메인 탱커가 3~4번 처리")]
        Orbs2211,

        [PropertyDisplay("2-2-2-2: 두 탱커가 모든 구슬을 처리")]
        Orbs2222,
    }

    [PropertyDisplay("에테르 붐: 구슬 처리")]
    public AethericBoomOrbs P5AethericBoom = AethericBoomOrbs.Standard;

    public enum AethericBoomOrbs
    {
        [PropertyDisplay("기본 (북미): 파티는 남동쪽 > 북동쪽, 탱커는 남서쪽 > 북서쪽")]
        Standard,

        [PropertyDisplay("탱크 붐: 파티는 남동쪽, 메인 탱커는 남서쪽 > 북서쪽, 서브 탱커는 북동쪽 > 북서쪽")]
        TankBooms,
    }

    [PropertyDisplay("AI: 리미트 브레이크 사용", tooltip: "휴식 구간에서 비욘드 리미츠 담당자가 마법 원거리, 힐러, 근접 LB3를 사용하고 얼티마에게 탱커 LB3를 사용합니다.")]
    public bool AutoLimitBreaks = false;
}

// exactly one role assigned to each of three groups, everyone else unassigned
public sealed class GroupAssignment3 : GroupAssignment
{
    public override bool Validate()
    {
        Span<int> counts = stackalloc int[3];
        counts.Clear();
        var len = Assignments.Length;
        for (var i = 0; i < len; ++i)
        {
            var group = Assignments[i];
            if (group is < -1 or > 2)
            {
                return false;
            }
            if (group >= 0)
            {
                ++counts[group];
            }
        }
        return counts[0] == 1 && counts[1] == 1 && counts[2] == 1;
    }
}

