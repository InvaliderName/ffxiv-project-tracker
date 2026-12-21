using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace ProjectTrackerUiLab;

public sealed class Plugin : IDalamudPlugin
{
    private readonly IDalamudPluginInterface host;
    private readonly ICommandManager commands;
    private readonly Preview preview = new();
    public Plugin(IDalamudPluginInterface host, ICommandManager commands)
    {
        this.host = host;
        this.commands = commands;
        if (!commands.AddHandler("/ptui", new CommandInfo((_, _) => Open()) { HelpMessage = "Project Tracker UI Lab" }))
            throw new InvalidOperationException("/ptui already in use");
        host.UiBuilder.OpenMainUi += Open;
        host.UiBuilder.OpenConfigUi += Open;
        host.UiBuilder.Draw += preview.Draw;
    }

    private void Open() => preview.Visible = true;
    public void Dispose()
    {
        host.UiBuilder.Draw -= preview.Draw;
        host.UiBuilder.OpenMainUi -= Open;
        host.UiBuilder.OpenConfigUi -= Open;
        commands.RemoveHandler("/ptui");
    }
}
