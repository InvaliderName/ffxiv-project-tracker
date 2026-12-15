namespace ProjectTracker.Core;

public enum Source : uint
{
    Bags = 1, Saddlebag = 2, Premium = 3, Retainer = 4, Company = 8, Crystals = 13
}

public readonly record struct Location(ulong Owner, Source Source);
public record Stock(Location Place, uint Item, long Nq, long Hq);
public record Snapshot(int Schema, ulong Character, DateTimeOffset Success, Location[] Places, Stock[] Rows)
{
    public void Validate(ulong expected)
    {
        if (Schema != 1 || Character != expected || expected == 0 || Success == default ||
            Places is not { Length: > 0 } || !Places.Contains(new Location(expected, Source.Bags)) ||
            Places.Distinct().Count() != Places.Length || Places.Any(p => !ValidPlace(p, expected)) ||
            Rows is not { Length: > 0 } || Rows.Any(r => r is null || r.Item == 0 || !Places.Contains(r.Place) ||
                r.Nq < 0 || r.Hq < 0 || checked(r.Nq + r.Hq) == 0) ||
            Rows.DistinctBy(r => (r.Place, r.Item)).Count() != Rows.Length)
            throw new InvalidDataException("Ungültiger oder leerer Inventarstand.");
        _ = Rows.Sum(r => checked(r.Hq + r.Nq));
    }

    private static bool ValidPlace(Location place, ulong active) =>
        place.Owner != 0 && Enum.IsDefined(place.Source) && place.Source switch
        {
            Source.Bags or Source.Saddlebag or Source.Premium => place.Owner == active,
            Source.Retainer or Source.Company => place.Owner != active,
            _ => true
        };

    public IEnumerable<Stock> Breakdown(uint item) =>
        Places.Select(p => Rows.FirstOrDefault(r => r.Item == item && r.Place == p)
                           ?? new Stock(p, item, 0, 0));
}

public static class Decoder
{
    // Allagan Tools 1.15.1.1, CriticalCommonLib InventoryItem.ToNumeric().
    public static Snapshot Read(ulong character, IEnumerable<ulong> owners,
        Func<ulong, IEnumerable<ulong[]>> fetch, Snapshot? previous)
    {
        if (owners == null) throw new InvalidDataException("Owner-Liste fehlt.");
        var ids = owners.Distinct().Order().ToArray();
        if (character == 0 || !ids.Contains(character) || ids.Contains(0UL))
            throw new InvalidDataException("Charakter oder Owner fehlen.");
        var places = new HashSet<Location>();
        var slots = new Dictionary<(ulong owner, ulong container, ulong slot),
                                   (Source source, uint item, uint quantity, bool hq)>();
        foreach (var owner in ids)
        {
            var received = false;
            foreach (var row in fetch(owner) ?? throw new InvalidDataException("Inventarantwort fehlt."))
            {
                received = true;
                if (row is not { Length: >= 25 } || row[21] > uint.MaxValue)
                    throw new InvalidDataException("Unbekanntes IPC-Format.");
                var source = (Source)row[21];
                if (!Enum.IsDefined(source))
                {
                    if (row[21] is not (0 or 5 or 6 or 7 or 9 or 10 or 11 or 12 or >= 14 and <= 19 or 99))
                        throw new InvalidDataException("Unbekannte Inventarkategorie.");
                    continue;
                }
                // CriticalCommonLib.Inventory.FillSlots creates unowned empty placeholders.
                // They prove neither stock nor coverage of an inventory.
                if (row[23] == 0 && row[2] == 0 && row[3] == 0) continue;
                if (row[23] != owner)
                    throw new InvalidDataException($"{source}: Owner {(row[23] == 0 ? "fehlt" : "weicht ab")} (Item {row[2]}, Menge {row[3]}).");
                if (row[20] > uint.MaxValue || row[22] > int.MaxValue)
                    throw new InvalidDataException($"{source}: Ungültiger Container {row[20]} oder Slot {row[22]}.");
                if (row[2] > uint.MaxValue || row[3] > uint.MaxValue || row[6] > byte.MaxValue)
                    throw new InvalidDataException($"{source}: Item, Menge oder Flags außerhalb des Wertebereichs.");
                if ((row[2] == 0 && row[3] != 0) ||
                    (row[2] != 0 && row[3] == 0 && source != Source.Crystals))
                    throw new InvalidDataException($"{source}: Unplausible Menge {row[3]} für Item {row[2]}.");
                places.Add(new(owner, source));
                var key = (owner, row[20], row[22]);
                var value = (source, (uint)row[2], (uint)row[3], (row[6] & 1) != 0);
                if (!slots.TryAdd(key, value) && slots[key] != value)
                    throw new InvalidDataException("Widersprüchliche Daten im selben Slot.");
            }
            if (!received) throw new InvalidDataException("Leere IPC-Antwort für einen Owner.");
        }
        if (previous?.Character == character && previous.Places.Except(places).Any())
            throw new InvalidDataException("Bisherige Quelle fehlt. Owner und Lager in Allagan Tools prüfen.");
        var rows = slots.Where(x => x.Value.item != 0 && x.Value.quantity != 0)
            .GroupBy(x => (new Location(x.Key.owner, x.Value.source), x.Value.item))
            .Select(g => new Stock(g.Key.Item1, g.Key.item,
                g.Sum(x => x.Value.hq ? 0L : x.Value.quantity),
                g.Sum(x => x.Value.hq ? (long)x.Value.quantity : 0L))).ToArray();
        var result = new Snapshot(1, character, DateTimeOffset.UtcNow,
            places.OrderBy(p => p.Source).ThenBy(p => p.Owner).ToArray(), rows);
        result.Validate(character);
        return result;
    }
}
