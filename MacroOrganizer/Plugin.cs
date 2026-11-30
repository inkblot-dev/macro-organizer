using Dalamud.Game.Command;
using Dalamud.IoC;
using Dalamud.Plugin;
using System.IO;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using MacroOrganizer.Windows;

namespace MacroOrganizer;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("MacroOrganizer");
    private ConfigWindow ConfigWindow { get; init; }
    private MacroManagerWindow MacroManagerWindow { get; init; }

    public Plugin()
    {
        // Grab our config settings when this class is instantiated. Null-safe.
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        ConfigWindow = new ConfigWindow(this);
        MacroManagerWindow = new MacroManagerWindow(plugin: this);
        
        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MacroManagerWindow);

        CommandManager.AddHandler(MainCommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open the Macro Manager window."
        });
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
        CommandManager.RemoveHandler(MainCommandName);
        CommandManager.RemoveHandler(SwapCommandName);
    }

    private void OnCommand(string command, string args)
    {
        // In response to the slash command, toggle the display status of our main ui
        MacroManagerWindow.Toggle();
    }
    
    private void OnSwapCommand(string command, string args)
    {
        // In response to the slash command, toggle the display status of our main ui
        Log.Information($"==={PluginInterface.Manifest.Name}: Swap triggered.===");
    }
    
    // Define function to open and close windows.
    public void ToggleConfigUi() => ConfigWindow.Toggle();
    public void ToggleMacroManagerUi() => MacroManagerWindow.Toggle();
    
    private const string MainCommandName = "/mo";
    private const string SwapCommandName = "/moswap";
}
