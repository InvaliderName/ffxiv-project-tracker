# Known limitations and troubleshooting

These notes apply to [Project Tracker 0.3.9.1](README.md). For earlier observations and test results, see the [historical issue log](docs/archive/history/KNOWN_ISSUES-0.3.9.1.md).

## Inventory and saved data

- **Unknown stock.** Automatic mode needs a successful Allagan Tools query or an existing snapshot. If the count is unknown, check your selected inventory sources or use [manual stock](README.md#enter-stock-manually). A cached count may be stale. Changing modes never adds the two sources together.
- **Shared items.** Each project allocates its own stock. Two projects may both show the same items as available. Completing a step does not deduct manual stock.
- **Manual entry.** Save both NQ and HQ counts together. Each field accepts a whole number from 0 to 2,147,483,647. Older releases may be unable to read projects saved with custom tasks or manual stock.
- **Presets.** The built-in catalog is empty in this release. Use **Custom** to create or import presets. The clipboard format has [size limits](ARCHITECTURE.md#vorlagenaustausch--format-1). A preset cannot restore a project's progress.

## Windows

- **External windows.** With Dalamud's **Enable multi-monitor windows** option, FFXIV's cursor restriction can pull the pointer back into the game when you try to close a window. If this happens, check the game's cursor restriction setting. [Observed behavior](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md#nutzerabnahme-0335).
- **Intermittent focus loss.** Earlier versions occasionally failed to bring a newly opened window to the front. The cause was never isolated. If it recurs, note the action, the two windows involved, the monitor, and which window receives keyboard input. [Investigation](docs/archive/history/KNOWN_ISSUES-0.3.9.1.md#sporadischer-fokusverlust-bei-mehreren-fenstern--nutzerbefund-vom-28122026).
