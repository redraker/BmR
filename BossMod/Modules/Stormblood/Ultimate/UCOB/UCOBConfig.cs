using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.Stormblood.Ultimate.UCOB;

[ConfigDisplay(Order = 0x200, Parent = typeof(StormbloodConfig))]
public sealed class UCOBConfig() : ConfigNode()
{
    [PropertyDisplay("P1 파이어볼 1: 탱커와 힐러의 쉐어 회피 안내 추가")]
    public bool P1Fireball1LBHints = true;

    [PropertyDisplay("P3 퀵마치/헤븐스폴 트리오: 안전 지점 배정 (바하무트를 북쪽/위쪽으로 간주, 왼쪽 파티는 왼쪽으로 이동, L1/R1은 보스에 가장 가까운 위치)")]
    [GroupDetails(["L1", "L2", "L3", "L4", "R1", "R2", "R3", "R4"])]
    [GroupPreset("Hector: THMR", [0, 4, 1, 5, 2, 6, 3, 7])]
    [GroupPreset("LPDU: HTTH/RMMR", [1, 2, 0, 3, 5, 6, 4, 7])]
    public GroupAssignmentUnique P3QuickmarchTrioAssignments = new() { Assignments = [0, 4, 1, 5, 2, 6, 3, 7] };

    [PropertyDisplay("P3 헤븐스폴 트리오: 탑 우선순위 (나엘부터 시계 방향)")]
    [GroupDetails(["0", "1", "2", "3", "4", "5", "6", "7"])]
    [GroupPreset("Hector: THMR, G1 CCW, G2 CW", [7, 0, 6, 1, 5, 2, 4, 3])]
    public GroupAssignmentUnique P3HeavensfallTrioTowers = new() { Assignments = [7, 0, 6, 1, 5, 2, 4, 3] };

    [SectionStart("AI 전용 설정")]
    [PropertyDisplay("P1: 플러밋을 맞을 플레이어 지정 (리미트 브레이크용)", renderer: typeof(RolesRenderer))]
    public BitMask P1PlummetTargets = new();
}

public sealed class RolesRenderer : PropertyRenderer
{
    public override bool Draw(PropertyDisplayAttribute attrs, bool nested, ConfigNode node, object value, ConfigRoot root, UITree tree, WorldState ws)
    {
        var cfg = (UCOBConfig)node;

        if (attrs.Tooltip.Length > 0)
        {
            UIMisc.HelpMarker(attrs.Tooltip);
            ImGui.SameLine();
        }

        var modified = false;

        foreach (var _ in tree.Node(attrs.Label, false))
        {
            using (ImRaii.PushIndent())
            {
                for (var i = 2; i < 8; ++i)
                {
                    var assignment = (PartyRolesConfig.Assignment)i;
                    var isChecked = cfg.P1PlummetTargets[i];
                    if (UIMisc.Checkbox($"{assignment}###plummet{i}", ref isChecked))
                    {
                        if (isChecked)
                        {
                            cfg.P1PlummetTargets.Set(i);
                        }
                        else
                        {
                            cfg.P1PlummetTargets.Clear(i);
                        }
                        modified = true;
                    }
                    if (i < 7)
                    {
                        ImGui.SameLine();
                    }
                }
            }
        }

        return modified;
    }
}

