using Dalamud.Configuration;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using ProjectTracker.Core;

namespace ProjectTracker;

[Serializable]
public sealed class Settings : IPluginConfiguration
{
    public bool Separate, Always, Restore, Remember;
    public bool Gradient = true, Icons = true, ProjectIcons = true, MaterialIcons = true, EditorIcons = true, TipIcons = true;
    public ViewMode View { get; set; } = ViewMode.Hybrid;
    public int Version { get; set; } = 1;
    public uint SelectedItem { get; set; }
}

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/ptracker";
    private readonly IDalamudPluginInterface pi;
    private readonly ICommandManager commands;
    private readonly IFramework framework;
    private readonly IPlayerState player;
    private readonly IClientState client;
    private readonly IPluginLog log;
    private readonly AllaganTools tools;
    private readonly InventorySession session;
    private readonly GameGoals goals;
    private readonly Tracker ui;
    private long probeAt, refreshAt, retryAt;
    private bool registered;

    public Plugin(IDalamudPluginInterface pi, ICommandManager commands, IFramework framework,
        IPlayerState player, IClientState client, IDataManager data, IPluginLog log, IUnlockState unlock, ITextureProvider textures)
    {
        this.pi = pi;
        this.commands = commands;
        this.framework = framework;
        this.player = player;
        this.client = client;
        this.log = log;
        session = new(new Cache(pi.GetPluginConfigDirectory()));
        tools = new(pi);
        Settings settings;
        try { settings = pi.GetPluginConfig() as Settings ?? new Settings(); }
        catch (Exception ex) { log.Warning(ex, "Einstellungen konnten nicht geladen werden."); settings = new(); }
        var root = Workspace.Prepare(pi.GetPluginConfigDirectory());
        goals = new(root, player, unlock, data, log);
        Tracker.SetLanguage(data.Language.ToString());
        ui = new(session, data, settings, () => pi.SavePluginConfig(settings), root, goals, textures);
        goals.Saved += ui.Updated;
        try
        {
            tools.Start();
            registered = commands.AddHandler(Command, new CommandInfo((_, _) => Open()) { HelpMessage = Tracker.Word("Project Tracker öffnen") });
            if (!registered) throw new InvalidOperationException("Befehl bereits belegt.");
            pi.UiBuilder.Draw += Draw;
            pi.UiBuilder.OpenMainUi += Open;
            pi.UiBuilder.OpenConfigUi += Open;
            framework.Update += Update;
        }
        catch { Dispose(); throw; }
    }

    private void Open() { ui.FocusMain = true; ui.Open = true; ui.Request = true; }

    private void Draw()
    {

        try { ui.Draw(); }
        catch (Exception ex)
        {
            log.Error(ex, "Diagnosefenster konnte nicht angezeigt werden.");
            ui.Open = false; ui.ClearProjects();
        }
    }

    private void Update(IFramework _)
    {
        var now = Environment.TickCount64;
        try
        {
            var id = client.IsLoggedIn && player.IsLoaded ? player.ContentId : 0;
            goals.Tick(id, now, ui.Request);
            if (session.Character != id)
            {
                ui.Error = "";
                ui.Connected = false;
                ui.Request = true;
                ui.ClearProjects();
                session.Switch(id);
            }
            if (id == 0) return;
            if (!ui.Request && now < probeAt) return;
            var manual = ui.Request;
            ui.Request = false;
            probeAt = now + 1000;
            ui.Connected = false;
            ui.Connected = tools.Available;
            if (!ui.Connected)
            {
                session.Disconnect();
                ui.Error = Tracker.Word("Allagan Tools fehlt oder ist noch nicht bereit.");
                retryAt = 0;
                return;
            }
            if (!manual && (now < retryAt || (session.Current && now < refreshAt && !tools.Due(now)))) return;
            session.Refresh(last => tools.Query(id, last));
            ui.Error = "";
            refreshAt = now + 30000;
            retryAt = now + 2000;
        }
        catch (Exception ex)
        {
            session.Disconnect();
            var message = ex is InvalidDataException ? Tracker.Word(ex.Message) :
                ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException
                    ? Tracker.Word("Lokaler Cache konnte nicht gelesen oder geschrieben werden.")
                    : Tracker.Word("IPC-Abfrage fehlgeschlagen. Allagan Tools prüfen.");
            if (message != ui.Error) log.Warning(ex, message);
            ui.Error = message;
            retryAt = probeAt = now + 5000;
        }
    }

    public void Dispose()
    {
        goals.Saved -= ui.Updated;
        framework.Update -= Update;
        pi.UiBuilder.Draw -= Draw;
        pi.UiBuilder.OpenMainUi -= Open;
        pi.UiBuilder.OpenConfigUi -= Open;
        if (registered) commands.RemoveHandler(Command);
        tools.Dispose();
    }
}
