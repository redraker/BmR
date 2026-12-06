namespace BossMod.Endwalker.Ultimate.TOP;

[ConfigDisplay(Order = 0x210, Parent = typeof(EndwalkerConfig))]
public sealed class TOPConfig() : ConfigNode()
{
    [PropertyDisplay("P1 프로그램 루프: 위치 배정 (1파티는 북서쪽에서 시계 방향, 2파티는 기본 반시계 방향, 겹치면 숫자가 낮은 쪽이 유동 담당)")]
    [GroupDetails(["1파티 우선순위 1", "1파티 우선순위 2", "1파티 우선순위 3", "1파티 우선순위 4", "2파티 우선순위 1", "2파티 우선순위 2", "2파티 우선순위 3", "2파티 우선순위 4"])]
    [GroupPreset("LPDU (공통): 근접1>근접2>메인 탱커>서브 탱커>원거리1>원거리2>힐러1>힐러2", [5, 4, 1, 0, 7, 6, 3, 2])]
    [GroupPreset("북미 (뱀 우선순위): 탱커-근접-원거리-힐러, 2파티 북쪽", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1ProgramLoopAssignments = new() { Assignments = [5, 4, 1, 0, 7, 6, 3, 2] };

    [PropertyDisplay("P1 프로그램 루프: 파티별 우선순위 대신 공통 우선순위 사용 (1파티 번호를 2파티보다 낮게 간주해 1파티가 유동 담당을 더 자주 맡음)")]
    public bool P1ProgramLoopGlobalPriority = true;

    [PropertyDisplay("P1 판토크라토르: 위치 배정 (1파티 북쪽, 2파티 남쪽, 기본 시계 방향 조정, 겹치면 숫자가 낮은 쪽이 유동 담당)")]
    [GroupDetails(["1파티 우선순위 1", "1파티 우선순위 2", "1파티 우선순위 3", "1파티 우선순위 4", "2파티 우선순위 1", "2파티 우선순위 2", "2파티 우선순위 3", "2파티 우선순위 4"])]
    [GroupPreset("LPDU (4인 파티): 탱커>근접>원거리 순으로 유동 담당", [0, 4, 3, 7, 1, 5, 2, 6])]
    [GroupPreset("북미 (뱀 우선순위): 탱커-근접-원거리-힐러, 2파티 북쪽", [4, 0, 7, 3, 5, 1, 6, 2])]
    public GroupAssignmentUnique P1PantokratorAssignments = new() { Assignments = [0, 4, 3, 7, 1, 5, 2, 6] };

    [PropertyDisplay("P1 판토크라토르: 파티 위치")]
    [PropertyCombo("북쪽/남쪽", "NE/SW")]
    public bool P1PantokratorNESW = false;

    [PropertyDisplay("P1 판토크라토르: 파티별 우선순위 대신 공통 우선순위 사용 (1파티 번호를 2파티보다 낮게 간주해 1파티가 유동 담당을 더 자주 맡음)")]
    public bool P1PantokratorGlobalPriority = false;

    [PropertyDisplay("P2 파티 시너지: 위치 배정 (눈을 바라볼 때 1파티 왼쪽, 2파티 오른쪽, 겹치면 숫자가 낮은 쪽이 유동 담당)")]
    [GroupDetails(["1파티 우선순위 1", "1파티 우선순위 2", "1파티 우선순위 3", "1파티 우선순위 4", "2파티 우선순위 1", "2파티 우선순위 2", "2파티 우선순위 3", "2파티 우선순위 4"])]
    [GroupPreset("LPDU (4인 파티): 원거리>근접>힐러 순으로 유동 담당", [3, 7, 2, 6, 1, 5, 0, 4])]
    [GroupPreset("북미 (힐러-원거리-근접-탱커 일렬 배치)", [0, 4, 3, 7, 1, 5, 2, 6])]
    public GroupAssignmentUnique P2PartySynergyAssignments = new() { Assignments = [3, 7, 2, 6, 1, 5, 0, 4] };

    [PropertyDisplay("P2 파티 시너지: 파티별 우선순위 대신 공통 우선순위 사용 (1파티 번호를 2파티보다 낮게 간주해 1파티가 유동 담당을 더 자주 맡음)")]
    public bool P2PartySynergyGlobalPriority = false;

    [PropertyDisplay("P2 파티 시너지: 원격 글리치 (먼 연결선)에서 2파티 순서")]
    [PropertyCombo("GPOB (B와 G만 교대, 북미)", "GOPB (순서 반전, LPDU)")]
    public bool P2PartySynergyG2ReverseAll = true;

    [PropertyDisplay("P2 파티 시너지: 쉐어 두 개가 같은 파티에 있으면 우선순위 교대")]
    [PropertyCombo("가장 북쪽 쌍 (북미)", "가장 남쪽 쌍 (LPDU)")]
    public bool P2PartySynergyStackSwapSouth = true;

    [PropertyDisplay("P3 휴식 구간: 산개/쉐어 위치 배정 (서쪽에서 동쪽 순서)")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (원거리-근접-탱커-힐러 / 힐러-탱커-근접-원거리)", [2, 5, 3, 4, 1, 6, 0, 7])]
    [GroupPreset("북미 (힐러-원거리-근접-탱커 일렬 배치)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3IntermissionAssignments = new() { Assignments = [2, 5, 3, 4, 1, 6, 0, 7] };

    [PropertyDisplay("P3 휴식 구간: 산개/쉐어 위치")]
    [PropertyCombo("쉐어 남쪽, 산개 북쪽", "쉐어 북쪽, 산개 남쪽")]
    public bool P3IntermissionStacksNorth = true;

    [PropertyDisplay("P3 모니터: 우선순위 (북쪽에서 남쪽 순서)")]
    [GroupDetails(["1", "2", "3", "4", "5", "6", "7", "8"])]
    [GroupPreset("LPDU (힐러-탱커-근접-원거리)", [2, 3, 0, 1, 4, 5, 6, 7])]
    [GroupPreset("북미 (힐러-원거리-근접-탱커 일렬 배치)", [3, 4, 0, 7, 2, 5, 1, 6])]
    public GroupAssignmentUnique P3MonitorsAssignments = new() { Assignments = [2, 3, 0, 1, 4, 5, 6, 7] };

    [PropertyDisplay("P3 모니터: 안전한 쪽 모니터 위치")]
    [PropertyCombo("북쪽 (LPDU)", "남쪽 (Aether)")]
    public bool P3LastMonitorSouth = false;

    [PropertyDisplay("P3 모니터: 기믹 처리 전에 올바른 방향을 자동으로 바라봄", tooltip: "이 기능을 사용하려면 설정 -> 기술 조정 -> 캐릭터 방향 자동 조정을 켜야 합니다.")]
    public bool P3MonitorForbiddenDirections = true;

    [PropertyDisplay("P4 파동포: 우선순위 (남쪽 유동 담당 기준, 북쪽에서 남쪽 순서)")]
    [GroupDetails(["서1", "동1", "서2", "동2", "서3", "동3", "서4", "동4"])]
    [GroupPreset("LPDU (TRHM)", [0, 1, 4, 5, 6, 7, 2, 3])]
    public GroupAssignmentUnique P4WaveCannonAssignments = new() { Assignments = [0, 1, 4, 5, 6, 7, 2, 3] };
}

