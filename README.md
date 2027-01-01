# Project Tracker

Plan a relic weapon, a Free Company workshop build, or a crafting project in FINAL FANTASY XIV. Project Tracker is a Dalamud plugin that shows what you've finished, what your inventory covers, and what you still need to gather.

[Latest release](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest) · [Changelog](CHANGELOG.md) · [Known limitations](KNOWN_ISSUES.md)

## Install

You need XIVLauncher with Dalamud (API 15 for Project Tracker 0.3.9.1). **Allagan Tools is optional** and supplies automatic inventory counts. You can enter stock manually without it.

1. In game, run `/xlsettings` and open **Experimental → Custom Plugin Repositories**.
2. Add the URL below, enable the entry, and save.
3. Run `/xlplugins`, search for **Project Tracker**, and install it.
4. Open the tracker with `/ptracker`.

```text
https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json
```

## Start your first project

1. Choose **Library → Projects → + Project → Empty Project** and give it a name.
2. Open **…** on the default instance and choose **+ Phase**. An instance is one copy of the work, such as a weapon for one job.
3. Use **…** on the phase to add an item, a step, a custom task, or a goal. For example, add a task called *Clear Aurum Vale* with a target of 7.
4. **Save** the project. Open **Progress** and expand the phase. Tick a one-off task or use the counter for repeated work.

For several weapons, link matching phases or steps with synchronization groups. You can share the structure, keep job-specific requirements individual, and track each weapon's progress separately. Mount unlocks and job levels can be checked automatically. Custom tasks stay manual.

## Read the materials list

**Materials** combines requirements across the project. Hover over a progress bar to see where each quantity comes from. Filter by **Missing > 0** for a shopping list.

A bar showing **114 (100) / 300 · 38 %** means you've finished 100 units and have enough stock for another 14. You still need 186. Green means completed, yellow means covered by stock, and red means missing. Gray and `?` indicate unknown stock.

### Enter stock manually

1. Right-click the project in the Library, open **Project Settings → General · Inventory sources**, and select **Manual stock**. Choose **Apply to draft**, then **Save**.
2. In **Materials**, click **Edit** beside an item (or **…** in a narrow window). Enter your normal-quality (NQ) and high-quality (HQ) counts and save both together.
3. Enter zero for a confirmed empty stock. Choose **Mark unknown** to clear an entry.

Enter the item's total once per project. If two instances need 60 and 30 ingots and you have 40, the tracker shows 50 missing. Stock coverage alone never completes a step. Update manual counts yourself after handing in items.

Switching to **Automatic · Allagan Tools** keeps your manual entries separate. **Current** means the last inventory query succeeded. **Cached** uses the last available snapshot and may be out of date.

## Share a preset

Right-click a project in the Library and choose **Save as Preset** to reuse its structure. Then open **Library → Presets → Custom**.

- **Export** — Right-click a saved preset and choose **Export to Clipboard**. Share the entire text, including `ProjectTrackerPreset:1:`. Check names, descriptions, and notes for private information first.
- **Import** — Copy the entire text and choose **Import from Clipboard**. Each import creates an independent preset. A matching name gets a suffix such as `(2)`. Right-click the copy and choose **Create Project** to start using it.

Presets exclude progress, inventory counts, and character bindings. They are shared across your characters locally. Projects are character-specific.

## Limits and project status

Stock is allocated within each project. Separate projects can count the same items. The plugin reads game data and does not perform gameplay actions. See [known limitations](KNOWN_ISSUES.md) for troubleshooting.

**0.3.9.1** is the current accepted release. Feature development is paused indefinitely. The [roadmap](ROADMAP.md) and [developer documentation](docs/README.md) remain available.

Licensed under [GNU AGPL v3.0 only](LICENSE).
