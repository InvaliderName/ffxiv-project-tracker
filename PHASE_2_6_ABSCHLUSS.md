# Phase 2.6 – Zustandsziele und lokale Projektänderungen

**16.12.2026 · Project Tracker 0.2.6.0 · Technische Testversion**

Phase 2.5 ist formal abgenommen. Phase 2.6 ist implementiert, die gemeinsame praktische Abnahme steht aus. Phase 3 wurde nicht begonnen.

## Umsetzung und Bedienung

- [Architektur](ARCHITECTURE.md) und [Schrittanleitung](README.md). /ptracker → Projekte (Test) → Presets → Leeres Test-Preset oder Materialbeispiel. Ziel suchen und der Phase oder einem Step hinzufügen. Änderungen speichern und Projekt erzeugen.
- Verbrauch nutzt unverändert die gemeinsame Materialberechnung. Manuelle Schritte bleiben erhalten. Mounts verwenden Lumina Mount.RowId und IUnlockState.IsMountUnlocked. Jobziele verwenden ClassJob.RowId, IPlayerState.GetClassJobLevel und bei gemeinsamem Index für abgeleitete Jobs zusätzlich eine Questprüfung. Keine EXP oder neue Plugin-Abhängigkeit.
- Observations bewertet nur referenzierte Ziele. Current kann automatisch abschließen. Cached und unbekannt allein nicht. Die Ausnahme für Cached-Inventarbestände bleibt bestehen. Aktive Projekte werden unabhängig vom geöffneten Fenster ausgewertet. Nur Active kann automatische Abschlüsse speichern. Inactive bleibt manuell bearbeitbar. Archived ist geschützt.
- Automatische Steps benötigen ausschließlich erfüllte Zustandsziele. Verbrauch oder eine manuelle Aufgabe benötigen einen bewussten Abschluss. Gemischte Phasen verlangen zusätzlich alle Step-Abschlüsse und vollständige Verbrauchsdeckung. Offene Zustandsziele beim manuellen Abschluss ausdrücklich bestätigen.
- Messwerte bleiben trotz Korrektur sichtbar. Historische Abschlüsse bleiben trotz Rückgang erhalten. Beim Wiederöffnen verhindert eine gespeicherte Sperre den sofortigen Neuabschluss. „Sperre lösen“ erlaubt ihn wieder. Reset entfernt sämtliche Fortschritte und Ausnahmen nach Sicherung. Erfüllte Spielzustände dürfen danach erneut abschließen.
- „Dieses Projekt bearbeiten“ trennt den lokalen Entwurf vom Preset. Drei-Wege-Vergleich aus Basis, lokaler Definition und neuer Vorlage. Konkurrenz, Löschung gegen Bearbeitung und betroffene Bindungen erfordern Entscheidungen. Die Vorschau zeigt Folgen für den Fortschritt. Bei unvereinbaren Teilentscheidungen ist eine Gesamtwahl nötig. Die technische Ansicht ist kein vollständiger Editor.
- Hülle 1 bleibt lesbar. Erst beim nächsten Schreiben entsteht Hülle 2 mit geprüfter Originalsicherung. Keine fachliche Versionsänderung durch reinen Formatwechsel. Inventarcache und Einstellungen bleiben im bisherigen Verzeichnis. Eigene Messwertdatei je Charakter. Rückkehr zu 0.2.0.0 nur mit passenden Sicherungen.

## Nachweise

Lokal mit Roslyn, .NET 10 und den installierten Dalamud-15.0.4.3-Referenzen kompiliert. 184 Prüfungen bestanden, davon 116 unveränderte Bestandsprüfungen und 68 neue. Die bisherigen Materialtests decken HQ/NQ vor Any, gemeinsamen Bestand, Quellen, projektweite und instanzbezogene Bedarfe, Cached und unbekannte Fehlmengen ab. Neue Tests nutzen synthetische Messwerte und temporäre Dateien. Sie prüfen unter anderem Ausnahme- und Abschlussregeln, gemeinsame Jobindizes, verwaiste Rollen, Schema-1-Lesen, Sicherungsinhalt, unbekannte Felder und Formate, Konflikte und isolierte Entwürfe. Der Unterbrechungstest simuliert eine liegengebliebene temporäre Datei, keinen Stromausfall.

[Implementierung und Tests](https://github.com/InvaliderName/ffxiv-project-tracker/commit/bf538d74d8ea768af2d10bbd1abde0124898b4f4) · [Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49677110046). GitHub Actions bestätigte 184 Prüfungen, Dalamud 15.0.4.3, 0 Warnungen, 0 Fehler und ein gültiges Paket 0.2.6.0. Das lokale Paket bestand ebenfalls die Manifest- und Strukturprüfung. Die Veröffentlichung wird separat verifiziert.

## Ingame-Testmatrix – alle Fälle offen

Vor dem Update die Namen, Versionen, aktiven und archivierten Projekte, den Fortschritt und die Quellenauswahl notieren. Keine produktiven Dateien löschen. Für Änderungen nur Testprojekte verwenden.

| Nr. | Handlung | Erwartung |
|---|---|---|
| 1 | In /xlplugins von 0.2.0.0 aktualisieren, vorhandene Projekte und Vorlagen öffnen | IDs, Versionen, Quellen, Fortschritt, Archiv, gelöschte Ursprungsvorlage und Cache bleiben nutzbar. Erstes Speichern erzeugt Sicherung |
| 2 | Bereits bekanntes Mount als einziges Phasenziel | Current, erfüllt, automatischer Abschluss |
| 3 | Unbekanntes Mount wählen | bei gültigem Nachweis nicht erfüllt. Itembesitz genügt nicht |
| 4 | Aktiven Job mit Ziel auf aktuellem Level wählen | Ist entspricht Jobfenster, Ziel erfüllt |
| 5 | Anderen Job auswählen | richtiges Level ohne Wechsel. Geteilten Index mit gesperrtem Job separat prüfen |
| 6 | Handwerker und Sammler wählen | individuelle Werte |
| 7 | Limited Job wählen, falls möglich | tatsächlicher Wert |
| 8 | Level-Sync aktivieren | echtes Level bleibt erhalten |
| 9 | Materialbeispiel um Mount, Jobziel oberhalb des Istwerts und manuelle Aufgabe ergänzen | Material-Steps allein schließen die Phase nicht |
| 10 | Alle Bedingungen erfüllen oder einzelnes offenes Ziel manuell bestätigen | Phase schließt, echte Messung bleibt sichtbar |
| 11 | Automatische Phase und automatischen Step öffnen | Fortschritt gezielt geöffnet, andere Steps erhalten |
| 12 | Aktualisieren und Plugin neu laden | kein sofortiger Wiederabschluss bei Sperre |
| 13 | Ziel offen halten, auf Automatisch zurückstellen, Abschnittssperre lösen | neue Bewertung mit aktuellem Nachweis |
| 14 | Reset abbrechen, dann bestätigen | Sicherung, keine Ausnahmen mehr. Reale Ziele können wieder schließen |
| 15 | Inactive, Archived und zurück zu Active | keine automatische Buchung in beiden passiven Zuständen, Archiv gesperrt, neue Auswertung beim Aktivieren |
| 16 | Allagan Tools deaktivieren und Ziele aktualisieren | Mount und Job unabhängig, Inventar ggf. Cached |
| 17 | Plugin neu laden | Projektänderungen, Ausnahmen und Abschlüsse erhalten. Bei Ausfall letzten Wert nur als Cached anzeigen |
| 18 | Projekt lokal umbenennen, Menge ändern und Step hinzufügen | Vorlage und andere Projekte unverändert |
| 19 | Lokalen Step und separaten Vorlagen-Step ergänzen, Vorlagenmenge ändern und Update prüfen | beide Ergänzungen und neue Menge bleiben bei unabhängigen Änderungen erhalten |
| 20 | Dieselbe Menge lokal und in Vorlage verschieden ändern | Konflikt, kein stilles Überschreiben, Auswahl je Konflikt und Sicherung vor Übernahme |

## Grenzen und Ausblick

Die [offenen Fälle](KNOWN_ISSUES.md) bleiben dokumentiert. Rollen sind eine synthetisch geprüfte Grundlage ohne Retainer- oder Schiffsdienst. Stock, Acquisition, Completion Counter, zusätzliche Collections, Desynthese, Währungen und native Inventare fehlen bewusst. Keine Hooks oder Automatisierung. Zur Entscheidung nach der Abnahme stehen die Darstellung der Konflikte, Umgang mit Sonderfällen beim Jobzugang und der Umfang des späteren Editors. Die Kernlogik ist für die praktische Prüfung bereit. Vor Phase 3 stehen gemeinsame Auswertung und gesonderte Freigabe.
