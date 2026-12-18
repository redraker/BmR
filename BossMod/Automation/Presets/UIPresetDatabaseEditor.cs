using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace BossMod.Autorotation;

// note: the editor assumes it's the only thing that modifies the database instance; having multiple editors or editing database externally will break things
public sealed class UIPresetDatabaseEditor(PresetDatabase presets, PlanDatabase plans)
{
    private readonly PresetDatabase PresetDB = presets;

    private int _selectedPresetIndex = -1;
    private bool _selectedPresetDefault;
    private int _pendingSelectPresetIndex = -1; // if >= 0, we want to select different preset, but current one has modifications
    private bool _pendingSelectPresetDefault;
    private Type? _selectedModuleType; // we want module selection to be persistent when changing presets
    private UIPresetEditor? _selectedPreset;

    private bool HaveUnsavedModifications => _selectedPreset?.Modified ?? false;

    public void Draw()
    {
        if (_pendingSelectPresetIndex >= 0)
        {
            DrawPendingSwitch();
        }

        DrawPresetSelector();
        if (_selectedPreset != null)
        {
            _selectedPreset.Draw();
            _selectedModuleType = _selectedPreset.SelectedModuleType ?? _selectedModuleType;
        }
        else
        {
            ImGui.TextUnformatted("편집할 프리셋을 선택하거나 새 프리셋을 만드세요.");
        }
    }

    private void DrawPendingSwitch()
    {
        if (_pendingSelectPresetIndex < 0)
        {
            return;
        }

        if (!HaveUnsavedModifications)
        {
            CompleteChangeCurrentPreset();
            return;
        }

        ImGui.OpenPopup("저장하지 않은 변경 사항"); // TODO: why do i have to do it every frame???
        var modalOpen = true;
        using var modal = ImRaii.PopupModal("저장하지 않은 변경 사항", ref modalOpen, ImGuiWindowFlags.AlwaysAutoResize);
        if (!modal)
        {
            return;
        }

        ImGui.TextUnformatted($"현재 열린 프리셋 {_selectedPreset?.Preset.Name}에 저장하지 않은 변경 사항이 있습니다.");
        ImGui.TextUnformatted("새 프리셋을 선택하려면 변경 사항을 저장하거나 버려야 합니다.");
        ImGui.TextUnformatted("어떻게 하시겠습니까?");
        if (DrawSaveCurrentPresetButton())
        {
            SaveCurrentPreset();
            CompleteChangeCurrentPreset();
        }
        ImGui.SameLine();
        if (UIMisc.Button("사본으로 저장", _selectedPresetIndex < 0, "새 프리셋은 사본으로 저장할 수 없습니다."))
        {
            SaveCurrentPresetAsCopy();
            CompleteChangeCurrentPreset();
        }
        ImGui.SameLine();
        if (UIMisc.M3Button("버리기"))
        {
            CompleteChangeCurrentPreset();
        }
        ImGui.SameLine();
        if (UIMisc.M3Button("취소") || !modalOpen)
        {
            _pendingSelectPresetIndex = -1;
        }
        if (_pendingSelectPresetIndex < 0)
        {
            ImGui.CloseCurrentPopup();
        }
    }

    private void DrawPresetSelector()
    {
        UIMisc.HelpMarker("""
            To start using autorotation, create a *preset*.
            Preset configures rotation *modules* and their *strategies*.
            Module is a piece of code that evaluates game state and fills prioritized list of candidate actions.
            The autorotation framework selects the highest priority action from the list to execute on next opportunity.
            Each module can be further configured by a set of *strategies*, which customize different aspects of its behaviour.
            For example, you might want to create a 'single target' and 'aoe' presets, which would use the same modules, but would configure their strategies differently.
            You could optionally assign keyboard modifiers to each strategy value; such value would only be applied if modifier is held.
            This allows you, for example, to set up preset so that it delays 2-minute burst if shift is held.
            """);
        ImGui.SameLine();

        var selectedPresetList = _selectedPresetDefault ? PresetDB.DefaultPresets : PresetDB.UserPresets;
        if (_selectedPresetIndex >= selectedPresetList.Count)
        {
            _selectedPresetIndex = -1;
            _selectedPreset = null;
        }

        using (var combo = M3Widgets.BeginCombo("##preset_select", _selectedPreset == null ? "" : _selectedPresetIndex < 0 ? "<new>" : selectedPresetList[_selectedPresetIndex].Name, 200 * Dalamud.Interface.Utility.ImGuiHelpers.GlobalScale))
        {
            if (combo.IsOpen)
            {
                DrawPresetListElements(true);
                DrawPresetListElements(false);
            }
        }

        ImGui.SameLine();
        ImGui.TextUnformatted("Preset");

        ImGui.SameLine();
        if (DrawSaveCurrentPresetButton())
        {
            SaveCurrentPreset();
        }

        ImGui.SameLine();
        if (UIMisc.Button("사본으로 저장", _selectedPresetIndex < 0, "새 프리셋은 사본으로 저장할 수 없습니다."))
        {
            SaveCurrentPresetAsCopy();
        }

        ImGui.SameLine();
        if (UIMisc.Button("되돌리기", 0, (!HaveUnsavedModifications, "현재 프리셋에 변경 사항이 없습니다."), (_selectedPresetIndex < 0, "선택한 프리셋이 없습니다.")))
        {
            RevertCurrentPreset();
        }

        ImGui.SameLine();
        if (UIMisc.Button("새로 만들기", HaveUnsavedModifications, "현재 프리셋이 수정되었습니다. 변경 사항을 저장하거나 취소하세요."))
        {
            CreateNewPreset(-1, false);
        }

        ImGui.SameLine();
        if (UIMisc.Button("복사", 0, (HaveUnsavedModifications, "현재 프리셋이 수정되었습니다. 변경 사항을 저장하거나 취소하세요."), (_selectedPresetIndex < 0, "선택한 프리셋이 없습니다.")))
        {
            CreateNewPreset(_selectedPresetIndex, _selectedPresetDefault);
        }

        ImGui.SameLine();
        if (UIMisc.Button("삭제", 0, (_selectedPresetDefault, "기본 프리셋은 삭제할 수 없습니다."), (!ImGui.GetIO().KeyShift, "삭제하려면 Shift 키를 누르세요."), (_selectedPresetIndex < 0, "선택한 프리셋이 없습니다.")))
        {
            DeleteCurrentPreset();
        }

        ImGui.SameLine();
        if (UIMisc.Button("내보내기", _selectedPreset == null, "선택한 프리셋이 없습니다."))
        {
            ExportToClipboard();
        }

        ImGui.SameLine();
        if (UIMisc.Button("가져오기", HaveUnsavedModifications, "현재 프리셋이 수정되었습니다. 변경 사항을 저장하거나 취소하세요."))
        {
            ImportNewPresetFromClipboard();
        }
    }

    private void DrawPresetListElements(bool defaultPresets)
    {
        var presets = defaultPresets ? PresetDB.DefaultPresets : PresetDB.UserPresets;
        for (var i = 0; i < presets.Count; ++i)
        {
            var preset = presets[i];
            if (ImGui.Selectable(preset.Name, _selectedPresetDefault == defaultPresets && _selectedPresetIndex == i))
            {
                _pendingSelectPresetIndex = i;
                _pendingSelectPresetDefault = defaultPresets;
            }

            if (!defaultPresets && ImGui.IsItemActive() && !ImGui.IsItemHovered())
            {
                var j = ImGui.GetMouseDragDelta().Y < 0 ? i - 1 : i + 1;
                if (j >= 0 && j < presets.Count)
                {
                    (presets[i], presets[j]) = (presets[j], presets[i]);
                    if (_selectedPresetIndex == i && _selectedPresetDefault == defaultPresets)
                    {
                        _selectedPresetIndex = j;
                    }
                    else if (_selectedPresetIndex == j && _selectedPresetDefault == defaultPresets)
                    {
                        _selectedPresetIndex = i;
                    }

                    PresetDB.Modify(-1, null);
                    ImGui.ResetMouseDragDelta();
                }
            }
        }
    }

    private bool DrawSaveCurrentPresetButton() => UIMisc.Button("저장", 0, (!HaveUnsavedModifications, "현재 프리셋에 변경 사항이 없습니다."), (_selectedPreset?.NameConflict ?? false, "프리셋 이름이 비어 있거나 기존 프리셋과 중복됩니다."));

    private void RevertCurrentPreset() => _selectedPreset = new(PresetDB, _selectedPresetIndex, _selectedPresetDefault, _selectedModuleType);

    private void SaveCurrentPreset()
    {
        if (!_selectedPresetDefault && _selectedPreset != null && _selectedPreset.Modified && !_selectedPreset.NameConflict)
        {
            PresetDB.Modify(_selectedPresetIndex, _selectedPreset.Preset);
            if (_selectedPresetIndex < 0)
            {
                _selectedPresetIndex = PresetDB.UserPresets.Count - 1;
            }

            RevertCurrentPreset();
        }
        else
        {
            Service.Log($"[PD] Save called when current preset #{_selectedPresetIndex} (default={_selectedPresetDefault}) is not modified or has bad name '{_selectedPreset?.Preset.Name}'");
        }
    }

    private void SaveCurrentPresetAsCopy()
    {
        if (_selectedPresetIndex >= 0 && _selectedPreset != null)
        {
            _selectedPreset.DetachFromSource();
            _selectedPreset.MakeNameUnique();
            _selectedPresetIndex = PresetDB.UserPresets.Count;
            _selectedPresetDefault = false;
            PresetDB.Modify(-1, _selectedPreset.Preset);
            RevertCurrentPreset();
        }
        else
        {
            Service.Log($"[PD] Save-as called when no preset is selected");
        }
    }

    private void CreateNewPreset(int referenceIndex, bool referenceDefault)
    {
        _selectedPresetIndex = -1;
        _selectedPresetDefault = false;
        _selectedPreset = new(PresetDB, referenceIndex, referenceDefault, _selectedModuleType);
        _selectedPreset.DetachFromSource();
        _selectedPreset.MakeNameUnique();
    }

    private void DeleteCurrentPreset()
    {
        if (!_selectedPresetDefault && _selectedPresetIndex >= 0)
        {
            PresetDB.Modify(_selectedPresetIndex, null);
            _selectedPresetIndex = -1;
            _selectedPreset = null;
        }
        else
        {
            Service.Log($"[PD] Delete called default or no preset is selected (index={_selectedPresetIndex}, default={_selectedPresetDefault})");
        }
    }

    private void CompleteChangeCurrentPreset()
    {
        _selectedPresetIndex = _pendingSelectPresetIndex;
        _selectedPresetDefault = _pendingSelectPresetDefault;
        _pendingSelectPresetIndex = -1;
        _pendingSelectPresetDefault = false;
        RevertCurrentPreset();
    }

    private void ExportToClipboard()
    {
        if (_selectedPreset != null)
        {
            ImGui.SetClipboardText(JsonSerializer.Serialize(_selectedPreset.Preset, Serialization.BuildSerializationOptions()));
        }
        else
        {
            Service.Log($"[PD] Export called no preset is selected");
        }
    }

    private void ImportNewPresetFromClipboard()
    {
        try
        {
            var finfo = new FileInfo("<import from clipboard>");
            var text = ImGui.GetClipboardText() ?? "";
            if (PlanShare.LooksLikePlan(text))
            {
                var plan = PlanShare.Decode(text, out var error);
                Service.Notifications.AddNotification(new()
                {
                    Content = plan != null ? $"Imported plan '{plan.Name}' for L{plan.Level} {plan.Class}" : error
                });
                if (plan != null)
                {
                    plans.ModifyPlan(null, plan);
                }
                return;
            }

            var json = JsonNode.Parse(text);

            // handle case where someone has posted the entire raw json for whatever reason
            if (json?.AsObject()?.TryGetPropertyValue("payload", out var obj) == true)
            {
                json = obj;
            }

            json = new JsonArray(json);

            foreach (var conv in PlanPresetConverter.PresetSchema.Converters)
            {
                json = conv(json, 0, finfo);
            }

            var preset = JsonSerializer.Deserialize<Preset>(json.AsArray()[0], Serialization.BuildSerializationOptions())!;
            _selectedPresetIndex = -1;
            _selectedPresetDefault = false;
            _selectedPreset = new(PresetDB, preset, _selectedModuleType);
        }
        catch (Exception ex)
        {
            Service.Logger.Warning(ex, $"Failed to parse preset");
            Service.Notifications.AddNotification(new()
            {
                Title = "프리셋 가져오기 오류",
                Content = ex.Message,
                Type = Dalamud.Interface.ImGuiNotification.NotificationType.Warning
            });
        }
    }
}
