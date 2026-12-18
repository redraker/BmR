using Dalamud.Interface;
using RebornMaterial;
using System.Text.Json;

namespace BossMod.RebornUI;

[ConfigDisplay(Name = "인터페이스", Order = -2, Tags = ["theme", "accent", "scale", "size", "material", "animation", "motion"])]
public sealed class InterfaceConfig : ConfigNode, IM3Settings
{
    [SectionStart("테마", icon: FontAwesomeIcon.Palette)]
    [PropertyDisplay("강조 색상", tooltip: "이 색상을 기준으로 전체 색상 테마가 구성됩니다. 프리셋을 선택하거나 마지막 색상 칸에서 직접 지정하세요.")]
    public Color AccentColor = Color.FromRGBA(0x5BA7B7FF);

    [PropertyDisplay("텍스트 크기", tooltip: "Dalamud의 기본 글꼴 크기를 기준으로 텍스트 크기를 조정합니다.", format: "%.2fx", step: 0.05f)]
    [PropertySlider(0.75f, 2f)]
    public float TextScale = 1f;

    [PropertyDisplay("텍스트 대비", tooltip: "배경 대비 텍스트 및 설명을 밝게 표시합니다. 0%는 기본값입니다.", format: "%.0f%", step: 0.05f, factor: 100f)]
    [PropertySlider(0f, 1f)]
    public float TextContrast = 0f;

    [PropertyDisplay("조작 요소 크기", tooltip: "버튼, 스위치, 입력란 등 조작 요소의 크기를 조정합니다.", format: "%.2fx", step: 0.05f)]
    [PropertySlider(0.75f, 2f)]
    public float ElementScale = 1f;

    [PropertyDisplay("여백", tooltip: "요소의 크기를 유지하면서 요소 사이의 여백을 조정합니다.", format: "%.2fx", step: 0.05f)]
    [PropertySlider(0.5f, 2f)]
    public float PaddingScale = 1f;

    [PropertyDisplay("애니메이션 길이", tooltip: "창 접기나 카드 열기 등의 애니메이션 지속 시간을 조정합니다. 0%는 사용 안 함입니다.", format: "%.0f%", step: 0.05f, factor: 100f)]
    [PropertySlider(0f, 2f)]
    public float MotionScale = 1f;

    [PropertyDisplay("간결한 배치", tooltip: "여백과 항목 높이를 줄여 더 많은 내용을 화면에 표시합니다.")]
    public bool CompactSettings = false;

    [PropertyDisplay("항목 아래 설명 표시", tooltip: "설정 이름 아래에 설명을 표시합니다. 끄면 마우스를 올렸을 때 설명이 표시됩니다.")]
    public bool InlineDescriptions = true;

    [PropertyDisplay("아이콘만 표시하는 사이드바", tooltip: "사이드바를 아이콘만 표시하는 좁은 영역으로 변경합니다. 아이콘에 마우스를 올리면 이름이 표시됩니다.")]
    public bool IconSidebar = false;

    public readonly record struct WindowAppearance(float? Opacity, float? Blur);

    public Dictionary<string, WindowAppearance> WindowAppearances = [];

    public override void Deserialize(JsonElement json, JsonSerializerOptions options)
    {
        base.Deserialize(json, options);
        TextScale = ClampScale(TextScale, 0.75f, 2f);
        ElementScale = ClampScale(ElementScale, 0.75f, 2f);
        PaddingScale = ClampScale(PaddingScale, 0.5f, 2f);
        MotionScale = ClampScale(MotionScale, 0f, 2f);
        TextContrast = float.IsFinite(TextContrast) ? Math.Clamp(TextContrast, 0f, 1f) : 0f;
        AccentColor = Color.FromFloat4(AccentColor.ToFloat4() with { W = 1f });
    }

    internal void RestoreWindowAppearance(M3FoldWindow window)
        => RestoreWindowAppearance(UIWindow.WindowId(window.WindowName), window);

    internal void RestoreWindowAppearance(string key, M3FoldWindow window)
    {
        var saved = WindowAppearances.GetValueOrDefault(key);
        window.WindowOpacity = saved.Opacity is float opacity && float.IsFinite(opacity) && opacity < 0.995f
            ? Math.Clamp(opacity, 0.1f, 1f) : null;
        window.BackgroundBlur = saved.Blur is float blur && float.IsFinite(blur) && blur > 0.005f
            ? Math.Clamp(blur, 0f, 1f) : null;
    }

    internal bool SaveWindowAppearance(M3FoldWindow window, bool themeChanged = false, bool notify = true)
        => SaveWindowAppearance(UIWindow.WindowId(window.WindowName), window, themeChanged, notify);

    internal bool SaveWindowAppearance(string key, M3FoldWindow window, bool themeChanged = false, bool notify = true)
    {
        var next = new WindowAppearance(window.WindowOpacity, window.BackgroundBlur);
        if (WindowAppearances.GetValueOrDefault(key) != next)
        {
            var updated = new Dictionary<string, WindowAppearance>(WindowAppearances);
            if (next == default)
            {
                updated.Remove(key);
            }
            else
            {
                updated[key] = next;
            }

            WindowAppearances = updated;
            themeChanged = true;
        }

        if (themeChanged && notify)
        {
            Modified.Fire();
        }

        return themeChanged;
    }

    private static float ClampScale(float value, float min, float max)
        => float.IsFinite(value) ? Math.Clamp(value, min, max) : 1f;

    Vector4 IM3Settings.UiAccentColor
    {
        get => AccentColor.ToFloat4();
        set => AccentColor = Color.FromFloat4(value);
    }

    float IM3Settings.UiTextScale
    {
        get => TextScale;
        set => TextScale = value;
    }

    float IM3Settings.UiTextContrast
    {
        get => TextContrast;
        set => TextContrast = value;
    }

    float IM3Settings.UiElementScale
    {
        get => ElementScale;
        set => ElementScale = value;
    }

    float IM3Settings.UiPaddingScale
    {
        get => PaddingScale;
        set => PaddingScale = value;
    }

    float IM3Settings.UiMotionScale
    {
        get => MotionScale;
        set => MotionScale = value;
    }

    bool IM3Settings.UiIconSidebar
    {
        get => IconSidebar;
        set => IconSidebar = value;
    }

    bool IM3Settings.UiCompactLayout
    {
        get => CompactSettings;
        set => CompactSettings = value;
    }

    bool IM3Settings.UiInlineDescriptions
    {
        get => InlineDescriptions;
        set => InlineDescriptions = value;
    }

    bool IM3Settings.UiDescriptionTooltips => !InlineDescriptions;
}
