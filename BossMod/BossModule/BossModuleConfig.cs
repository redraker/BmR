using Dalamud.Bindings.ImGui;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BossMod;

[ConfigDisplay(Name = "보스 모듈 및 레이더", Order = 1)]
public sealed class BossModuleConfig : ConfigNode
{
    public bool RadarResize;

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        if (ImGui.Button("창 가운데로 이동"))
        {
            Service.BossModWindow?.RecenterWindow();
        }
    }

    // boss module settings
    [PropertyDisplay("모듈을 불러올 최소 완성도", tooltip: "일부 모듈은 '작업 중' 상태이며 이 값을 변경하지 않으면 자동으로 불러오지 않습니다.")]
    public BossModuleInfo.Maturity MinMaturity = BossModuleInfo.Maturity.Contributed;

    // Modules explicitly disabled from Supported fights. Primary actor OIDs are used as unique module IDs.
    public uint[] DisabledModuleOIDs = [];
    [JsonIgnore]
    internal HashSet<uint>? _disabledModuleOIDs;

    [PropertyDisplay("모듈의 기술 자동 사용 허용", tooltip: "예: 넉백이 발생하기 전에 넉백 방지 기술을 자동으로 사용할 수 있습니다.")]
    public bool AllowAutomaticActions = true;

    [PropertyDisplay("임무 찾기에 지원 콘텐츠 표시", tooltip: "보스 모듈을 지원하는 일반 및 고난도 임무의 레벨 제한 옆에 'BMR' 표시를 추가합니다.\n표시 색상은 해당 임무에서 불러올 수 있는 보스 모듈 중 가장 낮은 완성도를 나타냅니다. 빨강 = 작업 중, 파랑 = 기여됨, 초록 = 검증됨, 금색 = AI 지원.")]
    public bool ShowDutyFinderIndicator = true;

    [PropertyDisplay("테스트용 레이더와 힌트 창 표시", tooltip: "보스 전투 중이 아니어도 레이더와 힌트 창을 설정할 수 있습니다.", separator: true, depends: nameof(EnableRadar))]
    public bool ShowDemo = false;

    // radar window settings
    [PropertyDisplay("레이더 사용", separator: true)]
    public bool EnableRadar = true;

    [PropertyDisplay("3D 월드에 레이더 투영")]
    public bool ProjectRadarInto3DWorld = false;

    [PropertyDisplay("3D 월드에 액터 삼각형 표시", tooltip: "일반 액터 삼각형을 표시합니다. 끄더라도 넉백 목적지를 포함한 기믹 표시는 계속 보입니다.", depends: nameof(ProjectRadarInto3DWorld))]
    public bool ShowActorTrianglesIn3DWorld = true;

    [PropertyDisplay("투기장 테두리도 3D 월드에 표시", tooltip: "레이더를 3D 월드에 투영하면 투기장 테두리도 그립니다.", depends: nameof(ProjectRadarInto3DWorld))]
    public bool EnableArenaOutlineIn3DWorld = true;

    [PropertyDisplay("3D 월드에 텍스트와 아이콘 표시 허용", tooltip: "레이더를 3D 월드에 투영할 때 텍스트와 아이콘 표지판을 표시합니다.", depends: nameof(ProjectRadarInto3DWorld))]
    public bool EnableTextIconBillboards = true;

    [PropertyDisplay("표지판 높이 오프셋", tooltip: "표지판을 지면에서 몇 얄름 위에 표시할지 설정합니다. 시선 표식, 텍스트와 아이콘을 포함합니다.", depends: nameof(ProjectRadarInto3DWorld))]
    [PropertySlider(0f, 20f, Speed = 0.1f, Logarithmic = true)]
    public float BillboardHeightOffset = 5f;

    [PropertyDisplay("텍스트 표지판 글꼴 크기", tooltip: "3D 월드 표지판의 텍스트 크기를 변경합니다.", depends: nameof(ProjectRadarInto3DWorld))]
    [PropertySlider(17f, 250f, Speed = 0.5f, Logarithmic = true)]
    public float TextBillboardFontSize = 110f;

    [PropertyDisplay("아이콘 표지판 크기", tooltip: "3D 월드 표지판의 아이콘 크기를 변경합니다.", separator: true, depends: nameof(ProjectRadarInto3DWorld))]
    [PropertySlider(17f, 250f, Speed = 0.5f, Logarithmic = true)]
    public float IconBillboardFontSize = 110f;

    [PropertyDisplay("레이더와 힌트 창의 이동 및 마우스 조작 잠금")]
    public bool Lock = false;

    [PropertyDisplay("레이더 창 배경 투명화", tooltip: "투기장 바깥을 클릭하면 클릭이 통과합니다. 투기장을 드래그해 레이더를 이동하거나 마우스 오른쪽 버튼을 눌러 가운데로 옮기세요. 레이더를 잠그면 모든 클릭이 통과합니다. 투명 효과는 게임이 표시된 모니터에서만 작동합니다.")]
    public bool TrishaMode = true;

    [PropertyDisplay("레이더 투기장에 불투명 배경 추가")]
    public bool OpaqueArenaBackground = true;

    [PropertyDisplay("레이더 표시에 테두리와 그림자 표시")]
    public bool ShowOutlinesAndShadows = true;

    [PropertyDisplay("레이더 투기장 배율", tooltip: "레이더 창 안에 표시되는 투기장의 크기입니다.")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f, Logarithmic = true)]
    public float ArenaScale = 1f;

    [PropertyDisplay("레이더 요소 두께 배율", tooltip: "레이더 요소 테두리의 전체 두께를 조절합니다.")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f, Logarithmic = true)]
    public float ThicknessScale = 1f;

    [PropertyDisplay("카메라 방향에 맞춰 레이더 회전")]
    public bool RotateArena = true;

    [PropertyDisplay("지도 회전이 꺼져 있으면 180° 회전")]
    public bool FlipArena = false;

    [PropertyDisplay("Give radar extra space for rotations", tooltip: "If you are using the above setting, you can give the radar extra space on the sides before the edges are clipped in order to account for rotating your camera during an encounter or to give the cardinal directions space.")]
    [PropertySlider(1f, 2f, Speed = 0.1f, Logarithmic = true)]
    public float SlackForRotations = 1.5f;

    [PropertyDisplay("레이더에 투기장 테두리 표시")]
    public bool ShowBorder = true;

    [PropertyDisplay("Change arena border color if player is at risk", tooltip: "Changes the white border to red when you are standing somewhere you are likely to be hit by a mechanic")]
    public bool ShowBorderRisk = true;

    [PropertyDisplay("Pulse screen edges when player is at risk", tooltip: "A glow pulses in the risky arena border color (Enemy color) while a player warning is active. Works independently of the radar and 3D projection settings.")]
    public bool ShowScreenRiskBorder = false;

    [PropertyDisplay("Screen danger pulse intensity", depends: nameof(ShowScreenRiskBorder))]
    [PropertySlider(0f, 10f, Speed = 0.1f)]
    public float ScreenRiskBorderIntensity = 2.5f;

    [PropertyDisplay("Show cardinal direction names on radar")]
    public bool ShowCardinals = false;

    [PropertyDisplay("Cardinal direction font size", depends: nameof(ShowCardinals))]
    [PropertySlider(0.1f, 100f, Speed = 1f)]
    public float CardinalsFontSize = 17f;

    [PropertyDisplay("Show waymarks on radar")]
    public bool ShowWaymarks = false;

    [PropertyDisplay("Waymark font size", depends: nameof(ShowWaymarks))]
    [PropertySlider(0.1f, 100f, Speed = 1f)]
    public float WaymarkFontSize = 22f;

    [PropertyDisplay("Show signs on radar ('attack', 'bind', 'ignore', and shape markers)")]
    public bool ShowSigns = false;

    [PropertyDisplay("Always show all alive party members")]
    public bool ShowIrrelevantPlayers = false;

    [PropertyDisplay("Show role-based colors on otherwise uncolored players in the radar")]
    public bool ColorPlayersBasedOnRole = false;

    [PropertyDisplay("Always show focus targeted party member", separator: true)]
    public bool ShowFocusTargetPlayer = false;

    [PropertyDisplay("Actor triangle scale factor")]
    [PropertySlider(0.1f, 10f, Speed = 0.1f)]
    public float ActorScale = 1f;

    // hint window settings
    [PropertyDisplay("전투 전 공략 메모 팝업 표시", tooltip: "전투 시작 전에 해당 전투의 메모를 표시합니다. 각 전투의 팝업에서 다시 표시하지 않도록 설정할 수 있으며, 해당 전투의 설정 창에서 다시 켤 수 있습니다.")]
    public bool ShowPrePullHints = true;

    // Persisted separately from module-specific config so every encounter can support "Never show again". Primary actor OIDs are used as unique module IDs.
    public uint[] SuppressedPrePullHintOIDs = [];

    [JsonIgnore]
    internal HashSet<uint>? _suppressedPrePullHintOIDs;

    [PropertyDisplay("텍스트 힌트를 별도 창에 표시", tooltip: "레이더 창과 힌트 창을 분리해 힌트 창의 위치를 따로 조정할 수 있습니다.")]
    public bool HintsInSeparateWindow = false;

    [PropertyDisplay("별도 힌트 창 투명화")]
    public bool HintsInSeparateWindowTransparent = false;

    [PropertyDisplay("기믹 순서와 타이머 힌트 표시")]
    public bool ShowMechanicTimers = true;

    [PropertyDisplay("광역 공격 힌트 표시")]
    public bool ShowGlobalHints = true;

    [PropertyDisplay("플레이어 대상 힌트와 경고 표시", separator: true)]
    public bool ShowPlayerHints = true;

    public enum HintOutline { Off, Subtle, Strong }

    [PropertyDisplay("힌트 글자 굵게 표시")]
    public bool BoldHintText = false;

    [PropertyDisplay("텍스트 테두리", tooltip: "게임 화면 위에서 잘 보이도록 힌트 글자에 어두운 테두리를 추가합니다.")]
    public HintOutline HintTextOutline = HintOutline.Off;

    // misc. settings
    [PropertyDisplay("월드에 이동 방향 힌트 표시", tooltip: "일부 기믹에서 이동할 방향을 게임 월드의 화살표로 표시합니다.")]
    public bool ShowWorldArrows = false;

    [PropertyDisplay("근접 공격 거리 표시")]
    public bool ShowMeleeRangeIndicator = false;

    [PropertyDisplay("Maximum load distance", tooltip: "Maximum load distance in yalms (clamped to 100yalms for safety). If the boss is farther away than this, then a module will not be loaded or unloaded if already active.")]
    [PropertySlider(100f, 500f, Speed = 0.1f, Logarithmic = true)]
    public float MaxLoadDistance = 500f;

    public override void Deserialize(JsonElement j, JsonSerializerOptions ser)
    {
        base.Deserialize(j, ser);
        _disabledModuleOIDs = null;
        _expansionEnabledStates = null;
        _categoryEnabledStates = null;
        _suppressedPrePullHintOIDs = null;
    }

    public bool IsModuleEnabled(uint primaryActorOID) => !DisabledModuleOIDSet().Contains(primaryActorOID);

    public bool IncludeInSupportedFightControls(BossModuleRegistry.Info info)
        => info.Maturity != BossModuleInfo.Maturity.Dummy || MinMaturity == BossModuleInfo.Maturity.Dummy;

    public void SetModuleEnabled(uint primaryActorOID, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var disabled = set.Contains(primaryActorOID);
        if (enabled == !disabled)
        {
            return;
        }

        if (enabled)
        {
            set.Remove(primaryActorOID);
        }
        else
        {
            set.Add(primaryActorOID);
        }

        PersistDisabledModuleOIDs(set);
        Modified.Fire();
    }

    public void SetModulesEnabled(List<uint> primaryActorOIDs, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        var count = primaryActorOIDs.Count;
        for (var i = 0; i < count; ++i)
        {
            changed |= enabled ? set.Remove(primaryActorOIDs[i]) : set.Add(primaryActorOIDs[i]);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    public (bool anyEnabled, bool allEnabled) ModulesEnabledState(List<uint> primaryActorOIDs)
    {
        var set = DisabledModuleOIDSet();
        var anyEnabled = false;
        var allEnabled = true;
        var count = primaryActorOIDs.Count;
        for (var i = 0; i < count; ++i)
        {
            var enabled = !set.Contains(primaryActorOIDs[i]);
            anyEnabled |= enabled;
            allEnabled &= enabled;
        }
        return (anyEnabled, count > 0 && allEnabled);
    }

    public void SetExpansionEnabled(BossModuleInfo.Expansion expansion, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (info.Expansion != expansion || !IncludeInSupportedFightControls(info))
            {
                continue;
            }
            changed |= enabled ? set.Remove(info.PrimaryActorOID) : set.Add(info.PrimaryActorOID);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    public void SetCategoryEnabled(BossModuleInfo.Category category, bool enabled)
    {
        var set = DisabledModuleOIDSet();
        var changed = false;
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (info.Category != category || !IncludeInSupportedFightControls(info))
            {
                continue;
            }
            changed |= enabled ? set.Remove(info.PrimaryActorOID) : set.Add(info.PrimaryActorOID);
        }

        if (changed)
        {
            PersistDisabledModuleOIDs(set);
            Modified.Fire();
        }
    }

    [JsonIgnore] internal (bool anyEnabled, bool allEnabled)[]? _expansionEnabledStates;
    [JsonIgnore] internal (bool anyEnabled, bool allEnabled)[]? _categoryEnabledStates;
    [JsonIgnore] internal bool _cachedIncludeDummy;

    private void EnsureEnabledStateCaches()
    {
        var includeDummy = MinMaturity == BossModuleInfo.Maturity.Dummy;
        if (_expansionEnabledStates != null && _categoryEnabledStates != null && _cachedIncludeDummy == includeDummy)
        {
            return;
        }
        _cachedIncludeDummy = includeDummy;

        const int expCount = (int)BossModuleInfo.Expansion.Count;
        const int catCount = (int)BossModuleInfo.Category.Count;
        var expStates = new (bool anyEnabled, bool allEnabled)[expCount];
        var catStates = new (bool anyEnabled, bool allEnabled)[catCount];
        Span<bool> expAny = stackalloc bool[expCount];
        Span<bool> catAny = stackalloc bool[catCount];
        for (var i = 0; i < expCount; ++i)
        {
            expStates[i] = (false, true);
        }
        for (var i = 0; i < catCount; ++i)
        {
            catStates[i] = (false, true);
        }

        var set = DisabledModuleOIDSet();
        foreach (var info in BossModuleRegistry.RegisteredModules.Values)
        {
            if (!IncludeInSupportedFightControls(info))
            {
                continue;
            }
            var enabled = !set.Contains(info.PrimaryActorOID);
            var ei = (int)info.Expansion;
            if ((uint)ei < (uint)expCount)
            {
                expAny[ei] = true;
                expStates[ei].anyEnabled |= enabled;
                expStates[ei].allEnabled &= enabled;
            }
            var ci = (int)info.Category;
            if ((uint)ci < (uint)catCount)
            {
                catAny[ci] = true;
                catStates[ci].anyEnabled |= enabled;
                catStates[ci].allEnabled &= enabled;
            }
        }

        for (var i = 0; i < expCount; ++i)
        {
            if (!expAny[i])
            {
                expStates[i].allEnabled = false;
            }
        }
        for (var i = 0; i < catCount; ++i)
        {
            if (!catAny[i])
            {
                catStates[i].allEnabled = false;
            }
        }

        _expansionEnabledStates = expStates;
        _categoryEnabledStates = catStates;
    }

    public (bool anyEnabled, bool allEnabled) ExpansionEnabledState(BossModuleInfo.Expansion expansion)
    {
        EnsureEnabledStateCaches();
        var states = _expansionEnabledStates!;
        var idx = (int)expansion;
        return (uint)idx < (uint)states.Length ? states[idx] : default;
    }

    public (bool anyEnabled, bool allEnabled) CategoryEnabledState(BossModuleInfo.Category category)
    {
        EnsureEnabledStateCaches();
        var states = _categoryEnabledStates!;
        var idx = (int)category;
        return (uint)idx < (uint)states.Length ? states[idx] : default;
    }

    private HashSet<uint> DisabledModuleOIDSet()
    {
        if (_disabledModuleOIDs != null)
        {
            return _disabledModuleOIDs;
        }

        var len = DisabledModuleOIDs.Length;
        var set = new HashSet<uint>(len);
        for (var i = 0; i < len; ++i)
        {
            set.Add(DisabledModuleOIDs[i]);
        }
        return _disabledModuleOIDs = set;
    }

    private void PersistDisabledModuleOIDs(HashSet<uint> set)
    {
        var persisted = new uint[set.Count];
        set.CopyTo(persisted);
        Array.Sort(persisted);
        DisabledModuleOIDs = persisted;
        _expansionEnabledStates = null;
        _categoryEnabledStates = null;
    }

    public bool ShowPrePullHintsFor(uint primaryActorOID) => !SuppressedPrePullHintOIDSet().Contains(primaryActorOID);

    public void SetShowPrePullHintsFor(uint primaryActorOID, bool show)
    {
        var set = SuppressedPrePullHintOIDSet();
        var suppressed = set.Contains(primaryActorOID);
        if (show == !suppressed)
        {
            return;
        }

        if (show)
        {
            set.Remove(primaryActorOID);
        }
        else
        {
            set.Add(primaryActorOID);
        }

        var persisted = new uint[set.Count];
        set.CopyTo(persisted);
        Array.Sort(persisted);
        SuppressedPrePullHintOIDs = persisted;
        Modified.Fire();
    }

    private HashSet<uint> SuppressedPrePullHintOIDSet()
    {
        if (_suppressedPrePullHintOIDs != null)
        {
            return _suppressedPrePullHintOIDs;
        }

        var len = SuppressedPrePullHintOIDs.Length;
        var set = new HashSet<uint>(len);
        for (var i = 0; i < len; ++i)
        {
            set.Add(SuppressedPrePullHintOIDs[i]);
        }
        return _suppressedPrePullHintOIDs = set;
    }
}
