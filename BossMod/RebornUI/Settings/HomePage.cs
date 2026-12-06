using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using System.Diagnostics;
using System.IO;

namespace BossMod.RebornUI;

internal sealed class HomePage(DirectoryInfo? replayDir, Action<string> navigate)
{
    public const string DiscordUrl = "https://discord.gg/p54TZMPnC9";
    public const string GitHubUrl = "https://github.com/FFXIV-CombatReborn/BossmodReborn";
    public const string WikiUrl = "https://github.com/awgil/ffxiv_bossmod/wiki";

    private static readonly Vector4 DiscordColor = Color.FromComponents(88u, 101u, 242u).ToFloat4();

    private readonly record struct Feature(string Title, FontAwesomeIcon Icon, string Page, string Action, string[] Points);

    private readonly Feature[] _features =
    [
        new("레이더", FontAwesomeIcon.Bullseye, nameof(BossModuleConfig), "레이더 설정",
        [
            "플레이어와 보스의 위치, 곧 발생할 장판 공격과 주요 기믹을 표시하는 화면 속 미니맵입니다.",
            "각 기술의 효과를 모두 외울 필요 없이, 다가오는 장판 공격에 맞을지 확인할 수 있습니다.",
            "지원 전투 목록에 있는 모든 전투에서 작동합니다.",
        ]),
        new("자동 전투 (미지원)", FontAwesomeIcon.Bolt, SettingsWindow.PresetsPage, "프리셋 편집",
        [
            "VBM의 자동 전투 시스템입니다.",
            "Combat Reborn 팀에서 지원하지 않지만, 다른 플러그인과의 호환성을 위해 VBM 변경 사항을 반영합니다.",
        ]),
        new("쿨다운 계획", FontAwesomeIcon.CalendarAlt, SettingsWindow.FightsPage, "지원 전투",
        [
            "지원하는 보스 전투의 쿨다운 사용 계획을 작성합니다.",
            "특정 기술을 정해진 시점에 사용하도록 계획하며 Rotation Solver Reborn과의 호환성을 제공합니다.",
        ]),
        new("자동 이동", FontAwesomeIcon.Robot, nameof(AI.AIConfig), "자동 이동 설정",
        [
            "전투 모듈이 레이더에 표시한 안전 지점으로 캐릭터를 이동시킵니다.",
            "위치 조건 전용 모드는 기믹을 무시하고 대상의 측면 또는 후방으로만 이동합니다.",
            "잘 모르는 다른 플레이어와 함께 플레이할 때는 사용하지 않는 것이 좋습니다.",
        ]),
        new("리플레이", FontAwesomeIcon.Film, nameof(ReplayManagementConfig), "리플레이 설정",
        [
            "전투 모듈을 제작하고 문제를 분석하며 쿨다운 계획을 작성하는 데 사용됩니다.",
            "도움을 요청할 때는 리플레이를 함께 첨부하세요. 익명화하지 않은 리플레이에는 캐릭터 이름이 포함됩니다.",
            "리플레이 메뉴에서 리플레이 관리 창 또는 자동 기록을 활성화하세요.",
        ]),
    ];

    public void Draw()
    {
        var s = M3.Scheme;
        using (M3Card.Begin("home_intro", "BossMod Reborn", FontAwesomeIcon.None, s.Primary, M3CardStyle.Elevated))
        {
            var logoSize = 64f * M3.Scale;
            ImGui.Dummy(new(logoSize));
            RebornFoldWindow.DrawLogo(ImGui.GetWindowDrawList(), ImGui.GetItemRectMin(), logoSize);
            ImGui.SameLine(0f, M3.Space3);
            using (ImRaii.Group())
            {
                M3Text.Draw("BossMod Reborn(BMR)은 전투 레이더, 자동 이동, 쿨다운 계획 기능을 제공합니다. 각 기능은 개별적으로 켜거나 끌 수 있으며, Combat Reborn Discord에서 지원을 받을 수 있습니다.", M3TextStyle.Body, true);
            }
            ImGui.Dummy(new(0f, M3.Space1));
            M3Widgets.Banner("##home_fork", "이 플러그인은 원본 BossMod(VBM)의 포크입니다. 지원 문의는 Combat Reborn Discord에서만 해주세요. VBM과 BMR을 동시에 불러오지 마세요. 동시 사용은 검증되지 않았으며 지원하지 않습니다.",
                M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle);
        }

        DrawFeatures();
        DrawLinks();
    }

    private void DrawFeatures()
    {
        var columns = ImGui.GetContentRegionAvail().X >= 620f * M3.Scale ? 2 : 1;
        using var table = ImRaii.Table("##home_features", columns, ImGuiTableFlags.SizingStretchSame);
        if (!table)
        {
            return;
        }

        for (var i = 0; i < _features.Length; ++i)
        {
            ImGui.TableNextColumn();
            ref readonly var feature = ref _features[i];
            using var card = M3Card.Begin($"home_feature_{i}", feature.Title, feature.Icon, M3.AccentFor(i));
            foreach (var point in feature.Points)
            {
                M3Text.Bullet(point, M3TextStyle.Muted, dot: M3.AccentFor(i));
            }

            ImGui.Dummy(new(0f, M3.Space1));
            if (M3Widgets.Button($"##home_open_{i}", feature.Action, M3ButtonStyle.Tonal, FontAwesomeIcon.ArrowRight))
            {
                navigate(feature.Page);
            }
        }
    }

    private void DrawLinks()
    {
        using var card = M3Card.Begin("home_links", "링크", FontAwesomeIcon.Link, M3.Scheme.Secondary);
        var error = "";
        var flow = new M3Flow();

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.Comments, "Combat Reborn Discord"));
        if (M3Widgets.Button("##home_discord", "Combat Reborn Discord", M3ButtonStyle.Filled, FontAwesomeIcon.Comments, accent: DiscordColor))
        {
            error = OpenLink(DiscordUrl);
        }

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.CodeBranch, "GitHub"));
        if (M3Widgets.Button("##home_github", "GitHub", M3ButtonStyle.Tonal, FontAwesomeIcon.CodeBranch))
        {
            error = OpenLink(GitHubUrl);
        }

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.Book, "BossMod wiki"));
        if (M3Widgets.Button("##home_wiki", "BossMod wiki", M3ButtonStyle.Tonal, FontAwesomeIcon.Book))
        {
            error = OpenLink(WikiUrl);
        }

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.FolderOpen, "리플레이 폴더 열기"));
        if (M3Widgets.Button("##home_replays", "리플레이 폴더 열기", M3ButtonStyle.Outlined, FontAwesomeIcon.FolderOpen, enabled: replayDir != null, tooltip: replayDir?.FullName))
        {
            error = OpenDirectory(replayDir!);
        }

        if (error.Length > 0)
        {
            M3Snackbar.Show(error, severity: M3Severity.Error);
        }
    }

    public static string OpenLink(string link)
    {
        try
        {
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening link {link}: {e}");
            return $"Failed to open link '{link}', open it manually in the browser.";
        }
    }

    private static string OpenDirectory(DirectoryInfo dir)
    {
        if (!dir.Exists)
        {
            return $"Directory '{dir}' not found.";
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
