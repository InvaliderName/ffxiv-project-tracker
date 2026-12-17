using System.Security.Cryptography;

namespace ProjectTracker.Core;

public static class Workspace
{
    // Keep originals outside the active store and only mark the transition after verifying every copy.
    public static string Prepare(string root)
    {
        var live = Path.Combine(root, "tracker-v3");
        Directory.CreateDirectory(live);
        var marker = Path.Combine(live, "initialized");
        if (File.Exists(marker)) return live;
        var backup = Path.Combine(root, "backups", "pre-v3-" + Guid.NewGuid().ToString("N"));
        foreach (var name in new[] { "projects", "presets" })
        {
            var dir = Path.Combine(root, name);
            if (!Directory.Exists(dir)) continue;
            foreach (var path in Directory.EnumerateFiles(dir, "*", new EnumerationOptions
                { RecurseSubdirectories = true, IgnoreInaccessible = false, AttributesToSkip = FileAttributes.ReparsePoint }))
            {
                var copy = Path.Combine(backup, Path.GetRelativePath(root, path));
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(path, copy);
                using var a = File.OpenRead(path);
                using var b = File.OpenRead(copy);
                if (!SHA256.HashData(a).SequenceEqual(SHA256.HashData(b))) throw new IOException("Backup mismatch");
            }
        }
        File.WriteAllText(marker, Path.GetFileName(backup));
        return live;
    }
}
