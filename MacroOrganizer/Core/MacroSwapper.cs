using System;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace MacroOrganizer.Core;

/// <summary>
///     Utility for swapping macros in the macro list.
/// </summary>
public unsafe class MacroSwapper(uint targId, uint destId) : IDisposable
{
    /// <summary>
    ///     Macro manager instance reference.
    /// </summary>
    private readonly RaptureMacroModule* mm = RaptureMacroModule.Instance();

    public void Dispose() { }

    /// <summary>
    ///     Swaps the target and destination macros in the macro list.
    /// </summary>
    public void SwapTargetAndDestination()
    {
        var dest = mm->GetMacro(destId / 100, destId % 100);
        var targ = mm->GetMacro(targId / 100, targId % 100);

        // Record the destination macro.
        var stash = stackalloc RaptureMacroModule.Macro[1];
        stash->Copy(dest);

        // Copy the target macro to the destination slot.
        dest->Copy(targ);

        // Copy the stashed destination macro to the target slot.
        targ->Copy(stash);

        // Release the string buffers in the stash.
        stash->Clear();

        mm->SetSavePendingFlag(true, 0);
        mm->SetSavePendingFlag(true, 1);
        mm->IsSavePending = true;
    }
}
