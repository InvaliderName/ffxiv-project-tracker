# Abschlussbericht Phase 1 – Technisches Fundament

**15. Dezember 2026 · Project Tracker 0.1.0.1 · Dalamud API 15**

Die technische Umsetzung ist abgeschlossen. Die Kernfunktionen haben sich im Spiel bewährt. Die Planung von Phase 2 kann beginnen. Die vollständige manuelle Abnahme steht noch aus. Der Bericht hält den Stand der Testversion fest. Den laufenden Prüfstand führt die [Testmatrix](../history/KNOWN_ISSUES-0.3.9.1.md).

## Was funktioniert

Das eigenständige Plugin öffnet mit `/ptracker` ein Diagnosefenster. Es zeigt Verbindung, Version, letzten erfolgreichen Abruf und die Bestände eines per Name oder ID ausgewählten Items. Die Auswahl bleibt lokal gespeichert. Das Fenster schlüsselt NQ, HQ und Gesamtmenge je Owner und Inventarquelle auf.

Allagan Tools ist optional. Der Adapter nutzt ausschließlich öffentliche, lesende IPC. Er bündelt Änderungen und prüft die Verbindung regelmäßig. Eine manuelle Aktualisierung ist verfügbar. Der Decoder erkennt doppelte Slots über Owner, Container und Slot. Er verwirft widersprüchliche Daten. Inventarbewegungen lösen keine Spielaktionen oder Fortschrittsbuchungen aus.

| Anzeige | Bedeutung |
|---|---|
| Current | Der letzte Abruf war erfolgreich und die Schnittstelle ist verfügbar. Die Aktualität der einzelnen Lager in Allagan Tools liegt beim Nutzer. |
| Cached | Nach Neustart, Verbindungsverlust oder fehlgeschlagener Abfrage bleibt der letzte gültige Stand verfügbar. |
| — | Kein gültiger Bestand für diesen Charakter bekannt. Der Platzhalter steht für eine unbekannte Menge. |

Die lokale Speicherung trennt Charaktere nach Content-ID. Cache-Schema 1 speichert Abrufzeit, Quellen und aggregierte Mengen. Der atomare Dateiaustausch behält eine Sicherung. Die automatische Wiederherstellung aus gültiger Sicherung ist synthetisch getestet.

## Build und Distribution

| Bestandteil | Stand |
|---|---|
| Plugin | ProjectTracker 0.1.0.1, ein Konfigurationsbereich und ein Release-Kanal |
| Windows-Build | .NET SDK 10.0.405, Dalamud.NET.Sdk 15.0.0, Dalamud 15.0.4.3 |
| IPC-Referenz | Allagan Tools 1.15.1.1 |
| Lizenz | AGPL-3.0-only |
| [Release-Build 5](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49479338343) | 42 von 42 automatisierten Prüfungen bestanden, 0 Compilerwarnungen, 0 Fehler |
| [Testrelease](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.1.0.1) | ZIP-Inhalt, Assembly-Versionen und Manifest geprüft. Öffentliche Downloads von ZIP und Manifest per SHA-256 mit den Build-Dateien verglichen. |

Der erste lokale Stand wurde mit Roslyn gegen die vorhandenen Assemblies geprüft. Das lokale .NET SDK fehlte. GitHub Actions übernahm den vollständigen SDK-Build. Push und Pull Request starten die Prüfungen. Weitere Releases erfordern eine gesonderte Freigabe und einen manuellen Start auf main mit der exakten Version.

### Erstinstallation

1. XIVLauncher mit Dalamud starten. Für den ersten Inventarabruf Allagan Tools aktivieren.
2. Unter `/xlsettings` → Experimental → Custom Plugin Repositories die folgende URL eintragen, aktivieren und speichern.

   `https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json`

3. Unter `/xlplugins` nach Project Tracker suchen, installieren und mit `/ptracker` öffnen.

## Ergebnisse der Ingame-Prüfungen

| Prüfung | Beobachtung |
|---|---|
| Installation und Update | Custom Repository bestätigt. Dalamud aktualisierte 0.1.0.0 auf 0.1.0.1. |
| Erster Abruf | 0.1.0.0 verwarf den Abruf mit einem Slot-/Owner-Fehler. 0.1.0.1 überspringt vollständig leere Platzhalter ohne Owner und trennt die Fehlermeldungen. Der nächste Abruf erreichte Current. |
| Verbindung und Persistenz | Deaktivierung führte zu Cached. Itemwechsel im Cache funktionierte. Nach vollständigem Spielneustart ohne Anbieter blieben Auswahl, Zeitstempel und Mengen erhalten. Reaktivierung führte selbstständig zu Current und einem neuen Zeitstempel. |
| Inventarbewegung | Beim Transfer zum Retainer entsprachen sich Zu- und Abgang. Die Summe blieb konstant. Die Anzeige aktualisierte sich automatisch. Die positiven Einzelmengen stimmten mit Allagan Tools überein. |
| Qualität und FC-Truhe | Nach Qualitätsreduktion und Umverteilung stimmten NQ, HQ und Gesamtmenge über Charakter, Retainer und FC-Truhe. Die Einlagerung in der FC-Truhe floss einmal ein. |

### Noch zu prüfen

- Beim nächsten freigegebenen Update vorher eine Itemauswahl und einen gültigen Cache anlegen. Allagan Tools deaktivieren, aktualisieren und vor der Wiederverbindung Auswahl, Zeitstempel und Bestand vergleichen. Beim ersten Versionswechsel gab es noch keinen gültigen Cache.
- Beide Saddlebags mit tatsächlichen Mengen abgleichen. Rücktransfer, Aufteilen von Stapeln, echte Zu- und Abgänge sowie wiederholte manuelle Aktualisierung prüfen.
- Start ohne Cache mit und ohne Anbieter gesondert testen. Den produktiven Cache dafür erhalten.
- Charakterwechsel ist mit nur einem Charakter im Spiel nicht prüfbar. Die automatisierten Tests decken die Trennung im Kern und die Ablehnung charakterfremder Schreibvorgänge ab.

## Grenzen und Entscheidungen für die Planung

Die öffentliche IPC liefert technische Owner-IDs. Die Diagnose behält sie bei. Namen und genaue Lagerorte kann der Nutzer in Allagan Tools nachschlagen. Eine erfasste FC-Menge sagt nichts über Entnahmerechte aus. Ein nie erfasstes Lager fehlt in der Liste. Verschwindet eine bisher bekannte Quelle dauerhaft, kann der Schutz vor unvollständigen Antworten den Stand auf Cached halten. Das numerische IPC-Format hat keine eigene Versionskennung.

Für Phase 2 sind die Regeln in [ARCHITECTURE.md](../../../ARCHITECTURE.md) maßgeblich. Die Phase legt den Bedarf je Item und Qualität fest. Steps verteilen ihn. Manueller Fortschritt reduziert den Restbedarf. Der Bestand dient dem Vergleich. Ein unbekannter Bestand muss auch bei der Berechnung der Fehlmenge erkennbar bleiben. Als erste Planungsentscheidung empfiehlt sich die Auswahl der anrechenbaren Quellen pro Projekt, insbesondere der FC-Truhe.

Phase 2 wurde nicht begonnen. Projektverwaltung, Editor, Import und Built-ins bleiben den vorgesehenen Phasen vorbehalten.

## Quellstand und Nachweise

| Pfad | Aufgabe |
|---|---|
| `src/ProjectTracker` | Einstiegspunkt, IPC, Diagnose und Einstellungen |
| `src/ProjectTracker.Core` | Decoder, Bestände, Sitzungszustand und Cache |
| `tests/ProjectTracker.Tests` | Synthetische Prüfungen ohne Spielclient |
| `build/Package.ps1` | Paket und Repository-Manifest |
| `.github/workflows/build.yml` | CI und freigegebene Distribution |

Wichtige Commits sind [937d56e](https://github.com/InvaliderName/ffxiv-project-tracker/commit/937d56e8d0bbdc6f88f204d66aacf9d97877f746) für das Fundament, [eabeda4](https://github.com/InvaliderName/ffxiv-project-tracker/commit/eabeda463f5daad37383158c45c76d289b4f475b) für das erste Release, [664b0a0](https://github.com/InvaliderName/ffxiv-project-tracker/commit/664b0a01584a13c49e7232363bd9d4ff9046de88) für die IPC-Korrektur und [e835e30](https://github.com/InvaliderName/ffxiv-project-tracker/commit/e835e300ee091d46f695d0c04fe96c51abaaab62) für den letzten dokumentierten Ingame-Test.
