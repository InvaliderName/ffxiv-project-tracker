# Project Tracker

Eigenständiges Dalamud-Plugin für FFXIV. Phase 1 liefert eine Inventardiagnose für die spätere Materialplanung. Projekte, Fortschritt und Vorlagen folgen erst nach Abnahme.

## Installation

Voraussetzungen sind XIVLauncher mit Dalamud API 15 und optional Allagan Tools (Referenz 1.15.1.1). Für die erste Bestandsabfrage muss Allagan Tools aktiv sein.

Für die aktuelle Testversion unter /xlsettings → Experimental → Custom Plugin Repositories die folgende Adresse hinzufügen, aktivieren und speichern.

    https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json

Unter /xlplugins nach Project Tracker suchen und installieren. Weitere Versionen erscheinen im selben Kanal. Für eine lokale Prüfung das Paket latest.zip in einen eigenen Ordner entpacken und ProjectTracker.dll unter Dev Plugin Locations eintragen. Vor dem Wechsel zur regulären Installation die lokale Variante deaktivieren und den Eintrag entfernen.

## Bedienung

Mit /ptracker öffnen. Ein Item per ID oder Teil des Namens in der Clientsprache suchen und einen der ersten zwölf Treffer wählen. Die Auswahl wird gespeichert. Die Tabelle zeigt NQ, HQ und Gesamtmenge je Owner und Quelle. Aktualisieren fordert beim nächsten Framework-Update eine neue Abfrage an.

- **Current** bedeutet erfolgreiche Abfrage bei verfügbarer IPC. Der Zeitpunkt ist der Abruf bei Allagan Tools. Lagerdaten dort selbst aktuell halten.
- **Cached** bedeutet letzter gespeicherter Stand bei fehlender IPC oder fehlerhaftem Abruf.
- **—** bedeutet kein erfolgreicher Abruf für diesen Charakter. Eine Null gilt nur für eine erfasste Quelle.

Das Plugin liest die Lager des aktiven Charakters einschließlich bekannter Retainer, Saddlebags, FC-Truhe und Kristalle. Keine Spielaktionen, keine externe Übertragung. Die lokalen Cache-Dateien enthalten Owner-IDs. Bitte nicht in Issues hochladen. Für FFXIV gelten die Regeln von Square Enix zu Drittanbieter-Tools.

## Aufbau

- src/ProjectTracker enthält Einstiegspunkt, IPC-Adapter und Diagnosefenster.
- src/ProjectTracker.Core enthält Bestandsberechnung, Sitzungszustand und Cache.
- tests/ProjectTracker.Tests prüft synthetische Daten ohne Spielclient.
- build/Package.ps1 prüft ZIP und Manifest. .github/workflows/build.yml automatisiert Build, Tests und freigegebene Releases.

## Entwicklung

.NET SDK 10 und Dalamud-Referenzen im lokalen Hooks/dev-Verzeichnis oder über DALAMUD_HOME. In PowerShell im Projektverzeichnis ausführen.

```powershell
dotnet run --project tests/ProjectTracker.Tests -c Release
dotnet build src/ProjectTracker -c Release -o artifacts/bin
./build/Package.ps1 -InputDirectory artifacts/bin
```

Der Workflow baut bei Push und Pull Request. Nach ausdrücklicher Freigabe auf main „Build and verify“ manuell mit exakter vierteiliger Versionsnummer starten. Ohne Eingabe erfolgt keine Veröffentlichung. Version in Directory.Build.props und Changelog vorher abgleichen. Nur das einmal gebaute und geprüfte Paket wird veröffentlicht. Die letzte reguläre GitHub-Version liefert das Repository-Manifest.

[Abschlussbericht Phase 1](PHASE_1_ABSCHLUSS.md) · [Architektur](ARCHITECTURE.md) · [Roadmap](ROADMAP.md) · [Testmatrix und Grenzen](KNOWN_ISSUES.md) · [Änderungen](CHANGELOG.md) · [Entwicklungsregeln](AGENTS.md)

Lizenz AGPL-3.0-only. Der Quellstand gehört zum jeweiligen Release-Tag. Keine Übernahme von Influx-Code.
