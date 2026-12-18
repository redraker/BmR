using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using System.Diagnostics;
using System.IO;

namespace BossMod.RebornUI;

internal sealed class HomePage
{
    public const string DiscordUrl = M3Support.DiscordInvite;
    public const string GitHubUrl = "https://github.com/FFXIV-CombatReborn/BossmodReborn";

    private const float LogoSize = 56f;
    private const float FeatureMinWidth = 310f;

    private readonly record struct Feature(string Title, FontAwesomeIcon Icon, string Page, string Action, string[] Points);

    private readonly DirectoryInfo? _replayDir;
    private readonly Action<string> _navigate;
    private readonly Feature[] _features;
    private readonly float[] _featureHeights;

    public HomePage(DirectoryInfo? replayDir, Action<string> navigate)
    {
        _replayDir = replayDir;
        _navigate = navigate;
        _features =
        [
            new("레이더", FontAwesomeIcon.Bullseye, nameof(BossModuleConfig), "레이더 설정",
            [
                "플레이어, 보스, 범위 공격 및 기믹을 표시하는 투기장 미니맵입니다.",
                "예정된 범위 공격에 맞을 가능성이 있는지 표시합니다.",
                "지원 콘텐츠에 표시된 전투에서 사용할 수 있습니다.",
            ]),
            new("프리셋", FontAwesomeIcon.LayerGroup, SettingsWindow.PresetsPage, "프리셋 편집",
            [
                "이동 및 대상 지정 모듈로 자동 이동 설정을 재정의합니다.",
                "다른 플러그인이 IPC를 통해 프리셋을 생성하거나 선택할 수 있습니다.",
            ]),
            new("쿨다운 플래너", FontAwesomeIcon.CalendarAlt, SettingsWindow.FightsPage, "지원 콘텐츠",
            [
                "지원하는 보스의 쿨다운 계획을 생성합니다.",
                "선택한 시점에 지정한 기술을 사용합니다. Rotation Solver Reborn으로 계획된 기술을 실행할 수도 있습니다.",
            ]),
            new("자동 이동", FontAwesomeIcon.Robot, nameof(AI.AIConfig), "자동 이동 설정",
            [
                "전투 모듈이 레이더에 표시하는 안전 위치로 캐릭터를 이동합니다.",
                "측후면 전용 모드는 대상의 측면 또는 후면으로 이동합니다.",
                "모르는 플레이어와 함께 전투할 때는 사용하지 않는 것을 권장합니다.",
            ]),
            new("리플레이", FontAwesomeIcon.Film, nameof(ReplayManagementConfig), "리플레이 설정",
            [
                "전투 모듈 개발, 오류 분석 및 쿨다운 계획 작성에 사용합니다.",
                "문제를 문의할 때 리플레이를 첨부하세요. 익명화하지 않은 리플레이에는 캐릭터 이름이 포함됩니다.",
                "리플레이 설정에서 관리 창 표시 또는 자동 녹화를 켤 수 있습니다.",
            ]),
        ];
        _featureHeights = new float[_features.Length];
    }

    public void Draw()
    {
        DrawHero();
        DrawSectionTitle("기능");
        DrawFeatures();
        DrawResources();
    }

    private static void DrawHero()
    {
        var s = M3.Scheme;
        using var card = M3Card.Begin("home_hero", style: M3CardStyle.Elevated);

        var logoSize = LogoSize * M3.Scale;
        var origin = ImGui.GetCursorScreenPos();
        ImGui.Dummy(new(logoSize));
        M3Brand.DrawLogo(ImGui.GetWindowDrawList(), origin, logoSize);
        ImGui.SameLine(0f, M3.Space3);

        float titleHeight;
        using (ImRaii.PushFont(M3.TitleLarge))
        {
            titleHeight = ImGui.GetTextLineHeight();
        }
        var blockHeight = titleHeight + M3.Space1 + ImGui.GetFrameHeight();
        ImGui.SetCursorScreenPos(new(ImGui.GetCursorScreenPos().X, origin.Y + MathF.Max(0f, (logoSize - blockHeight) * 0.5f)));
        using (ImRaii.Group())
        {
            using (ImRaii.PushFont(M3.TitleLarge))
            using (ImRaii.PushColor(ImGuiCol.Text, M3.TextColor(s.Primary)))
            {
                ImGui.TextUnformatted("BossMod Reborn");
            }

            ImGui.Dummy(new(0f, M3.Space1 - ImGui.GetStyle().ItemSpacing.Y));
            M3Widgets.Pill("##home_version", M3Brand.Version, s.Primary, FontAwesomeIcon.InfoCircle);
            ImGui.SameLine(0f, M3.Space1);
            M3Widgets.Pill("##home_fork", "BossMod(VBM) 포크", s.Tertiary, FontAwesomeIcon.CodeBranch);
        }

        ImGui.SetCursorScreenPos(new(origin.X, MathF.Max(origin.Y + logoSize, ImGui.GetCursorScreenPos().Y)));
        ImGui.Dummy(new(0f, M3.Space2));
        M3Text.Draw("BossMod Reborn (BMR) provides fight radars, automovement, and cooldown planning. Each feature can be turned on and off on its own, and support is available on the Combat Reborn Discord.", M3TextStyle.Muted, true);

        ImGui.Dummy(new(0f, M3.Space2));
        var flow = new M3Flow();
        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.Comments, "Discord"));
        M3Support.DiscordButton("##home_discord");
        flow.Next(M3Support.KofiButtonWidth);
        M3Support.KofiButton("##home_kofi");

        ImGui.Dummy(new(0f, M3.Space2));
        M3Widgets.Banner("##home_fork_warning", "지원 문의는 Combat Reborn Discord에서 해 주세요. VBM과 BMR을 동시에 로드하는 것은 지원되지 않습니다.",
            M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle);
    }

    private static void DrawSectionTitle(string title)
    {
        ImGui.Dummy(new(0f, M3.Space1));
        using (ImRaii.PushFont(M3.TitleMedium))
        using (ImRaii.PushColor(ImGuiCol.Text, M3.TextColor(M3.Scheme.OnSurface)))
        {
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + M3.Space1);
            ImGui.TextUnformatted(title);
        }
        ImGui.Dummy(new(0f, M3.Space1 - ImGui.GetStyle().ItemSpacing.Y));
    }

    private void DrawFeatures()
    {
        var columns = Math.Clamp((int)(ImGui.GetContentRegionAvail().X / (FeatureMinWidth * M3.Scale)), 1, 2);
        using var table = ImRaii.Table("##home_features", columns, ImGuiTableFlags.SizingStretchSame);
        if (!table)
        {
            return;
        }

        for (var row = 0; row < _features.Length; row += columns)
        {
            var end = Math.Min(row + columns, _features.Length);
            var rowHeight = 0f;
            for (var i = row; i < end; ++i)
            {
                rowHeight = MathF.Max(rowHeight, _featureHeights[i]);
            }

            ImGui.TableNextRow();
            for (var i = row; i < end; ++i)
            {
                ImGui.TableNextColumn();
                DrawFeature(i, rowHeight);
            }
        }
    }

    private void DrawFeature(int index, float rowHeight)
    {
        ref readonly var feature = ref _features[index];
        var accent = M3.AccentFor(index);
        using var card = M3Card.Begin($"home_feature_{index}", feature.Title, feature.Icon, accent);

        var top = ImGui.GetCursorPosY();
        foreach (var point in feature.Points)
        {
            M3Text.Bullet(point, M3TextStyle.Muted, dot: accent);
        }

        var height = ImGui.GetCursorPosY() - top;
        _featureHeights[index] = height;
        if (rowHeight > height)
        {
            ImGui.SetCursorPosY(top + rowHeight);
        }

        ImGui.Dummy(new(0f, M3.Space1));
        if (M3Widgets.Button($"##home_open_{index}", feature.Action, M3ButtonStyle.Tonal, FontAwesomeIcon.ArrowRight))
        {
            _navigate(feature.Page);
        }
    }

    private void DrawResources()
    {
        using var card = M3Card.Begin("home_resources", "관련 자료", FontAwesomeIcon.Link, M3.Scheme.Secondary);
        var width = MathF.Max(1f, ImGui.GetContentRegionAvail().X - M3Card.RightInset);
        var error = "";

        if (M3List.Item("##home_github", "GitHub", "소스 코드, 릴리스 및 문제 보고", leadingIcon: FontAwesomeIcon.CodeBranch, trailingIcon: FontAwesomeIcon.ExternalLinkAlt, width: width))
        {
            error = OpenLink(GitHubUrl);
        }

        if (M3List.Item("##home_replays", "리플레이 폴더", _replayDir?.FullName ?? "리플레이 폴더가 설정되지 않았습니다.", leadingIcon: FontAwesomeIcon.FolderOpen, trailingIcon: FontAwesomeIcon.ExternalLinkAlt,
            enabled: _replayDir != null, width: width, tooltip: _replayDir?.FullName))
        {
            error = OpenDirectory(_replayDir!);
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
