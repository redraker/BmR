namespace BossMod;

[ConfigDisplay(Name = "Color scheme", Order = -1)]
public sealed class ColorConfig : ConfigNode
{
    [PropertyDisplay("투기장: 배경")]
    public Color ArenaBackground = new(0xc00f0f0f);

    [PropertyDisplay("투기장: 테두리")]
    public Color ArenaBorder = new(0xffffffff);

    [PropertyDisplay("투기장: 일반 위험 구역 (장판)")]
    public Color ArenaAOE = new(0x80008080);

    [PropertyDisplay("투기장: 일반 안전 구역")]
    public Color ArenaSafeFromAOE = new(0x80008000);

    // TODO: imminent aoes and dangerous players should use separate color
    [PropertyDisplay("투기장: 일반 위험 전경 요소 (선 연결 등)")]
    public Color ArenaDanger = new(0xff00ffff);

    [PropertyDisplay("투기장: 일반 안전 전경 요소 (선 연결 등)")]
    public Color ArenaSafe = new(0xff00ff00);

    [PropertyDisplay("투기장: 적")]
    public Color ArenaEnemy = new(0xff0000ff);

    [PropertyDisplay("투기장: 적이 아닌 주요 오브젝트 (선 연결의 대상 불가 시작점, 상호작용 오브젝트 등)")]
    public Color ArenaObject = new(0xff0080ff);

    [PropertyDisplay("투기장: 플레이어 캐릭터")]
    public Color ArenaPC = new(0xff00ff00);

    [PropertyDisplay("투기장: 함정")]
    public Color ArenaTrap = new(0x80000080);

    [PropertyDisplay("투기장: 빛")]
    public Color ArenaLight = new(0xffffffff);

    [PropertyDisplay("투기장: 취약 상태, 주의 필요")]
    public Color ArenaVulnerable = new(0xffff00ff);

    [PropertyDisplay("투기장: 취약 예정")]
    public Color ArenaFutureVulnerable = new(0x80ff00ff);

    [PropertyDisplay("투기장: 근접 공격 거리 표시")]
    public Color ArenaMeleeRangeIndicator = new(0xffff0000);

    [PropertyDisplay("투기장: 기타")]
    public Color[] ArenaOther = [new(0xffff0080), new(0xff8080ff), new(0xff80ff80), new(0xffff8040), new(0xff40c0c0), new(0x40008080), new(0xffffff00), new(0xffff8000), new(0xffffa080)];

    [PropertyDisplay("투기장: 주요 기믹 대상 플레이어")]
    public Color ArenaPlayerInteresting = new(0xffc0c0c0);

    [PropertyDisplay("투기장: 일반/무관한 플레이어 (설정에 따라 역할별 색상으로 대체될 수 있음)")]
    public Color ArenaPlayerGeneric = new(0xff808080);

    [PropertyDisplay("투기장: 현재 파티/연합에 속하지 않은 플레이어 (보통 지도에 표시하지 않음)")]
    public Color ArenaPlayerReallyGeneric = new(0x80808080);

    [PropertyDisplay("투기장: 일반/무관한 탱커")]
    public Color ArenaPlayerGenericTank = Color.FromComponents(30, 50, 110);

    [PropertyDisplay("투기장: 일반/무관한 힐러")]
    public Color ArenaPlayerGenericHealer = Color.FromComponents(30, 110, 50);

    [PropertyDisplay("투기장: 일반/무관한 근거리 딜러")]
    public Color ArenaPlayerGenericMelee = Color.FromComponents(110, 30, 30);

    [PropertyDisplay("투기장: 일반/무관한 캐스터")]
    public Color ArenaPlayerGenericCaster = Color.FromComponents(70, 30, 110);

    [PropertyDisplay("투기장: 일반/무관한 원거리 물리 딜러")]
    public Color ArenaPlayerGenericPhysRanged = Color.FromComponents(110, 90, 30);

    [PropertyDisplay("투기장: 일반/무관한 주시 대상")]
    public Color ArenaPlayerGenericFocus = Color.FromComponents(0, 255, 255);

    [PropertyDisplay("테두리와 그림자")]
    public Color Shadows = new(0xFF000000);

    [PropertyDisplay("징표: A")]
    public Color WaymarkA = new(0xff964ee5);

    [PropertyDisplay("징표: B")]
    public Color WaymarkB = new(0xff11a2c6);

    [PropertyDisplay("징표: C")]
    public Color WaymarkC = new(0xffe29f30);

    [PropertyDisplay("징표: D")]
    public Color WaymarkD = new(0xffbc567a);

    [PropertyDisplay("징표: 1")]
    public Color Waymark1 = new(0xff964ee5);

    [PropertyDisplay("징표: 2")]
    public Color Waymark2 = new(0xff11a2c6);

    [PropertyDisplay("징표: 3")]
    public Color Waymark3 = new(0xffe29f30);

    [PropertyDisplay("징표: 4")]
    public Color Waymark4 = new(0xffbc567a);

    [PropertyDisplay("방향: 북")]
    public Color CardinalN = new(0xff0000ff);

    [PropertyDisplay("방향: 동")]
    public Color CardinalE = new(0xffffffff);

    [PropertyDisplay("방향: 남")]
    public Color CardinalS = new(0xffffffff);

    [PropertyDisplay("방향: 서")]
    public Color CardinalW = new(0xffffffff);

    [PropertyDisplay("방향 위치 색상")]
    public Color[] PositionalColors = [new(0xff00ff00), new(0xff0000ff), new(0xffffffff), new(0xff00ffff)];

    [PropertyDisplay("계획기: 배경")]
    public Color PlannerBackground = new(0x80362b00);

    [PropertyDisplay("계획기: 배경 강조")]
    public Color PlannerBackgroundHighlight = new(0x80423607);

    [PropertyDisplay("계획기: 재사용 대기시간")]
    public Color PlannerCooldown = new(0x80756e58);

    [PropertyDisplay("계획기: 선택 항목 기본 색상")]
    public Color PlannerFallback = new(0x80969483);

    [PropertyDisplay("계획기: 효과")]
    public Color PlannerEffect = new(0x8000ff00);

    [PropertyDisplay("계획기: 창")]
    public Color[] PlannerWindow = [new(0x800089b5), new(0x80164bcb), new(0x802f32dc), new(0x808236d3), new(0x80c4716c), new(0x80d28b26), new(0x8098a12a), new(0x80009985)];

    [PropertyDisplay("버튼 누름 색상")]
    public Color[] ButtonPushColor = [new(0xff000080), new(0xff008080), new(0xff000050), new(0xff000060), new(0xff005050), new(0xff006060)];

    [PropertyDisplay("텍스트 색상")]
    public Color[] TextColors = [new(0xffffffff), new(0xff00ffff), new(0xff0000ff),
     new(0xff00ff00), new(0xff0080ff), new(0xffff00ff), new(0x80808080), new(0x80800080),
     new(0x80ffffff), new(0x8000ff00), new(0xffffff00), new(0x800000ff), new(0xff404040),
     new(0xffff0000), new(0xff000000), new(0x80008080), new(0x8080ff80), new(0xffc0c0c0)];

    [PropertyDisplay("충돌 디버그 색상")]
    public Color[] CollisionColors = [new(0xff00ff00), new(0xff00ffff), new(0xff0000ff)];

    [PropertyDisplay("경로 탐색 디버그 색상")]
    public Color[] PathfindingColors = [new(0xff007fff), new(0xff808080), new(0xff0000ff), new(0xffff0080)];

    [PropertyDisplay("경로 탐색 디버그 색상 5")]
    public Color PathfindingColors5 = new(0xffff0000);

    [PropertyDisplay("경로 탐색 디버그 색상 6")]
    public Color PathfindingColors6 = new(0xffffffff);

    [PropertyDisplay("경로 탐색 디버그 색상 7")]
    public Color PathfindingColors7 = new(0x80164bcb);

    [PropertyDisplay("경로 탐색 디버그 색상 8")]
    public Color PathfindingColors8 = new(0x808236d3);

    public static ColorConfig DefaultConfig => new();
}
