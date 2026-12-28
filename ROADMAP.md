# Roadmap

## Phase 1 – Technisches Fundament, Kernfunktionalität abgenommen

[Abschlussbericht Phase 1](PHASE_1_ABSCHLUSS.md) · Kernfunktionalität abgenommen. Restprüfungen bleiben in KNOWN_ISSUES.md.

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
- [x] Itemauswahl und unveränderten Inventarcache beim Update auf 0.2.0.0 bestätigt
- [ ] Verbleibende Ingame-Prüfungen nachholen

## Phase 2 – Generische Kernlogik, Kernfunktionalität formal abgenommen

[Abschlussbericht Phase 2](PHASE_2_ABSCHLUSS.md) · Testversion 0.2.0.0 veröffentlicht. Phase 3 nicht begonnen.

- [x] Presets, Entwurf, stabile IDs, Validierung und zentrale Verteilung
- [x] Projekte, Auswahlinstanzen, projektweite Phasen und manuelle Fortschrittspflege
- [x] Gemeinsame Bestandszuteilung je Projekt, Qualitätsregeln und Quellenauswahl
- [x] Lokale Versionen, unabhängige Projektkopien, Archiv, Reset, Sicherung und Migration
- [x] Technische Testansicht und automatisierte Kernprüfungen
- [x] Testrelease über das bestehende Repository, 116 Prüfungen bestanden, öffentliche Downloads verifiziert
- [x] Wiederverbindung nach Update und Anzeige des Testentwurfs im Spiel bestätigt
- [x] Preset gespeichert, Überverteilung abgelehnt und Erhalt von Entwurf und gespeicherter Version geprüft
- [x] Teilverteilung gespeichert, Projekt mit zwei Instanzen erstellt und Qualitätsvorrang ohne FC-Truhe bestätigt
- [x] Zuschalten und Speichern der FC-Truhe ohne doppelte Anrechnung geprüft
- [x] Getrennten Instanzfortschritt und unverteilten Restbedarf nach dem letzten Step geprüft
- [x] Manuellen Phasenabschluss und Wiederöffnen mit Erhalt der erledigten Steps im Spiel geprüft
- [x] Automatisches Wiederöffnen einer Phase über einen materialfreien Step im Spiel geprüft
- [x] Bearbeitung unter Inactive, Archivsperre und Rückkehr zu Active mit erhaltenem Fortschritt im Spiel geprüft
- [x] Preset-Version, Projektstatus, Instanzfortschritt, Inventarquellen und Restbedarf nach dem Neuladen des Plugins im Spiel geprüft
- [x] Mengenänderung von v3 auf v6 im Spiel übernommen und Erhalt des Step-Fortschritts sowie Restbedarf beider Instanzen geprüft
- [x] Reset abgebrochen und bestätigt, Migrations- und Reset-Sicherungen lokal auf Inhalt und Prüfsumme geprüft
- [x] Entfernen eines Steps von v6 auf v8 im Spiel geprüft und Fortschritt sowie Step-IDs mit der Migrationssicherung abgeglichen
- [x] Vorlage dupliziert und Original gelöscht. Bestehendes Projekt mit Fortschritt und Materialberechnung im Spiel weiterverwendet.
- [x] Projektansicht mit Cache bei Ausfall und Rückkehr von Allagan Tools geprüft (Block 4)
- [ ] Projektansicht ohne Anbieter und ohne Cache in einer unbenutzten Umgebung prüfen
- [ ] Projektdaten nach vollständigem Spielneustart prüfen
- [x] Formale Abnahme der Kernfunktionalität und durchgeführten Funktionstests am 16.12.2026

## Phase 2.5 – Recherche am 16.12.2026 formal abgenommen

- [x] [Datenquellen, Lizenzen, Machbarkeit, Risiken und Editorfolgen](PHASE_2_5_RECHERCHE.md) untersucht
- [x] Kernschritt mit Mounts und Jobleveln beschlossen. Native Inventarerfassung zurückgestellt.

## Phase 2.6 – technisch abgenommen am 17.12.2026

- [x] Typisierte Zustandsziele, gemischte Steps, historische Abschlüsse und persistente Ausnahmen
- [x] Mount- und Jobabfragen über Dalamud, keine XP-Erfassung
- [x] Rollen und Bindungen im Kern, lokaler Entwurf und Drei-Wege-Vergleich mit Konflikten
- [x] Dateihülle 2, geprüfte Sicherungen, Schema-1-Leser, erweiterte technische Testansicht
- [x] 184 lokale Prüfungen einschließlich 116 bisheriger Prüfungen
- [x] [Testversion 0.2.6.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.2.6.0) veröffentlicht, 184 Prüfungen auf Windows und beide öffentlichen Downloads verifiziert
- [x] Aktives Projekt v8 nach Update mit unverändertem Fortschritt, Quellen und Materialwerten im Spiel geöffnet
- [x] Bereits freigeschaltetes Mount im Spiel erkannt und gespeicherten Phasenabschluss ohne manuelle Ausnahme geprüft
- [x] Nicht freigeschaltetes Mount im Spiel als unerfüllt erkannt, kein Abschluss gespeichert
- [x] Gleichzeitige Auswertung von fünf Jobzielen im Spiel und gespeicherten Phasenabschluss ohne manuelle Ausnahme geprüft
- [x] Fünf Level abgeglichen und gespeicherte Sperre nach Wiederöffnen und Aktualisieren der Zielphase geprüft
- [x] Phasensperre nach Plugin-Neustart und erneuten automatischen Abschluss nach Lösen der Sperre im Spiel geprüft
- [x] Einzelziel bei unverändertem Messwert offen gehalten und erneuten Abschluss nach Rückkehr zur Automatik geprüft
- [x] Reset mit Phasen- und Einzelzielsperre, geprüfter Sicherung und automatischem Neuabschluss bestätigt
- [x] Ausbleibenden automatischen Abschluss unter Inactive und Archived, Archivsperre und Neuabschluss unter Active im Spiel geprüft
- [x] Joblevel und beide Mount-Zustände ohne Allagan Tools bei Cached-Inventar im Spiel geprüft
- [x] Lokale Mengenänderung am Altprojekt, Fortschrittserhalt und Sicherung beim Wechsel auf Hülle 2 geprüft
- [x] Lokalen Materialbedarf und Step-Fortschritt nach Plugin-Neustart im Spiel bestätigt
- [x] Lokale Umbenennung, zusätzlichen Step und Mengenänderung mit zweitem Projekt und gemeinsamer Vorlage verglichen
- [x] Mengenkonflikt im Spiel mit „Vorlage wählen“ und „Lokal behalten“ gelöst, lokalen Step und beide Migrationssicherungen geprüft
- [x] [Abschlussbericht mit Ingame-Testmatrix](PHASE_2_6_ABSCHLUSS.md) erstellt. 9 Fälle bestätigt, 7 teilweise bestätigt und 4 offen.
- [x] Technische Abnahme erteilt. Offene Einzelprüfungen bleiben dokumentiert

## Phase 3 – 0.3.0.0 technisch abgenommen

- [x] [Diagnostik, 245 lokale und CI-Prüfungen sowie Abnahmematrix](PHASE_3_ABSCHLUSS.md)
- [x] Paket E · [Veröffentlichung und Prüfung beider Downloads](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50132266819)
- [x] Erststart und Sicherung der alten Projekt- und Vorlagendateien geprüft
- [x] Cached-Anzeige und Qualitätsmengen nach Update in Diagnostics abgeglichen
- [x] Automatische Wiederverbindung in Diagnostics mit unveränderten Qualitätsmengen geprüft
- [x] Freies Projekt ohne Vorlage erstellt und gespeicherten Stand mit Progress abgeglichen
- [x] Bedarf, Bestand und Fehlmenge in Materials mit Progress abgeglichen
- [x] Projektspezifische FC-Truhe mit gespeichertem Quellenwechsel und korrekter Fehlmenge geprüft
- [x] Gelbe Teilverteilung im Editor und Trennung vom gespeicherten Stand geprüft
- [x] Überverteilung abgelehnt, Korrektur gespeichert und einmalige Bestandsanrechnung in Progress geprüft
- [x] Instanz dupliziert und getrennten Fortschritt im Spiel und in der Projektdatei bestätigt
- [x] Unterschiedliche Phasenbedarfe und Steps in zwei Instanzen bei erhaltenem Fortschritt gespeichert und geprüft
- [x] Instanzen nachträglich gruppiert und Erhalt der individuellen Strukturen und des Fortschritts geprüft
- [x] [Ingame-Testlauf bis zum Neustart am 20.12.2026](PHASE_3_BLOCK_5_6.md) · 29 von 32 Fällen bestätigt
- [ ] Fall 13 nach UI-Korrektur und Fälle 17 und 25 in frischer Umgebung nachprüfen
- [x] Technische Abnahme durch den Auftraggeber. Visuelle Prüfung mit Phase 3.1
- [ ] Bei der UI-Konzeption die Sprache der gesamten Oberfläche festlegen. Zur Wahl stehen durchgehend Deutsch, durchgehend Englisch oder automatische Anpassung an die Spielsprache.

[Core-Redesign, UI und Editor](PHASE_3_PROGRESS.md) umfassen eigenständige Instanzen, Synchronisierungsgruppen, Strukturfusion, vererbbare Automatik, Diagnostik und Distribution. Die folgenden Punkte beschreiben die weitere Planung.

- [x] Paket D · Editor und Verwaltung · 235 lokale Prüfungen

- [x] Paket C · Projektansichten und Materialfilter · 228 lokale Prüfungen

- [x] Paket B · Navigation und Fenster · 224 lokale Prüfungen

- [x] Paket A · Core und Regression · 220 lokale Prüfungen

3. Benutzeroberfläche und vollständiger Preset-Editor einschließlich Suche, Validierung und visueller Verteilung. Einzelne Projekte unabhängig bearbeiten und umbenennen können. Instanzen im Preset benennen und ihre Namen beim Erstellen oder Bearbeiten eines Projekts individuell anpassen können. Die Oberfläche soll das Bearbeiten eines Projekts, das Ändern der Vorlage und das Anlegen eines weiteren Projekts klar unterscheiden.
4. Clipboard-Import mit Vorschau sowie Import und Export von Presets.
5. Einfache manuell erstellte Presets testen und Bedienung verbessern.
6. Erst jetzt Built-ins erstellen. Zodiac möglichst mit dem eigenen Editor anlegen, exportieren und integrieren. Fehlende generische Fähigkeiten zuerst untersuchen.

Spätere Optionen ohne Implementierungsfreigabe umfassen wiederholbare Projekte, weitere Anforderungstypen, automatische Erkennung, Kosten, weitere Inventarquellen, projektübergreifende Planung und Synchronisierung.

## Phase 3.1 – implementiert, Abnahme offen

[Entwicklungsbericht](PHASE_3_1_ABSCHLUSS.md) · [Manuelle Abnahme](PHASE_3_1_TESTSTATUS.md)

Phase 3 technisch abgenommen. Verbindlich ist der [Arbeitsstand](PHASE_3_1_PROGRESS.md). In 3.1 bleibt der Restbedarf maßgeblich. Zurückgestellt bleiben Compact Tracker, Herkunftsnachweise, neue Berechnungsmodelle, Anforderungen, Datenprovider und Inventarschnittstellen, zusätzliche Automatik, neue Synchronisierungsfunktionen, Import/Export, integrierte Presets und Phase 4.

## Später – Materialübersicht

Geplant am 19.12.2026. Die aktuelle [Restbedarfsansicht](README.md) und die [Abnahme von Fall 17](PHASE_3_TESTS.md) bleiben bis zur Umsetzung unverändert.

- **Name | Fortschritt | Fehlend** bilden die drei Spalten. Der Balken enthält die Mengen und den Prozentwert. Die separaten Spalten Required und Amount entfallen.
- Das Menü im Spaltenkopf **Fortschritt** bietet für Gesamtbedarf, gedeckte Menge und Prozentwert jeweils Filter und auf- oder absteigende Sortierung. Die bisherigen Filter für Name und Fehlmenge bleiben erhalten. Unbekannte Bestände weiterhin als unbekannt behandeln.
- **Beispiel Onyx** – Bei 300 Gesamtbedarf, 100 aus abgeschlossenen Schritten oder Phasen und 14 aus dem aktuellen Bestand zeigt der Balken **114 (100) / 300 · 38 %**. Es fehlen **186**. Die 100 sind in den 114 enthalten. Jede Menge gemäß [projektweiter Zuteilung](ARCHITECTURE.md) nur einmal anrechnen.
- Beim Überfahren des Balkens erklärt der Tooltip den Klammerwert und schlüsselt die 100 nach Quelle und Menge auf. Im Beispiel stammen 100 aus dem Schritt „Herstellung“ in der Phase „Verarbeitung“ der Instanz „Produktion“. Den aktuellen Bestandsanteil von 14 separat ausweisen.
- Die genaue Darstellung der Quellen bleibt offen. Instanznamen sind voraussichtlich gut unterscheidbar, Phasen- und Schrittnamen wiederholen sich eher. Bei der Gestaltung eine nach Instanz gruppierte Ansicht prüfen, die gleichnamige Einträge ohne lange Pfade unterscheidbar macht.

Phase 3.1 · UI-Korrektur 0.3.1.1 veröffentlicht und über den öffentlichen Kanal verifiziert. Ingame-Abnahme offen.

## Phase 3.2 · In Bearbeitung

[Arbeitsstand](PHASE_3_2_PROGRESS.md). Gruppentexte, individuelle Anforderungen, Matrix und Regressionstests. Zurückgestellt bleiben Custom Tasks, Umbau manueller Aufgaben, Teilfortschritt und Verbrauch, neue Ziele einschließlich Dungeons und Quests, Compact Tracker, Materialherkunft, projektweite Reservierung über Projektgrenzen, Import/Export, eingebaute Vorlagen und Phase 4.

A2 · Individuelle Anforderungen und B1 · Matrixmodell · Implementiert, lokal geprüft. Ingame offen.

B2 · Gruppenmatrix · Implementiert, lokal geprüft. Ingame offen.

C1 · Integration 0.3.2.0 · Implementiert, lokal geprüft. Ingame offen.

Phase 3.2 · Testversion 0.3.2.0 veröffentlicht. Sechs Ingame-Blöcke sowie technische und ergonomische Abnahme stehen aus.

UI Lab · Isolierte Designprobe, kein Phasenbeginn. Ingame-Vergleich offen.

## 3.3 · Editor und Gruppen

Die ImGuiLab-Oberfläche und die drei Gruppenbedienarten sind in den Tracker integriert. Ingame-Prüfung sowie fachliche und ergonomische Abnahme stehen aus. Phase 4 bleibt zurückgestellt.

3.3.1 · Veränderbare Seitenbreiten umgesetzt. Ingame-Abnahme offen.


## UI-Integration

Nach A und B zuerst Ingame-Vergleich und Zwischenabnahme. Danach C Funktionsintegration, D übrige Fenster und E Regression und Abnahme. [Prüfplan](UI_LAB_TESTPLAN.md).


0.3.3.3 · Anpassung der Dichte für die Zwischenabnahme B umgesetzt. Keine Freigabe der folgenden Arbeitspakete.

## Window Management · im geprüften Umfang abgenommen

Nach dem ersten Durchlauf mit 0.3.3.4 bestätigte der Nutzer am 27.12.2026 die vier Korrekturen in 0.3.3.5. [Abnahme und offene Nachweise](WINDOW_MANAGEMENT_TESTPLAN.md#nutzerabnahme-0335). Kein bestätigter Abnahmeblocker.

## UI Refinement · 0.3.4.0 veröffentlicht, Nutzerabnahme offen

Freigegeben am 27.12.2026. [Plan und Zwischenabnahmen](UI_REFINEMENT_PROGRESS.md) · [Nutzerabnahme](UI_REFINEMENT_TESTPLAN.md).

- WM-17 · Feste Spalten und gegliederte Einstellungen im Lab freigegeben und übernommen.
- Entwurfsschutz für X, Abbrechen und angenommenes Escape integriert. Nutzerprüfung offen.
- WM-08 · Direktwahl entfernt. Seitenleiste und Popover bleiben erhalten.

Library Navigation bleibt separat und ungestartet.

## Finale UI-Integration · 0.3.5.0 veröffentlicht

[Stand und Abnahme](UI_INTEGRATION_PROGRESS.md). Die neue Lab-Referenz löst frühere UI-Zwischenstände ab. Kombinierte Abnahme bis 0.3.5.2 abgeschlossen, Gestaltung freigegeben. Drei Befunde in 0.3.5.3 korrigiert, [Hotfix und UI-Integration](UI_INTEGRATION_HOTFIX_TESTPLAN.md) am 28.12.2026 nutzerseitig abgenommen. Weitere Planung siehe Integrated Edit Mode und Library Navigation.

### Detailanpassungen 0.3.5.4

Direkte Eingabefelder und Beschreibungen im Kopf umgesetzt. [D-01](UI_INTEGRATION_DETAILS_TESTPLAN.md) am 28.12.2026 mit UX-Anmerkung zum Zeilenumbruch abgenommen. Keine Folgephase begonnen.

0.3.5.5 · Umbruch im Kopf umgesetzt. [D-02](UI_INTEGRATION_DETAILS_TESTPLAN.md#d-02) bestanden. Der sporadische Fensterfokus bleibt separat in KNOWN_ISSUES erfasst.

## Integrated Edit Mode und Library Navigation

Freigegeben, [Arbeitsstand](WORKSPACE_PROGRESS.md). Frühere Planungen zur optionalen Navigation sind abgelöst. Die native Library aus ImGuiLab 0.2.1.0 wurde am 28.12.2026 vollständig freigegeben.

Paket B umgesetzt. Gemeinsame Bibliothek, vertikale Ordner, Drag & Drop, Keep Library Open und bestehende Pop-outs. Paket C technisch geprüft und [0.3.6.0 veröffentlicht](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.6.0). [Gemeinsamer Nutzerablauf](WORKSPACE_TESTPLAN.md) für 0.3.6.0 abgeschlossen. Integrated Edit Mode und Library Navigation am 28.12.2026 nutzerseitig abgenommen.

[0.3.6.1 veröffentlicht](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.6.1) · Bibliotheksaktion, Rückkehr zum Arbeitsbereich und native Titelleistenflächen umgesetzt. [Hotfix-Nutzerprüfung](WORKSPACE_HOTFIX_TESTPLAN.md) offen.
