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

[Implementierung und Tests](https://github.com/InvaliderName/ffxiv-project-tracker/commit/bf538d74d8ea768af2d10bbd1abde0124898b4f4) · [Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49677110046). GitHub Actions bestätigte 184 Prüfungen, Dalamud 15.0.4.3, 0 Warnungen, 0 Fehler und ein gültiges Paket 0.2.6.0. Das lokale Paket bestand ebenfalls die Manifest- und Strukturprüfung. Der [Release-Commit](https://github.com/InvaliderName/ffxiv-project-tracker/commit/e258027e17d365b5c7b4fd5d15f876613f6693b5) wurde im [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49677399431) mit allen 184 Prüfungen, 0 Warnungen und 0 Fehlern erneut gebaut. Der Workflow hat [v0.2.6.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.2.6.0) veröffentlicht und beide öffentlichen Downloads per SHA-256 verifiziert. Die GitHub-Release-Metadaten bestätigen die Prüfsummen. Kein zweiter Kanal und keine parallele Installation.

| Datei | SHA-256 |
|---|---|
| latest.zip | `83c0523d25e2a1ee640787006ca546ab25820431d4d98a830183a8d31cee0032` |
| repo.json | `3856898502d93f102a3e16d80204cd5cab881195849719a970e107367350e665` |

Der Anschluss bietet keinen direkten Start von workflow_dispatch. Wie bei Phase 2 erlaubte eine einmalige Bedingung im bestehenden Workflow nur den vorgesehenen Push auf main mit exakt passendem Repository, Vorgängercommit und Release-Text. Der Abschlusscommit stellt den bisherigen Workflow wieder her. Keine weiteren Veröffentlichungen freigegeben.

**Update:** Unter /xlplugins die vorhandene Installation aktualisieren. Die [bestehende Repository-URL](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json) bleibt identisch. Vorher die Ausgangswerte aus Test 1 notieren. Keine Installation oder Änderung der produktiven Daten durch den Entwicklungsauftrag vorgenommen.

## Ingame-Testmatrix – Abnahme läuft

Vor dem Update die Namen, Versionen, aktiven und archivierten Projekte, den Fortschritt und die Quellenauswahl notieren. Keine produktiven Dateien löschen. Für Änderungen nur Testprojekte verwenden.

| Nr. | Handlung | Erwartung |
|---|---|---|
| 1 | Update 0.2.0.0 → 0.2.6.0 | Teilbestätigung am 16.12.2026. Aktives Projekt v8 trotz gelöschter Vorlage geöffnet, Archiv gelistet. Onyx, Current, alle sechs Quellen und beide erledigten Steps in A erhalten. Any-Rest A 90, B 150, NQ fehlen 2, HQ fehlen 3. Beide Projektdateien noch in Hülle 1 mit gültigen Prüfsummen. Beim ersten Bearbeiten Wechsel auf Hülle 2 bestätigt. Beide Sicherungen der Revision 52 sind bytegleich und enthalten Hülle 1. Prüfsummen aller drei Dateien gültig. Projekt-ID, Charakter, Auswahl, Quellen, Status und Fortschritt stimmen überein. Vorlagen- und Archivinhalt sowie Offline-Cache noch separat prüfen. |
| 2 | Bereits bekanntes Mount als einziges Phasenziel | Im Spiel bestätigt – Current, Met, Automatic und Haken bei der Zielphase. Lokal ist die passende Phase als abgeschlossen gespeichert, ohne manuelle Ausnahme. |
| 3 | Noch nicht freigeschaltetes Mount wählen | Im Spiel bestätigt – Ist False, Current, Unmet, Automatic. Phase offen, lokal kein Abschluss und keine Ausnahme gespeichert. Besitz des unbenutzten Mount-Items nicht separat geprüft. |
| 4 | Aktiven Job mit Ziel auf aktuellem Level wählen | Aktiven Job und Level noch ausdrücklich mit dem Jobfenster abgleichen |
| 5 | Anderen Job auswählen | Mehrere nicht ausgerüstete Jobs gleichzeitig als Current angezeigt. Levelabgleich vom Nutzer bestätigt. Geteilter Index mit gesperrtem Job noch offen |
| 6 | Handwerker und Sammler wählen | Carpenter und Miner als Current und Met angezeigt. Levelabgleich vom Nutzer bestätigt |
| 7 | Limited Job wählen, falls möglich | Blue Mage liefert einen eigenen Wert unter dem des aktiven Handwerkers. Current und Met sowie Levelabgleich vom Nutzer bestätigt |
| 8 | Level-Sync aktivieren | echtes Level bleibt erhalten |
| 9 | Materialbeispiel um Mount, Jobziel oberhalb des Istwerts und manuelle Aufgabe ergänzen | Material-Steps allein schließen die Phase nicht |
| 10 | Alle Bedingungen erfüllen oder einzelnes offenes Ziel manuell bestätigen | Reine Zielphase mit fünf erfüllten Jobzielen abgeschlossen, lokal ohne manuelle Ausnahmen gespeichert. Gemischte Phase und manuelle Korrektur noch offen |
| 11 | Automatische Phase und automatischen Step öffnen | Zielphase im Spiel wieder geöffnet, gespeicherte Phasensperre geprüft. Automatischer Step separat offen |
| 12 | Aktualisieren und Plugin neu laden | Nach mehrfachem Aktualisieren blieb die Phase offen. Auch nach dem Neuladen des Plugins blieb die Phase mit aktiver Sperre offen. Im Spiel bestätigt. |
| 13 | Ziel offen halten, Abschnittssperre lösen, Ziel auf Automatisch zurückstellen | Im Spiel bestätigt. „Offen halten“ am Einzelziel verhinderte trotz gelöster Phasensperre den Abschluss. Der Istwert blieb sichtbar und unverändert. Nach „Automatisch“ schloss die Phase erneut. Lokal ist der Abschluss ohne Ausnahme gespeichert. |
| 14 | Reset abbrechen, dann bestätigen | Bestätigter Reset im Spiel erfolgreich. Sicherung mit offener Phase und zwei Sperren (Phase und Einzelziel), danach automatischer Abschluss ohne Ausnahmen. Beide Prüfsummen gültig, Definition, Auswahl, Status und Quellen unverändert. Abbruch in 0.2.6.0 noch separat prüfen. |
| 15 | Inactive, Archived und zurück zu Active | Im Spiel bestätigt. Nach Lösen der Sperre und Aktualisieren blieb die Phase unter Inactive offen. Unter Archived blieb sie offen und schreibgeschützt. Nach Rückkehr zu Active schloss sie automatisch. Lokal sind Active und der Abschluss ohne Ausnahme gespeichert. |
| 16 | Allagan Tools deaktivieren und Ziele aktualisieren | Im Spiel bestätigt. Bei deaktiviertem Allagan Tools blieb das Inventar auf Cached. Joblevel und beide Mount-Abfragen zeigten Current, das freigeschaltete Mount Met und das gesperrte Mount Unmet. |
| 17 | Plugin neu laden | Phasensperre nach Neustart bestätigt. Nach erneutem Laden des Plugins bestätigt der Nutzer auch den lokalen Onyx-Any-Bedarf und Fortschritt (320 Soll, 60 erledigt, 260 Rest). Weitere Ausnahmen, Zielabschlüsse und Cached bei Ausfall noch separat prüfen. |
| 18 | Projekt lokal umbenennen, Menge ändern und Step hinzufügen | Bestätigt. Onyx Any lokal von 150 auf 160 je Instanz geändert. Basis bleibt 150, Version 8, beide Steps erhalten. Soll 320, erledigt 60, Rest A 100 und B 160. Separater Vergleich zweier Projekte derselben Vorlage v1 bestätigt lokale Umbenennung und zusätzlichen leeren Step nur in A. Dritte Bearbeitung in A erhöht die Menge auf 170 je Instanz. Der leere Step bleibt erhalten. Basis, Vorlage und B bleiben bei 150. Die Bearbeitungssicherung enthält Revision 3 mit 150 und dem leeren Step. |
| 19 | Lokalen Step und separaten Vorlagen-Step ergänzen, Vorlagenmenge ändern und Update prüfen | beide Ergänzungen und neue Menge bleiben bei unabhängigen Änderungen erhalten |
| 20 | Dieselbe Menge lokal und in Vorlage verschieden ändern | Beide Entscheidungen bestätigt. Vorschau mit lokal 170 und Vorlage 200 ohne Überschreiben. Nach Übernahme v2 mit 200 Onyx Any je Instanz, lokalem Namen und unveränderter ID des lokalen Steps. Zweites Projekt blieb zunächst auf v1 mit 150. Migrationssicherung enthält v1 mit 170 und gültiger Prüfsumme. Im zweiten Projekt behielt „Lokal behalten“ beim Wechsel auf v2 die lokal eingestellten 180 je Instanz bei neuer Basis 200. Migrationssicherung v1 mit 180 und gültiger Prüfsumme geprüft. |

## Grenzen und Ausblick

Die [offenen Fälle](KNOWN_ISSUES.md) bleiben dokumentiert. Rollen sind eine synthetisch geprüfte Grundlage ohne Retainer- oder Schiffsdienst. Stock, Acquisition, Completion Counter, zusätzliche Collections, Desynthese, Währungen und native Inventare fehlen bewusst. Keine Hooks oder Automatisierung. Zur Entscheidung nach der Abnahme stehen die Darstellung der Konflikte, Umgang mit Sonderfällen beim Jobzugang und der Umfang des späteren Editors. Die Kernlogik ist für die praktische Prüfung bereit. Vor Phase 3 stehen gemeinsame Auswertung und gesonderte Freigabe.
