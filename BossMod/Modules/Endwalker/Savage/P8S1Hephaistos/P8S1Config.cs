namespace BossMod.Endwalker.Savage.P8S1Hephaistos;

[ConfigDisplay(Order = 0x181, Parent = typeof(EndwalkerConfig))]
public sealed class P8S1Config() : ConfigNode()
{
    [PropertyDisplay("뱀 1: 위치 배정")]
    [GroupDetails(["우선순위 1 (항상 북쪽부터 시계 방향)", "우선순위 2 (북쪽부터 시계 방향으로 유동)", "우선순위 3 (북서쪽부터 반시계 방향으로 유동)", "우선순위 4 (항상 북서쪽부터 반시계 방향)"])]
    [GroupPreset("PF", [0, 1, 2, 3, 0, 1, 2, 3])]
    [GroupPreset("Hector", [2, 1, 3, 0, 2, 1, 3, 0])]
    public GroupAssignmentDDSupportPairs Snake1Assignments = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("뱀 2: 위치 배정")]
    [GroupDetails(["1파티 (북서쪽/반시계) 유동", "2파티 (남동쪽/시계) 유동", "1파티 (북서쪽/반시계) 고정", "2파티 (남동쪽/시계) 고정"])]
    [GroupPreset("PF/Hector", [0, 1, 2, 3, 0, 1, 2, 3])]
    public GroupAssignmentDDSupportPairs Snake2Assignments = GroupAssignmentDDSupportPairs.DefaultMeleeTogether();

    [PropertyDisplay("뱀 2: 순서 배정 대신 정방위 우선순위 사용 (1파티 북쪽/서쪽, PF 공략; 1파티는 북서쪽에서 반시계 방향 첫 안전 위치, Hector 공략)")]
    public bool Snake2CardinalPriorities = true;
}

