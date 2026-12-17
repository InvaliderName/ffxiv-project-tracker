# Project Tracker

Eigenständiges Dalamud-Plugin für FFXIV. Version 0.2.6.0 verbindet Mount- und Jobziele sowie die Inventardiagnose mit Projektverwaltung, manueller Fortschrittspflege und Materialberechnung. Die Projektansicht dient der technischen Abnahme.

Der [Entwicklungsstand von Phase 3](PHASE_3_PROGRESS.md) wird getrennt von der letzten veröffentlichten Version dokumentiert.

**Paket A** Unabhängige Instanzen, Gruppen, Fusionsvorschau und vererbbare Zielauswertung sind im Core umgesetzt.

**Paket B** Projects, Presets, Settings und Diagnostics teilen die Fenstersteuerung.

**Paket C** Progress und Materials nutzen eine gemeinsame Zuteilung.

**Paket D** Leere Projekte, Projekte aus Vorlagen, Save as Preset, lokale Entwürfe und Versionsvergleich sind verfügbar.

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

## Phase 2.6 ausprobieren

Die [Testmatrix und der Abschlussbericht](PHASE_2_6_ABSCHLUSS.md) beschreiben die Abnahme. Beim Update von 0.2.0.0 vorhandene Daten behalten. Die erste Änderung einer alten Datei erstellt eine geprüfte Sicherung. Ein Downgrade kann neue Dateien nicht lesen.

1. /ptracker → **Projekte (Test) → Presets → Leeres Test-Preset**. Für Materialtests alternativ das Beispiel mit einem ausgewählten Item verwenden.
2. Mount nach Name oder ID suchen, Treffer anklicken, **Ziel hinzufügen** unter der Phase oder dem gewünschten Step wählen. Für einen Job **Joblevel statt Mount** einschalten, Ziellevel eingeben und einen Treffer auswählen. Für einen automatisch prüfbaren Step zuerst **Leeren Step ergänzen**. Eine **Manuelle Aufgabe** braucht auch bei erfüllten Zielen einen Haken.
3. **Preset speichern** und **Projekt erzeugen**. Die Ansicht zeigt Ist/Soll, Current, Cached oder Unbekannt sowie Met, Unmet oder Unknown. **Ziele aktualisieren** funktioniert auch ohne Allagan Tools. Das globale Aktualisieren prüft zusätzlich die Inventarverbindung.
4. **Erledigt setzen** und **Offen halten** ändern die Projektwertung, **Automatisch** entfernt die Ausnahme. Bei bereits abgeschlossenem Abschnitt den Haken ausdrücklich entfernen. **Sperre lösen** erlaubt erneuten automatischen Abschluss. Reset leert den Fortschritt. Bereits erreichte Liveziele können danach wieder abschließen.
5. **Dieses Projekt bearbeiten** für einen unabhängigen Entwurf wählen, Mengen oder Ziele ändern, Vorschau und Sicherung bestätigen. Ein Tab- oder Entwurfswechsel verwirft den ungespeicherten lokalen Entwurf. Unter **Presets** das Original ändern und speichern. Im Projekt **Preset-Update prüfen**, Konflikte einzeln entscheiden und Übernahme bestätigen. Bei ungültiger Kombination gilt die Entscheidung ausdrücklich für die gesamte Struktur.

## Materialprojekt ausprobieren

1. Vor dem Update die [Prüfung zum Datenerhalt](KNOWN_ISSUES.md) durchführen. Unter /ptracker ein Item suchen und auswählen. Das geht auch ohne erfolgreichen Inventarabruf.
2. **Projekte (Test) → Presets → Test-Preset aus gewähltem Item** anklicken. Das erzeugt nur einen Entwurf. Die drei Phasen testen Material pro Instanz, einmaligen Qualitätsbedarf und eine Aufgabe ohne Material.
3. Mengen ändern und **Preset speichern**. Bei einer Überverteilung bleiben Entwurf und alle Fehlermeldungen sichtbar. Erst eine erfolgreiche Speicherung erzeugt eine Version. Ein Wechsel zu einem anderen Entwurf verwirft nicht gespeicherte Eingaben.
4. Eine oder beide Instanzen auswählen, Projektnamen eingeben und **Projekt erzeugen**. Die gespeicherte Preset-Version ist maßgeblich. Vorhandene Projekte unter **Projekte** auswählen. Änderungen an Fortschritt und Quellen werden sofort gespeichert.
5. Company aktiviert die FC-Truhe. Unter Gesamt, Projektweit, A und B stehen die Summen und Phasenwerte. „Angerechnet“ ist auf den Restbedarf begrenzt. — kennzeichnet unbekannte Bestände und Fehlmengen. Der Status Archived sperrt Bearbeitung bis zum Wechsel auf Active oder Inactive.
6. Zum Versionstest ein bestehendes Preset erneut speichern und am Projekt **Preset-Update prüfen** wählen. Übernahme und Reset legen Sicherungen an. Ein Reset erfordert eine Bestätigung. Der Button **Listen aktualisieren** aktualisiert die Dateiauswahl, **Aktualisieren** oben fordert neue Inventardaten an.

Die Testansicht ersetzt keinen vollständigen Editor. Die Suchauswahl bestimmt das Item beim Erzeugen des Entwurfs. Die Vorlage ist anschließend unabhängig von der Diagnoseauswahl. Projektdateien und Backups enthalten lokale Nutzerdaten. Einzelheiten zur Sicherung und Wiederherstellung stehen in [ARCHITECTURE.md](ARCHITECTURE.md).

## Aufbau

- src/ProjectTracker enthält Einstiegspunkt, IPC-Adapter und Diagnosefenster.
- src/ProjectTracker.Core enthält Inventar, Presets, Fortschritt, Materialberechnung, Speicherung und Migration.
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

[Recherche Phase 2.5](PHASE_2_5_RECHERCHE.md) · [Abschlussbericht Phase 2](PHASE_2_ABSCHLUSS.md) · [Abschlussbericht Phase 1](PHASE_1_ABSCHLUSS.md) · [Architektur](ARCHITECTURE.md) · [Roadmap](ROADMAP.md) · [Testmatrix und Grenzen](KNOWN_ISSUES.md) · [Änderungen](CHANGELOG.md) · [Entwicklungsregeln](AGENTS.md)

Lizenz AGPL-3.0-only. Der Quellstand gehört zum jeweiligen Release-Tag. Keine Übernahme von Influx-Code.
