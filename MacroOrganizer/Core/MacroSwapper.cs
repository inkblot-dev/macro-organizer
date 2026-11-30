using System;
using Dalamud.Bindings.ImGui;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace MacroOrganizer.Core;

/// <summary>
/// Utility for swapping macros in the macro list.
/// </summary>
public unsafe class MacroSwapper (uint targetId, uint destinationId) : IDisposable
{
    /// <summary>
    /// Macro mananger instance reference.
    /// </summary>
    private readonly RaptureMacroModule* mm = RaptureMacroModule.Instance();

    private bool _hasRecorded = false;
    private RaptureMacroModule.Macro _destinationCopy;
    private RaptureMacroModule.Macro _targetCopy;

    public void Dispose()
    {
        // Dispose logic here
    }

    /// <summary>
    /// Records the macro struct of the target and destination macros.
    /// </summary>
    public void RecordMacros()
    {
        _targetCopy = GetMacroById(targetId);
        _destinationCopy = GetMacroById(destinationId);
        _hasRecorded = true;
    }

    /// <summary>
    /// Returns the macro struct of the macro with the given ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>The dereferenced struct of the macro at that ID.</returns>
    public RaptureMacroModule.Macro GetMacroById(uint id)
    {
        if (id > 199)
            return new(); // invalid macro id, return empty macro info (i think? this needs tested)
        
        _targetCopy = *(mm->GetMacro(set: targetId / 100, index: targetId % 100));
        return _targetCopy;
    }
    
    /// <summary>
    /// Swaps the target and destination macros in the macro list.
    /// </summary>
    /// <remarks>
    /// A copy has to have been recorded first.
    /// </remarks>
    public void SwapTargetAndDestination()
    {
        if (!_hasRecorded)
            return; // safety mechanism. ill make this more verbose later.
        
        // Swap the target and destination macros in the macro list.
        RaptureMacroModule.Macro* targetMacro = mm->GetMacro(set: targetId / 100, index: targetId % 100);
        *targetMacro = _destinationCopy;
        RaptureMacroModule.Macro* destinationMacro = mm->GetMacro(set: destinationId / 100, index: destinationId % 100);
        *destinationMacro = _targetCopy;
    }
}
