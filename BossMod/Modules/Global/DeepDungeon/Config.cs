using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Lumina.Excel.Sheets;

namespace BossMod.Global.DeepDungeon;

[ConfigDisplay(Name = "Auto-DeepDungeon (Experimental)", Parent = typeof(ModuleConfig))]
public sealed class AutoDDConfig : ConfigNode
{
    public enum ClearBehavior
    {
        [PropertyDisplay("자동 대상 지정 안 함")]
        None,
        [PropertyDisplay("통로가 열리면 중지")]
        Passage,
        [PropertyDisplay("레벨 상한 전에는 모든 적을 대상으로 지정하고, 상한 달성 후에는 통로가 열리면 중지")]
        Leveling,
        [PropertyDisplay("모든 적을 대상으로 지정")]
        All,
    }

    [PropertyDisplay("모듈 활성화", tooltip: "경고: 이 기능은 실험 단계이며 버그나 예상하지 못한 동작이 발생할 수 있습니다.\n현재 상태에서 기능을 사용하려면 '임무 완전 자동화' 탭에서 '개발 중' 완성도 모듈을 활성화해야 합니다.")]
    public bool Enable = true;

    [PropertyDisplay("미니맵 활성화")]
    public bool EnableMinimap = true;

    [PropertyDisplay("미니맵 크기")]
    [PropertySlider(min: 0.2f, max: 3, Speed = 0.05f)]
    public float MinimapScale = 1.0f;

    [PropertyDisplay("함정 회피 시도", tooltip: "PalacePal 데이터를 기반으로 알려진 함정 위치를 피합니다. 데이터가 BMR에 포함되어 있어 PalacePal 설치는 필요하지 않습니다. (시야의 향로로 드러난 함정은 이 설정과 관계없이 항상 피합니다.)")]
    public bool TrapHints = true;
    [PropertyDisplay("전송의 비석으로 자동 이동")]
    public bool AutoPassage = true;

    [PropertyDisplay("적 자동 대상 지정 방식")]
    public ClearBehavior AutoClear = ClearBehavior.Leveling;

    [PropertyDisplay("이동을 멈추기 전까지 끌어올 최대 적 수 (0 = 전투 중 이동 안 함)")]
    [PropertySlider(0, 15)]
    public int MaxPull = 0;
    [PropertyDisplay("지형을 이용해 공격의 시야 차단 시도")]
    public bool AutoLOS = false;

    [PropertyDisplay("보물상자로 자동 이동")]
    public bool AutoMoveTreasure = true;
    [PropertyDisplay("전송의 비석보다 보물상자 열기를 우선")]
    public bool OpenChestsFirst = false;
    [PropertyDisplay("금 보물상자 열기")]
    public bool GoldCoffer = true;
    [PropertyDisplay("은 보물상자 열기")]
    public bool SilverCoffer = true;
    [PropertyDisplay("동 보물상자 열기")]
    public bool BronzeCoffer = true;

    [PropertyDisplay("다음 층으로 이동하기 전에 모든 방 탐색")]
    public bool FullClear = false;

    public BitMask AutoPoms;
    public BitMask AutoMagicite;
    public BitMask AutoDemiclone;

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        foreach (var _ in tree.Node("Automatic pomander usage"))
        {
            ImGui.TextWrapped("금 상자에서 소지 한도를 초과하는 마기트가 나오면 강조 표시된 마기트를 사용합니다.");
            ImGui.TextWrapped("파티에서는 이 기능을 사용할 수 없습니다.");

            for (var i = 1; i < (int)PomanderID.Count; ++i)
            {
                using (ImRaii.PushId($"pom{i}"))
                {
                    var row = Service.LuminaRow<DeepDungeonItem>((uint)i)!.Value;
                    var wrap = Service.Texture.GetFromGameIcon(row.Icon).GetWrapOrEmpty();
                    var scale = new Vector2(32, 32) * ImGuiHelpers.GlobalScale;
                    ImGui.Image(wrap.Handle, scale, new Vector2(0, 0), tintCol: AutoPoms[i] ? new(1, 1, 1, 1) : new(1, 1, 1, 0.4f));
                    if (ImGui.IsItemClicked())
                    {
                        AutoPoms.Toggle(i);
                        Modified.Fire();
                    }
                    if (ImGui.IsItemHovered())
                    {
                        ImGui.SetTooltip(row.Name.ToString());
                    }

                    if (i % 8 > 0)
                    {
                        ImGui.SameLine();
                    }
                }
            }

            ImGui.Text(""); // undo last sameline
        }
    }
}

