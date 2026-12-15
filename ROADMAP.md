# Roadmap

## Phase 1 – Technisches Fundament, Umsetzung abgeschlossen

[Abschlussbericht Phase 1](PHASE_1_ABSCHLUSS.md) · Kernfunktionen im Spiel bestätigt. Restprüfungen und formelle Abnahme offen. Phase 2 ist in Planung.

- [x] Lokales Git-Projekt, Lizenz, Regeln, Architektur und Testmatrix
- [x] Plugin, optionale IPC, Cache und Diagnose implementiert
- [x] Lokale Kompilierung, simulierte Kernprüfungen und Paketprüfung
- [x] Build- und Release-Workflow definiert
- [x] GitHub-Repository und erfolgreicher Actions-Lauf
- [x] Testrelease 0.1.0.0, 36 Prüfungen und öffentlicher Download mit Hashvergleich
- [x] Diagnosefenster 0.1.0.0 im Spiel geöffnet, Allagan Tools verbunden
- [x] Update auf 0.1.0.1, erfolgreicher Abruf mit Current, Itemanzeige und lokale Speicherung bestätigt
- [x] Wechsel auf Cached, Itemwechsel ohne Anbieter und Wiederherstellung nach vollständigem Spielneustart geprüft
- [x] Automatische Wiederverbindung nach Reaktivierung von Allagan Tools im Spiel bestätigt
- [x] Kristalltransfer vom Charakter zum Retainer mit unveränderter Summe im Cache geprüft
- [x] Custom Repository der installierten Version und automatische Aktualisierung beim Transfer bestätigt
- [x] HQ-/NQ-Mischbestand über Inventar, Retainer und FC-Truhe im Spiel geprüft
- [ ] Erhalt vorhandener Daten beim Update prüfen
- [ ] Verbleibende Ingame-Prüfungen und abschließende Abnahme

## Beschlossene Reihenfolge, noch nicht implementiert

2. Generische Kernlogik, Datenmodelle, Projektfortschritt, Materialberechnung und Persistenz.
3. Benutzeroberfläche und vollständiger Preset-Editor einschließlich Suche, Validierung und visueller Verteilung.
4. Clipboard-Import mit Vorschau sowie Import und Export von Presets.
5. Einfache manuell erstellte Presets testen und Bedienung verbessern.
6. Erst jetzt Built-ins erstellen. Zodiac möglichst mit dem eigenen Editor anlegen, exportieren und integrieren. Fehlende generische Fähigkeiten zuerst untersuchen.

Spätere Optionen ohne Implementierungsfreigabe umfassen wiederholbare Projekte, weitere Anforderungstypen, automatische Erkennung, Kosten, weitere Inventarquellen, projektübergreifende Planung und Synchronisierung.
