# Changelog

## 0.3.9.1 – 2027-01-01

- UI-01 · Meldungen zu Vorlagenimport und -export verschwinden nach etwa zehn Sekunden automatisch und lassen sich vorher schließen.
- UI-02 · Pro Aktion erscheint eine einzelne Dalamud-Meldung, auch bei mehreren geöffneten Tracker-Fenstern.

[Nutzerabnahme](docs/archive/exchange/EXCHANGE_TESTPLAN.md) am 01.01.2027 ohne Abweichungen abgeschlossen. Die aktive Feature-Entwicklung pausiert auf unbestimmte Zeit.

## 0.3.9.0 – 2027-01-01

- Versionierter, komprimierter Austausch vollständiger Vorlagendefinitionen mit unabhängigen Kopien und Prüfung vor dem Speichern.
- Rechtsklick auf eine Vorlage zum Export in die Zwischenablage. Import unter Vorlagen → Eigene mit automatischem Namenszusatz bei Konflikten.

## 0.3.8.1 – 2027-01-01

- In Materialien lassen sich beide Spaltentrenner unabhängig verschieben. Die Grenze zwischen Fortschritt und Fehlend verändert nur die angrenzenden Spalten.
- Alle drei Überschriften und die Fehlmengen sind in der aktuellen Spaltenbreite zentriert. Materialnamen bleiben linksbündig.

## 0.3.8.0 – 2026-12-28

- Materialien zeigen den Gesamtbedarf einschließlich abgeschlossener Anteile. Grün markiert Abschlüsse, Gelb zugeteilten Bestand, Rot Fehlmengen und Grau unbekannten Bestand.
- Herkunft nach Instanz, Phase und Step beim Überfahren des Balkens. Lange Listen mit Bild auf/ab durchblättern.
- Gesamtbedarf, Deckung und Deckung in Prozent filtern und sortieren. Die manuelle Erfassung bleibt direkt in der Materialspalte erreichbar.

## 0.3.7.0 – 2026-12-28

Der Nutzer hat [F-01 bis F-03](docs/archive/tasks/FUNCTIONS_TESTPLAN.md) am 28.12.2026 ohne Abweichungen bestanden.

- Projektweise zwischen Allagan Tools und selbst erfasstem NQ/HQ-Bestand wählen. Manuelle Mengen unter Materialien bearbeiten oder als unbekannt markieren.
- Eigene Aufgaben mit Checkbox oder manuellem Zähler in Phasen und Steps. Synchronisierung teilt die Definition, jede Instanz behält ihren Fortschritt.
- Manueller Step-Abschluss bleibt eine getrennte Bedingung. Bei geringerem Ziel werden höhere Zähler begrenzt. Projektkopien übernehmen einen unabhängigen manuellen Bestand. Reset behält den Bestand.

## 0.3.6.1 – 2026-12-28

[HF-01 und HF-02](docs/archive/workspace/WORKSPACE_HOTFIX_TESTPLAN.md) am 28.12.2026 nutzerseitig bestanden. Die Korrekturen an Navigation und Titelleiste sind abgenommen.

- Bibliothek öffnet den zuletzt verwendeten Bereich ohne Ansichtswechsel. Arbeitsbereich kehrt aus Einstellungen und Diagnose zum aktuellen Projekt oder zur Vorlage zurück.
- Bei rechts nebeneinander angeordneten Titelleistenbuttons überlappen sich die regulären Trefferflächen von Einklappen und Schließen nicht mehr.

## 0.3.6.0 – 2026-12-28

- Projekte und Vorlagen öffnen eine gemeinsame Bibliothek. Einträge und Ordner lassen sich ziehen. „Bibliothek offen lassen“ ersetzt die optionale Navigation. Separate Projektfenster und Wiederherstellung bleiben verfügbar.
- Bearbeiten nutzt das aktuelle Haupt- oder Projektfenster. Wechsel mit geändertem Entwurf warten auf Speichern oder Verwerfen.

## 0.3.5.5 – 2026-12-28

- Beschreibungen im Projekt- und Vorlagenkopf nutzen bis zu drei Zeilen bei gleicher Kopfhöhe. Lange Wörter umbrechen, bei Überlänge bleibt der vollständige Text im Tooltip.

## 0.3.5.4 – 2026-12-28

- Name und Beschreibung sind in beiden Editoren sofort bearbeitbar. Speichern und Verwerfen gelten weiterhin für den gesamten Entwurf.
- Projekt- und Vorlagenkopf zeigen die Beschreibung im freien Bereich mit vollständigem Text im Tooltip. Die bisherige eigene Zeile entfällt.

## 0.3.5.3 – 2026-12-28 (Hotfix)

- Unterdialoge erhalten beim Öffnen und bei Fokuswechsel zum blockierten Elternfenster gezielt den Fokus. Damit greift die bestehende Escape-Behandlung im Dialog.
- Die Materialansicht unterstützt dieselben Sternmuster wie die Item-Auswahl, auch in Kombination mit Filtern und Sortierung.

## 0.3.5.2 – 2026-12-28 (Testversion)

- UI-INT-01 · Bearbeiten hält Name und Beschreibung im Projekt- und Vorlageneditor nach dem Loslassen der Maustaste offen. Titel und Aktionsleiste verarbeiten den Klick getrennt.

## 0.3.5.1 – 2026-12-27 (Testversion)

- Pop-out, Einstellungen und Bearbeiten folgen der Höhe von Ziele aktualisieren. Bestandsstatus links am Projektfortschritt ausgerichtet.
- Instanzen, Phasen und Anforderungen haben getrennten Platz für Balken und Zahlen. Bei sehr schmalen Zeilen bleiben die Zahlen sichtbar.

## 0.3.5.0 – 2026-12-27 (Testversion)

- Neue native Oberfläche auf Basis der freigegebenen ImGuiLab-Probe mit integrierten Haken, Inline-Notizen und Materialanteilen. Ansicht bündelt das Aufklappen. Phasenbedarf bearbeiten zeigt die Gesamtmengen im Editor.
- Sections wechselt ab 880 logischen Inhaltspixeln auf zwei feste Spalten. Einstellungen und Gruppen verwenden kompakte Auswahlzeilen.

## 0.3.4.0 – 2026-12-27 (Testversion)

- Sections mit festen Spalten, gruppierte Einstellungen mit sichtbaren Abhängigkeiten, gemeinsame Dialogüberschriften, breitere Suche und lesbare lange Materialnamen per Hover.
- Entwurfsschutz für Projekt- und Vorlageneditor, kompakte Anforderungsmenüs und Gruppenpfade. Direktwahl entfällt. Alte numerische Auswahlwerte verwenden die Seitenleiste.
- UI Refinement · Unterstrichene Lab-Tabs, kompakter Projektkopf, Instanzfortschritt und ruhigere Fortschrittszeilen ohne Gruppenlisten.

## 0.3.3.5 – 2026-12-26 (Testversion)

**Abnahme vom 27.12.2026** · Window Management im [geprüften Umfang](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md#nutzerabnahme-0335) abgenommen. Alle vier Korrekturen nutzerseitig bestätigt. Kein neuer Build.

- WM-21 · Aktive Dialoge nutzen Dalamuds Fensterverwaltung für Escape. Ein zweites Schließsignal kann den übergeordneten Entwurf nicht mit schließen.
- WM-05/07 · Skalierten Materialinhalt auf volle Pixel aufrunden und neue Materialauswahlen oben beginnen lassen.
- WM-17 · Bei wenig Resthöhe bleiben Instanzdetails, Baum, Editor und Materialtabelle über den äußeren Scrollbereich erreichbar.

## 0.3.3.4 – 2026-12-23 (Testversion)

- Fensterzustände getrennt, kompakte Dialoge inhaltsabhängig dimensioniert, Öffnen und Rückkehr zum Aufrufer zentralisiert.

- Window Management · Schlüssel, Größenklassen und Fokusmodell mit Regressionstests vorbereitet.

## 0.3.3.3 – 2026-12-22 (Testversion)

- Drei globale Darstellungsdichten mit Compact als Standard, kompakter Projektkopf und zusammengefasste Werkzeuge bei ausreichender Breite.

## 0.3.3.2 – 2026-12-22 (Testversion)

- ImGuiLab-Integration A/B mit gemeinsamen Tabs, Titelkarten, Instanzliste, Strukturzeilen und Gruppenindikatoren. Zwischenabnahme offen.

## 0.3.3.1 – 2026-12-21 (Testversion)

- Instanzliste und Gruppenleiste unabhängig per Ziehen anpassen und per Doppelklick zurücksetzen.

- UI Lab · Instanzkarten und Mitgliedersuche ohne Jobkürzel. In schmalen Fenstern wechselt die Instanzauswahl in den Editor.

- UI Lab 0.1.0.0 als gesonderte ImGui-Designprobe und separates Build-Artefakt ergänzt.

## 0.3.3.0 – 2026-12-21 (Testversion)

- Project Tracker · ImGuiLab-Ansichten, schmale Instanzleiste, Suche und Gruppenwahl im Editor per Seitenleiste, Popover oder Direktwahl. Die Matrix entfällt.

## 0.3.2.0 – 2026-12-21 (Phase-3.2-Test)

- C1 · Integration 0.3.2.0 · Beim Verbinden abweichende Werte prüfen. Individuelle Ausnahmen bleiben erhalten. Die Mengenanzeige in Materials ist größer.

- B2 · Gruppenmatrix · Über den Matrizen gemeinsam nach Struktur oder Gruppe sortieren. Die zweite Zeile zeigt die Herkunft. G-Nummern gelten pro Ebene. Gruppen über die Überschrift verwalten. Löschen löst alle Mitgliedschaften dieser Gruppe.

- A2 · Individuelle Anforderungen und B1 · Matrixmodell · [=] Gemeinsam und [•] Individuell im Material- und Zielpicker wählen oder direkt an einer Zeile umschalten. Vor der Übernahme abweichende Werte prüfen. Individuelle Ausnahmen bleiben bei der Bestätigung erhalten. Der Phasenbedarf bleibt nach dem Entfernen einer Zuweisung bestehen.

- Gruppierte Phasen und Steps übernehmen Namens- und Beschreibungsänderungen. Instanztexte bleiben lokal.

## 0.3.1.1 – 2026-12-20 (Phase-3.1-Test)

- Projektkopf mit Statusmarken, kurze rechtsbündige Balken neben den Namen, abgestufte Phasen und Schritte sowie Instanzkarten im Hybridlayout. Der Editor nutzt dieselbe Gliederung und zeigt die Verteilung nur bei Material an.

## 0.3.1.0 – 2026-12-20 (Phase-3.1-Test)

- P31-F3 Testplan und Entwicklungsbericht · Testplan und Entwicklungsbericht dokumentiert.

- P31-F2 Vergleich und Regression · Lokale Änderungen im Vorlagenvergleich separat einsehbar, Entwurfsname live geprüft und Sortierrichtung aller vier Kriterien abgesichert.

- P31-F1 Release-Kandidat 0.3.1.0 · Version 0.3.1.0, lesbarere Balken und Test der geerbten Layoutoption.

- P31-E Lokalisierung, Fokus und Spieldaten · Sprachkatalog DE und EN, einmaliger Fokus, lokale Anzeigenamen, Diagnosen und Einstellungen umgesetzt.

- P31-D Gruppenmatrix und Konfliktvorschau · Vier klappbare Bereiche, Fusionsfolgen aus Preview, Typwerte im Dreifachvergleich und laufende Validierung umgesetzt.

- P31-C Materialien und Navigation · Zweispaltige Materialansicht mit Suche, vier Sortierkriterien, Richtung, Zahlenfiltern und Reset sowie Hervorhebung der Navigation umgesetzt.

- P31-B Layouts und Editor · Globale Layoutwahl, gemeinsamer Instanzrenderer und rechts angeordnete Editoraktionen implementiert.

- P31-A Designsystem und Referenz · Theme, gemeinsame Buttons und Sprachfallback implementiert.

## 0.3.0.0 – 2026-12-17 (Phase-3-Test)

- P3-E2 Stabile Zuordnung nach Umbenennung – Merge Structures bevorzugt bestehende Zuordnungen vor der Namenssuche.

- P3-E1 Diagnose und Paketprüfung – Ein konsistenter Diagnosebericht mit Positivliste für technische Felder unterstützt Anzeige, Zwischenablage und Dateiexport.

- P3-D Editor und Verwaltung – Leere Projekte, Projekte aus Vorlagen, Save as Preset, lokale Entwürfe und Versionsvergleich sind verfügbar.

- P3-D1 Gemeinsamer Editor – Projekt und Preset verwenden denselben Hierarchiebaum mit einem isolierten Entwurf.

- P3-C Projektansichten und Materialfilter – Progress und Materials nutzen eine gemeinsame Zuteilung.

- P3-B Navigation und Fenster – Projects, Presets, Settings und Diagnostics teilen die Fenstersteuerung.

- P3-A Core und Regression – Unabhängige Instanzen, Gruppen, Fusionsvorschau und vererbbare Zielauswertung sind im Core umgesetzt.

- P3-A1 Instanzmodell und Synchronisierung – Schema 2 ordnet jede Phase genau einer Instanz über Target zu.

## 0.2.6.0 – 2026-12-16 (Phase-2.6-Test)

- Phase 2.6 ergänzt Mount-Freischaltungen und Joblevel mit getrennten Zustandsdaten, technischen Such- und Testfunktionen und automatischen Abschlüssen für Active.
- Manuelle Ausnahmen, Sperren nach Wiederöffnen, Bestätigung offener Ziele und erweiterter Reset. Gemischte Phasen prüfen jetzt zusätzlich sämtliche Pflichtziele.
- Unabhängige Projektentwürfe, Rollen, Drei-Wege-Vergleich, explizite Konfliktauflösung und geprüfte Sicherung beim ersten Schreiben von Schema 1 in Hülle 2.
- Phase 2.5 formal abgenommen. Keine Änderung der Inventar-IPC.

- Dokumentation vom 16.12.2026 – Phase 2 formal abgenommen und [Phase 2.5](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) als Recherche abgeschlossen. Keine Änderungen an Plugin, Datenformaten oder Abhängigkeiten.

## 0.2.0.0 – 2026-12-15 (Phase-2-Test)

- Generische Presets mit unabhängigen Entwürfen, Versionshistorie, gesammelter Validierung und zentraler Step-Verteilung.
- Charaktergebundene Projekte mit eigenen Strukturkopien, Instanzen, einmaligen Phasen, manueller Fortschrittspflege, Zuständen und Wiederherstellung aus dem Archiv.
- Projektweite Bestandszuteilung mit Qualitätsvorrang, Teilansichten, optionaler FC-Truhe und je Projekt ausschließbaren Ownern im Kern.
- Getrennte atomare Speicherung mit Prüfsummen, Rücksetz- und Migrationssicherungen sowie Versionsvergleich.
- Technische Testansicht unter /ptracker mit synthetischem Entwurf, Mengenbearbeitung, Projekten, Quellen, Reset-Bestätigung und Versionsübernahme.

## 0.1.0.1 – 2026-12-15 (Phase-1-Test)

- Leere IPC-Platzhalter ohne Owner werden übersprungen. Getrennte Diagnosen für Owner, Slot, Wertebereich und Mengen. Sechs zusätzliche Regressionstests.

- Einmaligen Auslöser des ersten Testreleases entfernt. Damals galt die inzwischen abgelöste separate Freigabepflicht.

## 0.1.0.0 – 2026-12-15 (Phase-1-Test)

### Hinzugefügt

- Wiederherstellung aus validierter Sicherung bei beschädigter oder fehlender Cache-Datei. Zusätzliche Prüfungen für unvollständige Antworten und fehlende Cache-Felder.

- Plugin-Grundgerüst für API 15, /ptracker, gespeicherte Itemauswahl und Diagnosefenster mit lokaler Namens- und ID-Suche.
- Optionaler Allagan-Tools-Adapter, Ereignisse und manuelle Aktualisierung. Aufschlüsselung nach Quelle, Owner, HQ und NQ.
- Validierung, Slot-Deduplizierung, charaktergetrennte Sicherung mit Current, Cached und Platzhalter.
- Automatisierte Kernprüfungen, CI-Workflow, Paketvalidierung und freigabepflichtige Distribution über einen Kanal.
- Architekturentscheidungen, Entwicklungsregeln und manuelle Testmatrix.
