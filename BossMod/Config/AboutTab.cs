using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using System.Diagnostics;
using System.IO;

namespace BossMod;

public sealed class AboutTab(DirectoryInfo? replayDir)
{
    private static readonly Color TitleColor = Color.FromComponents(255u, 165u, default);
    private static readonly Color SectionBgColor = Color.FromComponents(38u, 38u, 38u);
    private static readonly Color BorderColor = Color.FromComponents(178u, 178u, 178u, 204u);
    private static readonly Color DiscordColor = Color.FromComponents(88u, 101u, 242u);

    private string _lastErrorMessage = "";

    public void Draw()
    {
        using var wrap = ImRaii.TextWrapPos(0);

        ImGui.TextUnformatted("BossModReborn(BMR)은 보스 전투 레이더, 자동 전투, 쿨다운 계획, AI 기능을 제공합니다. 각 모듈은 개별적으로 켜고 끌 수 있습니다. 지원이 필요하면 이 탭 아래에 연결된 디스코드 서버를 이용하세요.");
        ImGui.TextUnformatted("이 플러그인은 원본 BossMod(VBM)의 포크입니다. 지원 문의는 Combat Reborn 디스코드에서만 받습니다.");
        ImGui.TextUnformatted("VBM과 이 포크를 동시에 불러오지 마세요. 함께 사용할 경우의 동작은 확인되지 않았으며 지원하지 않습니다.");
        ImGui.Spacing();
        DrawSection("레이더",
        [
            "플레이어와 보스의 위치, 곧 발생할 장판, 각종 기믹을 미니맵으로 보여주는 화면을 제공합니다.",
            "기술 이름을 일일이 외우지 않아도 기믹을 파악할 수 있습니다.",
            "예정된 장판에 캐릭터가 맞는지 미리 확인할 수 있습니다.",
            "Enabled for supported bosses, visible in the \"Supported bosses\" tab.",
        ]);
        ImGui.Spacing();
        DrawSection("자동 전투",
        [
            "가능한 한 최적의 기술 순서를 실행합니다.",
            "Go to the \"Autorotation presets\" tab to create a preset.",
            "각 자동 전투 모듈의 완성도는 툴팁에 표시됩니다.",
            "Guide for using this feature can be found on the wiki.",
        ]);
        ImGui.Spacing();
        DrawSection("쿨다운 계획기",
        [
            "지원되는 보스의 쿨다운 사용 계획을 만듭니다.",
            "특정 전투에서는 자동 전투 기능을 대체합니다.",
            "원하는 기술을 정해 둔 시점에 사용하도록 계획할 수 있습니다.",
            "Guide for using this feature can be found on the wiki.",
        ]);
        ImGui.Spacing();
        DrawSection("자동 이동 시스템",
        [
            "전투 모듈이 판단한 안전 지대에 맞춰 캐릭터를 자동으로 이동합니다. 안전 지대는 레이더에 표시됩니다.",
            "방향 맞춤 전용 모드는 대상의 측면이나 후방으로만 이동하며, 기믹 대응은 직접 해야 합니다.",
            "모르는 플레이어와 함께 플레이할 때는 사용하지 않는 것이 좋습니다.",
            "다른 플러그인이 이 기능을 연결해 던전 전체를 자동화할 수 있습니다.",
        ]);
        ImGui.Spacing();
        DrawSection("리플레이",
        [
            "전투 모듈을 만들거나 문제를 분석하고 쿨다운 계획을 세울 때 유용합니다.",
            "도움을 요청할 때 리플레이를 함께 보내 주세요. 리플레이에는 캐릭터 이름이 포함됩니다.",
            "설정 > 리플레이 관리 창 표시에서 켤 수 있습니다. 자동 녹화를 활성화해도 됩니다.",
            $"파일 위치: '{replayDir}'.",
        ]);
        ImGui.Spacing();
        ImGui.Spacing();

        using (ImRaii.PushColor(ImGuiCol.Button, DiscordColor.ABGR))
        {
            if (ImGui.Button("Combat Reborn Discord", new(220, 0)))
            {
                _lastErrorMessage = OpenLink("https://discord.gg/p54TZMPnC9");
            }
        }

        ImGui.SameLine();
        if (ImGui.Button("BossModReborn GitHub", new(220, 0)))
        {
            _lastErrorMessage = OpenLink("https://github.com/FFXIV-CombatReborn/BossmodReborn");
        }

        ImGui.SameLine();
        if (ImGui.Button("BossMod Wiki", new(130, 0)))
        {
            _lastErrorMessage = OpenLink("https://github.com/awgil/ffxiv_bossmod/wiki");
        }

        ImGui.SameLine();
        if (ImGui.Button("리플레이 폴더 열기", new(180, 0)) && replayDir != null)
        {
            _lastErrorMessage = OpenDirectory(replayDir);
        }

        if (_lastErrorMessage.Length > 0)
        {
            using var color = ImRaii.PushColor(ImGuiCol.Text, Colors.TextColor3);
            ImGui.TextUnformatted(_lastErrorMessage);
        }
    }

    private static void DrawSection(string title, string[] bulletPoints)
    {
        using var colorBackground = ImRaii.PushColor(ImGuiCol.ChildBg, SectionBgColor.ABGR);
        using var colorBorder = ImRaii.PushColor(ImGuiCol.Border, BorderColor.ABGR);
        var height = ImGui.GetTextLineHeightWithSpacing() * (bulletPoints.Length + 2);
        using var section = ImRaii.Child(title, new(0, height), false, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.AlwaysUseWindowPadding);

        if (!section)
        {
            return;
        }

        using (ImRaii.PushColor(ImGuiCol.Text, TitleColor.ABGR))
        {
            ImGui.TextUnformatted(title);
        }

        ImGui.Separator();
        ImGui.PushTextWrapPos();
        foreach (var point in bulletPoints)
        {
            ImGui.Bullet();
            ImGui.SameLine();
            ImGui.TextUnformatted(point);
        }
        ImGui.PopTextWrapPos();
    }

    private static string OpenLink(string link)
    {
        try
        {
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening link {link}: {e}");
            return $"링크 '{link}', open it manually in the browser.";
        }
    }

    private static string OpenDirectory(DirectoryInfo dir)
    {
        if (!dir.Exists)
        {
            return $"폴더 '{dir}'을(를) 찾을 수 없습니다.";
        }

        try
        {
            Process.Start(new ProcessStartInfo(dir.FullName) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening directory {dir}: {e}");
            return $"Failed to open folder '{dir}', open it manually.";
        }
    }
}
