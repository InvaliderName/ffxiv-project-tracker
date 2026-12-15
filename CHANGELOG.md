# Changelog

## Unreleased

- Dokumentation vom 16.12.2026 – Phase 2 formal abgenommen und [Phase 2.5](PHASE_2_5_RECHERCHE.md) als Recherche abgeschlossen. Keine Änderungen an Plugin, Datenformaten oder Abhängigkeiten.

## 0.2.0.0 – 2026-12-15 (Phase-2-Test)

- Generische Presets mit unabhängigen Entwürfen, Versionshistorie, gesammelter Validierung und zentraler Step-Verteilung.
- Charaktergebundene Projekte mit eigenen Strukturkopien, Instanzen, einmaligen Phasen, manueller Fortschrittspflege, Zuständen und Wiederherstellung aus dem Archiv.
- Projektweite Bestandszuteilung mit Qualitätsvorrang, Teilansichten, optionaler FC-Truhe und je Projekt ausschließbaren Ownern im Kern.
- Getrennte atomare Speicherung mit Prüfsummen, Rücksetz- und Migrationssicherungen sowie Versionsvergleich.
- Technische Testansicht unter /ptracker mit synthetischem Entwurf, Mengenbearbeitung, Projekten, Quellen, Reset-Bestätigung und Versionsübernahme.

## 0.1.0.1 – 2026-12-15 (Phase-1-Test)

- Leere IPC-Platzhalter ohne Owner werden übersprungen. Getrennte Diagnosen für Owner, Slot, Wertebereich und Mengen. Sechs zusätzliche Regressionstests.

- Einmaligen Auslöser des ersten Testreleases entfernt. Weitere Veröffentlichungen nur nach manueller Freigabe.

## 0.1.0.0 – 2026-12-15 (Phase-1-Test)

### Hinzugefügt

- Wiederherstellung aus validierter Sicherung bei beschädigter oder fehlender Cache-Datei. Zusätzliche Prüfungen für unvollständige Antworten und fehlende Cache-Felder.

- Plugin-Grundgerüst für API 15, /ptracker, gespeicherte Itemauswahl und Diagnosefenster mit lokaler Namens- und ID-Suche.
- Optionaler Allagan-Tools-Adapter, Ereignisse und manuelle Aktualisierung. Aufschlüsselung nach Quelle, Owner, HQ und NQ.
- Validierung, Slot-Deduplizierung, charaktergetrennte Sicherung mit Current, Cached und Platzhalter.
- Automatisierte Kernprüfungen, CI-Workflow, Paketvalidierung und freigabepflichtige Distribution über einen Kanal.
- Architekturentscheidungen, Entwicklungsregeln und manuelle Testmatrix.
