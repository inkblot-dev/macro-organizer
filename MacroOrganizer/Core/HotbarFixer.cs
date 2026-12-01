using System;
using System.Collections.Generic;
using System.Linq;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace MacroOrganizer.Core;

/// <summary>
/// Helper for locating macros on hotbars and quickslots, and swapping them.
/// </summary>
/// <param name="targetId">The ID of the macro intended to be moved.</param>
/// <param name="destinationId">The ID of the macro slot intended to be swapped with the target macro.</param>
public unsafe class HotbarFixer(uint targetId, uint destinationId) : IDisposable
{
    private readonly uint destinationId = destinationId; // "

    private readonly RaptureHotbarModule* hm = RaptureHotbarModule.Instance();
    private readonly QuickPanelModule* qpm = QuickPanelModule.Instance();
    private readonly uint targetId = targetId; // we could pass the whole macro, but realistically we only need the ID.

    /// <remarks>(classjob, bar, slot)</remarks>
    public List<(int, int, int)> _hotbarSlotsOccupiedByDestination = new(); // "

    /// <remarks>(classjob, bar, slot)</remarks>
    public List<(int, int, int)>
        _hotbarSlotsOccupiedByTarget =
            new(); // there is a struct for hotbar slots, but memory can change. to be safe, we will save it as <classjob, bar, slot> pairs.

    /// <remarks>(panel, index)</remarks>
    public List<(int, int)> _quickslotSlotsOccupiedByDestination = new(); // "

    /// <remarks>(panel, index)</remarks>
    public List<(int, int)>
        _quickslotSlotsOccupiedByTarget =
            new(); // quickslots don't have a struct, but they are still separated by panels. we will save it as <panel, index> pairs.

    public void Dispose()
    {
        // Dispose logic here
    }

    /// <summary>
    /// Orchestrator function to record where the target macros are.
    /// </summary>
    public void RecordOccupiedSlots()
    {
        SearchHotbarsForMacroIds((targetId, destinationId));
        SearchQuickslotsForMacroIds((targetId, destinationId));
    }

    /// <summary>
    /// Orchestrator function to swap the references to each macro as recorded in RecordOccupiedSlots().
    /// This only affects hotbars and quickslots; this function does not swap macros in the macro list.
    /// </summary>
    public void ResolveIdChanges()
    {
        ResolveIdChangesOnHotbars();
        ResolveIdChangesOnQuickslots();
        hm->ReloadAllMacroSlots();
    }

    private void ResolveIdChangesOnHotbars()
    {
        // target -> destination, first
        foreach (var slot in _hotbarSlotsOccupiedByTarget)
        {
            ref var hotbarSlot = ref hm->SavedHotbars[slot.Item1].Hotbars[slot.Item2].Slots[slot.Item3];
            hotbarSlot.CommandId = destinationId;
        }

        // destination -> target, second
        foreach (var slot in _hotbarSlotsOccupiedByDestination)
        {
            ref var hotbarSlot = ref hm->SavedHotbars[slot.Item1].Hotbars[slot.Item2].Slots[slot.Item3];
            hotbarSlot.CommandId = targetId;
        }
    }

    private void ResolveIdChangesOnQuickslots()
    {
        // target -> destination, first
        foreach (var slot in _quickslotSlotsOccupiedByTarget)
        {
            ref var quickslotSlot = ref qpm->Panel0CommandIds[slot.Item2];
            quickslotSlot = destinationId;
        }

        // destination -> target, second
        foreach (var slot in _quickslotSlotsOccupiedByDestination)
        {
            ref var quickslotSlot = ref qpm->Panel0CommandIds[slot.Item2];
            quickslotSlot = targetId;
        }
    }

    private void SearchHotbarsForMacroIds((uint, uint) macroIds)
    {
        for (int classjob = 0; classjob < hm->SavedHotbars.Length; classjob++)
        {
            for (int bar = 0; bar < hm->SavedHotbars[classjob].Hotbars.Length; bar++)
            {
                for (int slot = 0; slot < hm->SavedHotbars[classjob].Hotbars[bar].Slots.Length; slot++)
                {
                    var hotbarSlot = hm->SavedHotbars[classjob].Hotbars[bar].Slots[slot];
                    if (hotbarSlot.CommandType != RaptureHotbarModule.HotbarSlotType.Macro)
                        continue;
                    if (hotbarSlot.CommandId == macroIds.Item1)
                        _hotbarSlotsOccupiedByTarget.Add((classjob, bar, slot));
                    if (hotbarSlot.CommandId == macroIds.Item2)
                        _hotbarSlotsOccupiedByDestination.Add((classjob, bar, slot));
                }
            }
        }
    }

    private void SearchQuickslotsForMacroIds((uint, uint) macroIds)
    {
        // quickslots are hilariously annoying, since each panel is its own set of parallel arrays.
        // as such, we will need to iterate through each panel manually instead of looping each panel.
        // seriously SE is it so hard to make this iterable?

        // panel 0
        for (int i = 0; i < 25; i++)
        {
            if (qpm->Panel0CommandTypes[i] != RaptureHotbarModule.HotbarSlotType.Macro)
                continue;
            if (qpm->Panel0CommandIds[i] == macroIds.Item1)
                _quickslotSlotsOccupiedByTarget.Add((0, i));
            if (qpm->Panel0CommandIds[i] == macroIds.Item2)
                _quickslotSlotsOccupiedByDestination.Add((0, i));
        }

        // panel 1
        for (int i = 0; i < 25; i++)
        {
            if (qpm->Panel1CommandTypes[i] != RaptureHotbarModule.HotbarSlotType.Macro)
                continue;
            if (qpm->Panel1CommandIds[i] == macroIds.Item1)
                _quickslotSlotsOccupiedByTarget.Add((1, i));
            if (qpm->Panel1CommandIds[i] == macroIds.Item2)
                _quickslotSlotsOccupiedByDestination.Add((1, i));
        }

        // panel 2
        for (int i = 0; i < 25; i++)
        {
            if (qpm->Panel2CommandTypes[i] != RaptureHotbarModule.HotbarSlotType.Macro)
                continue;
            if (qpm->Panel2CommandIds[i] == macroIds.Item1)
                _quickslotSlotsOccupiedByTarget.Add((2, i));
            if (qpm->Panel2CommandIds[i] == macroIds.Item2)
                _quickslotSlotsOccupiedByDestination.Add((2, i));
        }

        // panel 3
        for (int i = 0; i < 25; i++)
        {
            if (qpm->Panel3CommandTypes[i] != RaptureHotbarModule.HotbarSlotType.Macro)
                continue;
            if (qpm->Panel3CommandIds[i] == macroIds.Item1)
                _quickslotSlotsOccupiedByTarget.Add((3, i));
            if (qpm->Panel3CommandIds[i] == macroIds.Item2)
                _quickslotSlotsOccupiedByDestination.Add((3, i));
        }
    }
}
