using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using System.IO;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using MacroOrganizer.Windows;

namespace MacroOrganizer;

public sealed class Plugin : IDalamudPlugin
{
    private const string MainCommandName = "/mo";
    private const string SwapCommandName = "/moswap";

    public readonly WindowSystem WindowSystem = new("MacroOrganizer");

    public Plugin()
    {
        // Grab our config settings when this class is instantiated. Null-safe.
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        ConfigWindow = new ConfigWindow(this);
        MacroManagerWindow = new MacroManagerWindow(plugin: this);
        
        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MacroManagerWindow);

        CommandManager.AddHandler(SwapCommandName, new CommandInfo(OnSwapCommand)
        {
            HelpMessage = "Swap the target and destination macros."
        });

        // Tell the UI system that we want our windows to be drawn through the window system
        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;

        // This adds a button to the plugin installer entry of this plugin which allows
        // toggling the display status of the configuration ui
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;

        // Adds another button doing the same but for the main ui of the plugin
        PluginInterface.UiBuilder.OpenMainUi += ToggleMacroManagerUi;

        // Add a simple message to the log with level set to information
        // Use /xllog to open the log window in-game
        // Example Output: 00:57:54.959 | INF | [SamplePlugin] ===A cool log message from Sample Plugin===
        Log.Information($"===A cool log message from {PluginInterface.Manifest.Name}===");
    }

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    public Configuration Configuration { get; init; }
    private ConfigWindow ConfigWindow { get; init; }
    private MacroManagerWindow MacroManagerWindow { get; init; }

    public void Dispose()
    {
        // Unregister all actions to not leak anything during disposal of plugin
        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMacroManagerUi;
        
        WindowSystem.RemoveAllWindows();
        
        // When the plugin stops, dispose all windows.
        ConfigWindow.Dispose();
        MacroManagerWindow.Dispose();
        
        // Also remove the command handler.
        CommandManager.RemoveHandler(SwapCommandName);
    }

    private void OnSwapCommand(string command, string args)
    {
        // In response to the slash command, toggle the display status of our main ui
        Log.Information($"==={PluginInterface.Manifest.Name}: Swap triggered.===");
        
        // Parse arguments for target and destination macro IDs.
        string[] argList = args.Split(' ');
        if (argList.Length != 2)
        {
            Log.Error($"==={PluginInterface.Manifest.Name}: Invalid number of arguments. Expected 2, got {argList.Length}.===");
            return;
        }
        uint tId, dId;
        if (!uint.TryParse(argList[0], out tId) || !uint.TryParse(argList[1], out dId))
        {
            Log.Error($"==={PluginInterface.Manifest.Name}: Invalid argument format. Expected two unsigned integers.===");
            return;
        }
        
        // Instantiate our helpers.
        // Core.HotbarFixer hbfixer = new(tId, dId); // Made redundant by MacroSwapper refactor.
        Core.MacroSwapper mswapper = new(tId, dId);
        
        // Prep the swap.
        // hbfixer.RecordOccupiedSlots(); // Made redundant by MacroSwapper refactor.
        
        // Swap.
        mswapper.SwapTargetAndDestination();
        //hbfixer.ResolveIdChanges(); //Made redundant by MacroSwapper refactor.
        
        Log.Information($"==={PluginInterface.Manifest.Name}: Swap completed.===");

        // Clean things up visually.
        unsafe
        {
            RaptureHotbarModule.Instance()->ReloadAllMacroSlots();
            var amm = (AgentMacro*) AgentModule.Instance()->GetAgentByInternalId(AgentId.Macro);
            amm->OpenMacro(tId / 100, tId % 100);
            amm->OpenMacro(dId / 100, dId % 100);
            // One day, we need to reload quickslots too (but there's no signature for that rn).
        }
        
        // Dispose of our helpers.
        mswapper.Dispose();
        // hbfixer.Dispose(); // Made redundant by MacroSwapper refactor.
    }

    // Define function to open and close windows.
    public void ToggleConfigUi() => ConfigWindow.Toggle();
    public void ToggleMacroManagerUi() => MacroManagerWindow.Toggle();
}
