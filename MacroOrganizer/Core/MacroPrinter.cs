using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace MacroOrganizer.Core;

public unsafe class MacroPrinter
{
    private RaptureMacroModule* macroModule;
    
    public string? GetMacroName(uint macroSet, uint macroIndex)
    {
        if (macroSet > 1)
            return null;
        if (macroIndex > 99)
            return null;
        
        macroModule = RaptureMacroModule.Instance();
        if (macroModule == null)
            return null;
        
        RaptureMacroModule.Macro* macro = macroModule->GetMacro(set: macroSet, index: macroIndex);
        if (macro == null)
            return null;

        return macro->Name.ToString();
    }
}
