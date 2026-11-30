using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using MacroOrganizer.Core;

namespace MacroOrganizer.Windows;

public class MacroManagerWindow(Plugin plugin)
    : Window("Macro Manager##124", ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse), IDisposable
{
    public void Dispose()
    {
        // nothing to dispose yet.
    }

    public override void Draw()
    {
        HotbarFixer hbFixer = new(90,91);
        hbFixer.RecordOccupiedSlots();
        ImGui.Text("Target macro found at the following:");
        foreach (var slot in hbFixer._hotbarSlotsOccupiedByTarget)
        {
            ImGui.Text($"Hotbar: Classjob {slot.Item1}, Bar {slot.Item2}, Slot {slot.Item3}");
        }
        foreach (var slot in hbFixer._quickslotSlotsOccupiedByTarget)
        {
            ImGui.Text($"Quickslot: Panel {slot.Item1}, Index {slot.Item2}");
        }
        ImGui.Text("Destination macro found at the following:");
        foreach (var slot in hbFixer._hotbarSlotsOccupiedByDestination)
        {
            ImGui.Text($"Hotbar: Classjob {slot.Item1}, Bar {slot.Item2}, Slot {slot.Item3}");
        }
        foreach (var slot in hbFixer._quickslotSlotsOccupiedByDestination)
        {
            ImGui.Text($"Quickslot: Panel {slot.Item1}, Index {slot.Item2}");
        }
        hbFixer.ResolveIdChanges();
    }
    
    private readonly Plugin plugin = plugin;
}
