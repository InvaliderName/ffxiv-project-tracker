# 0.3.7.0 · Technischer Abschluss

[Entwicklungsstand](FUNCTIONS_PROGRESS.md) · [Bedienung](../history/README-0.3.9.1.md) · [Architektur](../../../ARCHITECTURE.md) · [Nutzerabnahme](FUNCTIONS_TESTPLAN.md)

| Paket | Ergebnis |
|---|---|
| A · b3808a6 | Der bisherige Schalter blockiert den automatischen Step-Abschluss. Sein Verhalten und die zugehörigen Step-Daten bleiben unverändert. |
| B · 45c3dbb | Eigene Aufgaben als manuell gepflegte Anforderungen mit Ziel 1 oder Zähler. Vorlagenvergleich, individuelle Ausnahmen, Gruppen und eigener Fortschritt je Instanz. |
| C · f133f8e | Projektspezifische Bestandsquelle mit Eingabe unter Materialien. Die bestehende Verteilung berücksichtigt jede Menge einmal. Keine automatische Abbuchung. |
| D | Zusammenspiel von Abschluss, Reset, Konfliktauflösung und Bestand geprüft. Alle drei Layouts verwenden dieselben Zeilen. Bestehende native Bedienelemente genügen. |

Die Definition enthält keine Projektzähler oder Bestände. Neue optionale Felder erfordern keine Datenkonvertierung. Ohne Modusfeld gilt Automatisch. Eine Projektkopie übernimmt einen eigenen Bestandsstand und keine Zähler. Bei Zielsenkung begrenzt der Tracker den Zähler, bei Erhöhung öffnet er betroffene Abschlüsse. Alte Clients können Dateien mit neuen Feldern nicht sicher laden. Keine produktiven Testdaten verwendet.

Lokal 586 Prüfungen bestanden (530 bisherige und 56 neue). API-Build und Prüfung des Pakets einschließlich Manifest erfolgreich. Kein manueller Ingame-Test durch Work.

[Release v0.3.7.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.7.0) veröffentlicht. Quellstand 11c73d2, Release-Commit 4daeb82. Der [Veröffentlichungslauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52333457015) bestätigt 586 Prüfungen, SDK-Build ohne Fehler oder Warnungen sowie Versionsprüfung und SHA-256-Abgleich beider öffentlichen Downloads mit den Release-Dateien.

SHA-256 von latest.zip `BB14BA1CBB08784A98F4D7ED805DE5603C133E4A29F583582FBD5A8B8458E615`.

## Nutzerabnahme am 28.12.2026

Der Nutzer hat [F-01 bis F-03](FUNCTIONS_TESTPLAN.md) vollständig ingame bestanden. Custom Tasks, manuelle Materialerfassung sowie Speicherung und Reset sind im vereinbarten Umfang abgenommen. Es wurden keine funktionalen Fehler oder Abweichungen gemeldet. Weitere manuelle Prüfungen sind nicht vorgesehen.
