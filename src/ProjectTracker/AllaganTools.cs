using Dalamud.Plugin;
using Dalamud.Plugin.Ipc;
using ProjectTracker.Core;
using Change = (uint, FFXIVClientStructs.FFXIV.Client.Game.InventoryItem.ItemFlags, ulong, uint);

namespace ProjectTracker;

internal sealed class AllaganTools(IDalamudPluginInterface pi) : IDisposable
{
    private readonly ICallGateSubscriber<bool> ready = pi.GetIpcSubscriber<bool>("AllaganTools.IsInitialized");
    private readonly ICallGateSubscriber<ulong> active = pi.GetIpcSubscriber<ulong>("AllaganTools.CurrentCharacter");
    private readonly ICallGateSubscriber<bool, HashSet<ulong>> owners =
        pi.GetIpcSubscriber<bool, HashSet<ulong>>("AllaganTools.GetCharactersOwnedByActive");
    private readonly ICallGateSubscriber<ulong, HashSet<ulong[]>> items =
        pi.GetIpcSubscriber<ulong, HashSet<ulong[]>>("AllaganTools.GetCharacterItems");
    private readonly ICallGateSubscriber<Change, bool> added = pi.GetIpcSubscriber<Change, bool>("AllaganTools.ItemAdded");
    private readonly ICallGateSubscriber<Change, bool> removed = pi.GetIpcSubscriber<Change, bool>("AllaganTools.ItemRemoved");
    private readonly ICallGateSubscriber<ulong?, bool> retainer = pi.GetIpcSubscriber<ulong?, bool>("AllaganTools.RetainerChanged");
    private long dirty;

    public void Start()
    {
        added.Subscribe(Changed);
        removed.Subscribe(Changed);
        retainer.Subscribe(RetainerChanged);
    }

    private void Changed(Change _) => Mark();
    private void RetainerChanged(ulong? _) => Mark();
    private void Mark() => Interlocked.CompareExchange(ref dirty, Environment.TickCount64 + 750, 0);
    public bool Due(long now)
    {
        var due = Interlocked.Read(ref dirty);
        return due != 0 && now >= due;
    }
    public bool Available => ready.HasFunction && ready.InvokeFunc() && active.HasFunction &&
                             owners.HasFunction && items.HasFunction;

    public Snapshot Query(ulong character, Snapshot? previous)
    {
        Interlocked.Exchange(ref dirty, 0);
        if (active.InvokeFunc() != character) throw new InvalidDataException("Allagan Tools lädt den Charakter.");
        var ids = owners.InvokeFunc(true);
        var result = Decoder.Read(character, ids, id => items.InvokeFunc(id), previous);
        if (!Available || active.InvokeFunc() != character || !ids.SetEquals(owners.InvokeFunc(true)))
            throw new InvalidDataException("Charakter oder Owner während der Abfrage gewechselt.");
        return result;
    }

    public void Dispose()
    {
        added.Unsubscribe(Changed);
        removed.Unsubscribe(Changed);
        retainer.Unsubscribe(RetainerChanged);
    }
}
