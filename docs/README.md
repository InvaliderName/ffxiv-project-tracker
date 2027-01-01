# Entwicklung und Repository-Struktur

[Spielerhandbuch](../README.md) · [Regeln](../AGENTS.md) · [Architektur](../ARCHITECTURE.md) · [Roadmap](../ROADMAP.md) · [Bekannte Einschränkungen](../KNOWN_ISSUES.md) · [Changelog](../CHANGELOG.md)

## Orientierung

- [Aktueller Funktionsumfang](../README.md) und [verbleibende Vorhaben](../ROADMAP.md) beschreiben den Stand während der Entwicklungspause.
- Für neue Aufgaben zuerst [AGENTS.md](../AGENTS.md) lesen. Für die spätere Arbeit an Datenquellen gibt es einen [Recherchebericht](archive/foundation/PHASE_2_5_RECHERCHE.md). Die Ergebnisse sind historisch und müssen vor einer Umsetzung überprüft werden.
- Die beiden lokalen PowerShell-Prüfungen laufen separat vom Konsolentest. Keine der drei Prüfungen erfordert eine laufende Spielsitzung.

## [Entwicklungsarchiv](archive/README.md)

Dort liegen die 47 bisherigen Einzelberichte und Testunterlagen, die frühere README und der vollständige frühere Befundkatalog sowie alle drei Designartefakte. Die alten Dateinamen der Einzelberichte bleiben suchbar. Keine versionierten Inhalte wurden verworfen. Lokale Build-Ausgaben unter `artifacts/` sind durch .gitignore ausgeschlossen.

## Bestand vor der Neuordnung

Grundlage ist [3e92e33](https://github.com/InvaliderName/ffxiv-project-tracker/tree/3e92e335459fdc4b0f1867d55256f6bffc57c1e6) mit 121 versionierten Dateien. Die aktive Feature-Entwicklung pausiert.

| Bestand | Verwendung und Entscheidung |
|---|---|
| 43 Dateien unter [src](../src) | Plugin, Kern und eigenständiger UI-Prototyp bleiben vollständig erhalten. Die Lab-Komponenten im Plugin gehören zum produktiven Renderer. |
| 14 Dateien unter [tests](../tests) | Konsolenprogramm mit Regressionstests und zwei eigenständige PowerShell-Prüfungen bleiben erhalten. |
| 2 [Paketskripte](../build) und 1 [Workflow](../.github/workflows/build.yml) | CI baut und prüft sowohl den Tracker als auch ProjectTrackerUiLab. Das Lab steht außerhalb der Solution und ist keine Laufzeitvoraussetzung. |
| 5 weitere Stammdateien | .gitignore, global.json, ProjectTracker.slnx, Directory.Build.props und [LICENSE](../LICENSE) bleiben am bisherigen Ort. |
| 53 Markdown-Dateien im Stamm | Sechs Einstiegs- und Referenzdokumente bleiben dort. 47 Berichte, Recherchen und Testunterlagen gehören ins Themenarchiv. |
| 3 Designartefakte | HTML-Entwurf und zwei Vergleichsbilder belegen frühere UI-Entscheidungen. Nur Dokumente verweisen darauf. Sie gehören ins Archiv. |

## Lokal prüfen

Windows, .NET SDK 10, PowerShell 7.6+ und Dalamud-API-15-Referenzen verwenden. Für die separaten Prüfungen DALAMUD_HOME auf den Ordner mit Dalamud.dll setzen. Im Repository-Stamm ausführen.

```powershell
dotnet run --project tests/ProjectTracker.Tests -c Release
dotnet build src/ProjectTracker -c Release -o artifacts/bin
./build/Package.ps1 -InputDirectory artifacts/bin
pwsh -NoProfile -File tests/ExchangeNotifications.ps1
pwsh -NoProfile -File tests/MaterialTable.ps1
dotnet build src/ProjectTrackerUiLab -c Release -o artifacts/UiLab
./build/UiLab.ps1 -InputDirectory artifacts/UiLab
```

Der Workflow prüft bei regulären Pushes und Pull Requests den Tracker und das separate Lab. Die Veröffentlichung des Tracker-Pakets erfordert den manuellen Workflow „Build and verify“ auf main mit exakt passender vierteiliger Versionsnummer. Ein normaler Prüflauf veröffentlicht keine Pakete.
