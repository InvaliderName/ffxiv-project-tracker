# Phase 3 · Entwicklungsstand 17.12.2026

Ziel ist 0.3.0.0 mit unabhängigen Instanzen und regulärer Oberfläche. [Verbindlicher Funktionsumfang](PHASE_3_SCOPE.md). Vor Fortsetzung AGENTS.md und die dort genannten Dateien lesen. Ausgangsstand 3f507da178cf347dec759ea6e93d8dea72165fcc.

| Paket | Umfang | Stand |
|---|---|---|
| A | Instanzen, Gruppen, Fusion, Vererbung, Bedarf, Speicherung und Migration | In Bearbeitung |
| B | Navigation, Ordner, Fenster, Settings | Geplant |
| C | Progress, Materials, Icons, Filter und Bestandsstatus | Geplant |
| D | Gemeinsamer Editor, Verwaltung, Auswahl, Validierung und Abgleich | Geplant |
| E | Diagnostics, Regression, Dokumentation, Distribution und Abnahmematrix | Geplant |

## Checkpoint P3-00 · Vorbereitung

Phase 2.6 technisch abgenommen. Offene Ingame-Fälle bleiben in KNOWN_ISSUES.md. Kein Implementierungspaket abgeschlossen. Die 184 bisherigen Tests sind der Ausgangsstand. Für Phase 3 noch keine Prüfungen oder Freigabe zur Abnahme. Keine bekannten Abweichungen. Die bestehende Installation bleibt bis zum Release unverändert.

Nächster Schritt ist der Abgleich der Quellkopie und der Basistests, danach Paket A. Die Definition soll je Instanz eigene Phasen halten. Testprojekte und Vorlagen nur nach Sicherung aus dem aktiven Bestand nehmen. Konfiguration und Inventarcache erhalten.

Der jeweils letzte Abschnitt bezeichnet den gesicherten Stand. Den Commit über die Historie dieser Datei ermitteln.

## P3-A1 Instanzmodell und Synchronisierung

Schema 2 ordnet jede Phase genau einer Instanz über Target zu. Die Liste speichert die Reihenfolge je Eigentümer. Schema 1 bleibt für die bisherigen Regressionstests lesbar. Group steuert direkte Synchronisierung, Link die Zuordnung von Kindern. Structure erstellt isolierte Fusionsvorschauen. Bei überlappenden Gruppen ist vor der Fusion eine ausdrückliche Trennung erforderlich. Automatik gilt von der ersten aktivierten Ebene bis zum Ziel. Standalone trennt freie Projektdefinitionen von Vorlagen. Workspace.Prepare sichert und prüft die bisherigen Testdaten vor der Verwendung eines separaten Unterordners tracker-v3. Originale bleiben zusätzlich erhalten.

184 Bestandsprüfungen vor dem Umbau und 216 lokale Prüfungen danach bestanden. Plugin kompiliert. Keine Ingame-Prüfung.

Nächster Schritt: Grenzfälle der Fusion und Validierung testen und Paket A abschließen.
