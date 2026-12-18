using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;

namespace BossMod.RebornUI;

internal sealed partial class SettingsWindow
{
    private static readonly (string, string)[] _autorotationCommands =
    [
        ( "ar clear", "프리셋을 해제하고 일시 중지된 쿨다운 계획을 재개합니다." ),
        ( "ar disable", "쿨다운 계획을 일시 중지합니다." ),
        ( "ar set Preset", "프리셋을 설정하고 자동 이동을 켭니다." ),
        ( "ar toggle Preset", "프리셋을 설정하거나 활성화되어 있으면 해제합니다." ),
        ( "ar ui", "쿨다운 계획 창을 전환합니다." ),
    ];

    private static readonly (string, string)[] _availableOtherCommands =
    [
        ( "", "이 창을 엽니다." ),
        ( "restorerotation", "기술 사용 후 캐릭터 방향 복원 설정을 전환합니다." ),
        ( "resetcolors", "모든 색상을 기본값으로 되돌립니다." ),
        ( "d", "디버그 메뉴를 엽니다." ),
        ( "r", "리플레이 메뉴를 엽니다." ),
        ( "r on/off", "리플레이 기록을 시작하거나 중지합니다." ),
        ( "gc", "가비지 컬렉션을 실행합니다." ),
        ( "radar", "레이더 표시를 전환합니다." ),
        ( "radar on/off", "레이더 표시를 켜거나 끕니다." ),
        ( "radar reset", "레이더 창을 화면 중앙으로 이동합니다." ),
        ( "cfg", "모든 설정을 나열합니다. /bmr cfg <config> <field> <value>로 설정을 변경합니다." )
    ];

    private static void DrawCommands()
    {
        DrawCommandCard("cmd_general", "일반", FontAwesomeIcon.Terminal, "/bmr", _availableOtherCommands, 0);
        DrawCommandCard("cmd_ai", "자동 이동", FontAwesomeIcon.Robot, "/bmrai", AI.AICommands.Help, 1);
        DrawCommandCard("cmd_ar", "프리셋 및 계획", FontAwesomeIcon.Bolt, "/bmr", _autorotationCommands, 2);
    }

    private static void DrawCommandCard(string id, string title, FontAwesomeIcon icon, string prefix, (string, string)[] commands, int index)
    {
        using var card = M3Card.Begin(id, title, icon, M3.AccentFor(index), subtitle: $"{prefix} 명령으로 시작합니다");
        using var scope = ImRaii.PushId(id);
        var button = M3Widgets.IconButtonSize;
        using var table = ImRaii.Table($"##{id}_commands", 2, ImGuiTableFlags.SizingStretchProp);
        if (!table)
        {
            return;
        }

        ImGui.TableSetupColumn("##command_description", ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn("##command_copy", ImGuiTableColumnFlags.WidthFixed, button + M3.Space2);
        foreach (var (args, description) in commands)
        {
            var command = args.Length > 0 ? $"{prefix} {args}" : prefix;
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(command);
            using (ImRaii.PushFont(UiBuilder.DefaultFont))
            {
                ImGui.TextWrapped(description);
            }

            ImGui.TableNextColumn();
            ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 2f * M3.Scale);
            _ = M3Widgets.CopyIconButton($"##{command}", command, snackbar: $"{command} 복사됨");
        }
    }
}
