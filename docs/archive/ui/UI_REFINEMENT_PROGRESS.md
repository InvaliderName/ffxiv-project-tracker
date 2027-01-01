# UI Refinement · 27.12.2026

## Paket A · Abgleich und Plan

Tracker e2c10bc, abgenommenes Window Management 0.3.3.5. [ImGuiLab 6722894](https://github.com/InvaliderName/ImGuiLab/tree/6722894) ist die Quelle, nicht das ältere Muster unter src/ProjectTrackerUiLab im Tracker. Project-Tracker-Mix.html im Downloadordner lesend geprüft, SHA-256 FB064DA615CB723090EEB332242551BC840E4B08ADCB4E119CE111EC646C5EF5. HTML zeigt unterstrichene Tabs, kompakte zweizeilige Instanzen, ruhige Step-Zeilen und einen adaptiven Kopf. Auftrag hat Vorrang vor Deko und Gruppen im Lesemodus.

- B · Lab.cs stellt bereits Text, Hit, Box, Line, Button und Child aus Preview bereit. Lab-Tab für Switcher wiederverwenden, Title und InstanceItem in der gemeinsamen Rendererschicht auf Name, Aktionen und Zahlen ausrichten. ProjectPanel behält Zuteilung, Baumzustand, Hybrid-Trenner und Mindesthöhen. Kein Gruppenbezug im Fortschritt. Bei binären Zeilen Zustand statt Bruch.
- Sections · Die ImGui-Tabelle beginnt die nächste Zeile unter der höchsten Zelle. Im Lab zwei feste Spalten nach geradem/ungeradem Instanzindex mit gemeinsamem Scrollen erproben. Kein höhenabhängiges Umsortieren. Schmal eine Spalte. Vor Übernahme eigene Nutzerentscheidung.
- C · Gruppenwahl über Badge, Verwaltung im Panel. Sidebar ist bestehender Standard für veraltete Direktwahl. Entwurfsvergleich ab Öffnung, gemeinsamer Ausgang für X, Abbrechen und erlaubtes Escape. Speichern über SaveDraft einschließlich vorhandener Rückfragen.
- D · Settings im Lab als gegliederte Gruppen mit sichtbaren, bei fehlender Voraussetzung deaktivierten Optionen zeigen. Entscheidung separat von Sections. Erst danach in Appearance integrieren. Gemeinsame Stile, Bestätigungen, Picker, Vergleich und Diagnose prüfen.
- E · Zielversion 0.3.4.0 als nächster UI-Abschnitt. Vor Veröffentlichung vollständige Matrix, Build, Tests, Paket, Manifest und beide Freigaben. Kein Umbau der Fachlogik, Daten oder Library Navigation. Keine Lab-Laufzeitabhängigkeit.

## Stand A

Referenzen vorhanden und abgeglichen. Ausgangsnachweis 404 Checks aus 0.3.3.5. Nur Dokumentation in A, keine neuen Tests. Beide Gestaltungsentscheidungen offen, keine Ingame-Prüfung durch Work. Nächster Schritt Lab-Vorschau und unabhängige Renderer. Letzter Checkpoint jeweils über git log -1 -- UI_REFINEMENT_PROGRESS.md.

## Paket B · freigegebene Oberfläche

Checkpoint A f9509cf. Lab a308297 liefert Tab auf Basis von Hit, Box, Line und Text. Im Tracker für Hauptnavigation, Presets und Fortschritt eingesetzt. Gemeinsame LabComponents ohne Logos, Instanzkarten mit absolutem Fortschritt und Auswahl, Step-Trennung, vorhandene Phasenindikatoren. Projektkopf mit Pop-out-Icon, Status, Bestandsabruf und Vorlagenvergleich. Schmal zusätzliche Zeile. Keine Mitglieder-Hovers oder Gruppen im Lesemodus. Binäre Struktureinträge zeigen Offen/Erledigt. Bestehende Größenregeln, Checkboxen und Berechnungen bleiben.

Lokal 404 Checks und Kompilierung erfolgreich. Gestaltung ingame offen. Sections-Tabellenwechsel und Settings nur als Lab-Entwurf, kein Tracker-Release. Nächster Schritt C mit Entwurfsschutz und Gruppenverwaltung.

## Paket C · Editor und Gruppen

B 35c5728 mit CI 52042634655 erfolgreich. Lab-Version 0.1.1.0 aus a308297 über 41b0223 veröffentlicht, öffentliche Downloads im [Lauf 52042526345](https://github.com/InvaliderName/ImGuiLab/actions/runs/52042526345) bestätigt. Standardworkflow 5df27b5 wiederhergestellt. /ptui → Projects für Spaltenvergleich und Settings für Navigation, Wiederherstellung und Icons. Beide Entscheidungen noch ausstehend.

C: Im Tracker wurden Direktwahl und nur dafür benötigte Aktionen, Texte und Renderer entfernt. Historische Lab-Muster bleiben separat. Alte numerische Werte gehen auf Sidebar, Tests zur Gruppenzuordnung prüfen dieselben Mitgliedschaftswechsel über Join. Kompakte Elternangaben bei eindeutigen Instanzen, Suche weiter über den Pfad. Anforderungsaktionen unter …, Mengen direkt am Item. Entwurfsschutz und Editorhost siehe [ARCHITECTURE.md](../../../ARCHITECTURE.md). WM-19 war im Gegensatz zu den Dialogen an direkte ImGui-Tastaturabfrage gebunden. Die genaue ursprüngliche Eingabereihenfolge bleibt offen.

Lokale Kompilierung und 417 Checks bestanden, einschließlich großer Entwürfe, geänderter und wiederhergestellter Inhalte, alter Einstellungen und Gruppennamen. Ingame offen, keine Nutzerfreigabe angenommen. Nächster Schritt unabhängige Fenster und Testmatrix vorbereiten, dann Freigaben abwarten.

## Paket D · Zwischenabnahme und Übernahme

C 215c904, [CI 52043067680](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52043067680) mit 417 Checks und fehlerfreiem Build. Am 27.12.2026 hat der Auftraggeber für ImGuiLab 0.1.1.0 beide Varianten ausdrücklich freigegeben („Feste Spalten freigeben“, „Settings freigeben“). Das schließt die offene Entscheidung aus B ein. Die Freigabe betrifft die Gestaltung im Lab. Die Prüfung des produktiven Trackers bleibt separat.

Übernommen wurden die feste Spaltenfolge ab 960 logischen Pixeln, der gemeinsame Scrollbereich und die gegliederten Optionen aus Refinement.cs. Zusätzlich gemeinsame Aufklappzeilen und Überschriften für Einstellungen, Diagnose und Vergleiche, Picker-Suchbreite und Materialbeschriftung mit vollem Namen bei Platzmangel. Validierung vor Namensübernahme verhindert Änderungen am Entwurf durch einen ungültigen Speicheranlauf. Kein Eingriff in Speicherformat, Allokation oder Gruppenregeln.

Lokale Kompilierung und 419 Checks einschließlich Umschaltgrenze und Einzelinstanz erfolgreich. Kein Ingame-Test durch Work. Nächster Schritt E mit Matrix, vollständigem Release-Build und Prüfung des Pakets für 0.3.4.0.

## Paket E · Kandidat 0.3.4.0

D 02e6c75, [Build 52043586834](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52043586834) mit 419 Checks, 0 Warnungen und 0 Fehlern. Beide benötigten Zwischenabnahmen liegen vor. Versionswechsel für den UI-Abschnitt. Bestandsstatus ohne Daten als Nicht verfügbar, lange Goal-Titel mit Hover und weniger Messungen beim Kürzen langer Texte. Keine neue Konfigurationsdatei oder Datenmigration.

Lokaler Roslyn-Lauf gegen API 15 erfolgreich, 419 Checks (404 Ausgangsfälle inklusive angepasster Gruppenfälle und 15 zusätzliche Prüfungen), beide Assemblyversionen, ZIP und Repository-Manifest für 0.3.4.0 durch Package.ps1 geprüft. Keine bekannte releasekritische Regression. [28 manuelle Fälle](UI_REFINEMENT_TESTPLAN.md) für den Nutzer vorbereitet, keiner durch Work ingame ausgeführt. Tatsächliche Leistung, Skalierung und Escape noch offen. Nächster Schritt vollständiger GitHub-Build, bei Erfolg einmalige Veröffentlichung im bestehenden Kanal, öffentliche Hashprüfung und Rückstellung des Auslösers. Keine Library Navigation.

## Technischer Abschluss · 27.12.2026

- A f9509cf · Referenzvergleich. B 35c5728 · gemeinsame Oberfläche. C 215c904 · Gruppen und Entwürfe. D 02e6c75 · beide bestätigten Lab-Varianten und übrige Fenster.
- E 6f2c792 · [Kandidatenprüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52043899959) erfolgreich. 6840dea · [Build und Veröffentlichung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52044049376) mit 419 bestandenen Checks, 0 Warnungen, 0 Fehlern. Paketinhalt, Assemblyversionen, internes Manifest, API 15, InternalName ProjectTracker und Installations-/Update-URLs geprüft.
- [Testrelease 0.3.4.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.4.0) · [ZIP](https://github.com/InvaliderName/ffxiv-project-tracker/releases/download/v0.3.4.0/latest.zip) · [Dalamud-Kanal](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json). Der Publish-Job hat beide öffentlichen Dateien heruntergeladen und jeweils per SHA-256 gegen das CI-Artefakt verglichen. ZIP SHA-256 84C583DED6A9675EB0D5AA76D9E76FD0675091C504E2A1C2E09D54068947D217. Der Einmalauslöser war auf Repository, main, Kandidaten-SHA und Committext beschränkt. Regulärer Workflow in diesem Dokumentationscheckpoint wiederhergestellt.
- Umfang und Grenzen · Produktionsrenderer verwenden Lab-Komponenten mit echten Daten. Bei schmalen Fenstern wechseln Sections und Seitenleiste wie dokumentiert. Unterschiedliche Spaltenenden bleiben möglich. Der Altwert der Gruppenbedienung fällt auf Sidebar zurück. Keine Änderungen an Projektspeicher, Presets, Fortschrittsregeln, Inventarprovider oder Backups. Keine Tests an privaten Daten. Die Großstruktur mit 10 Instanzen, 80 Phasen und 560 Steps ist automatisiert geprüft, die tatsächliche Bildrate und Ingame-Ergonomie sind ungemessen.
- **Nächster Schritt ausschließlich Nutzerabnahme** · UI-01 und UI-02 möglichst vor Update vorbereiten. Alle 28 Fälle offen. Ergebnisse in UI_REFINEMENT_TESTPLAN.md pro ID ergänzen. Keine weitere Entwicklung ohne Auftrag.
