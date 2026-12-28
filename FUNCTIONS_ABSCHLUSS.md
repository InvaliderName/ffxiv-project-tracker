# 0.3.7.0 · Technischer Abschluss

[Entwicklungsstand](FUNCTIONS_PROGRESS.md) · [Bedienung](README.md) · [Architektur](ARCHITECTURE.md) · [Nutzerabnahme](FUNCTIONS_TESTPLAN.md)

| Paket | Ergebnis |
|---|---|
| A · b3808a6 | Der bisherige Schalter blockiert den automatischen Step-Abschluss. Sein Verhalten und die zugehörigen Step-Daten bleiben unverändert. |
| B · 45c3dbb | Eigene Aufgaben als manuell gepflegte Anforderungen mit Ziel 1 oder Zähler. Vorlagenvergleich, individuelle Ausnahmen, Gruppen und eigener Fortschritt je Instanz. |
| C · f133f8e | Projektspezifische Bestandsquelle mit Eingabe unter Materialien. Die bestehende Verteilung berücksichtigt jede Menge einmal. Keine automatische Abbuchung. |
| D | Zusammenspiel von Abschluss, Reset, Konfliktauflösung und Bestand geprüft. Alle drei Layouts verwenden dieselben Zeilen. Bestehende native Bedienelemente genügen. |

Die Definition enthält keine Projektzähler oder Bestände. Neue optionale Felder erfordern keine Datenkonvertierung. Ohne Modusfeld gilt Automatisch. Eine Projektkopie übernimmt einen eigenen Bestandsstand und keine Zähler. Bei Zielsenkung begrenzt der Tracker den Zähler, bei Erhöhung öffnet er betroffene Abschlüsse. Alte Clients können Dateien mit neuen Feldern nicht sicher laden. Keine produktiven Testdaten verwendet.

Lokal 586 Prüfungen bestanden (530 bisherige und 56 neue). API-Build und Prüfung des Pakets einschließlich Manifest erfolgreich. Kein manueller Ingame-Test durch Work. F-01 bis F-03 sind nutzerseitig offen.
