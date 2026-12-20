# Phase 3.1 · Wiedereinstieg

Stand 20.12.2026. Auftraggeber hat Phase 3 technisch und die [Referenz](docs/design/Project-Tracker-Design.html) gestalterisch abgenommen. Ausgangspunkt 4e5085e. Ziel 0.3.1.0, kein Release ohne Freigabe. Status in chronologischer Reihenfolge, letzter Eintrag maßgeblich. Checkpoints über git log --oneline abrufen.

Geplante Reihenfolge: A Fundament, B Layout und Editor, C Navigation und Material, D Gruppen und Vergleich, E Sprache und Integration, F Paket, Testplan und Bericht. Anschließend separate Ingame-Abnahme je Block. Keine Änderung produktiver Daten. Lokale Prüfung mit Roslyn, .NET 10 und Dalamud 15.0.4.3, kein lokales SDK. CI prüft den SDK-Build separat.

## P31-A Designsystem und Referenz

Theme, gemeinsame Buttons und Sprachfallback implementiert. Referenz SHA-256 8CBD0E55DB637BACFFA79011FA2E3127A182F1910301EC6A7BCB9307C96B5988. Ausgangsbasis 245/245, jetzt 247/247 lokal, Plugin kompiliert ohne Warnungen. Flächige Farben statt dekorativer Webverläufe. Keine Ingame-Prüfung.

Nächster Schritt beim Checkpoint: Remote-Übertragung prüfen, dann B.

## P31-B Layouts und Editor

Globale Layoutwahl, gemeinsamer Instanzrenderer und rechts angeordnete Editoraktionen implementiert. 252/252 lokal, Plugin kompiliert. Schmaler Hybrid nutzt eine Kombobox, Karten nutzen ImGui-Tabellen. Größen und Umbrüche im Spiel offen.

Nächster Schritt beim Checkpoint: C Material und Navigation.

## P31-C Materialien und Navigation

Zweispaltige Materialansicht mit Suche, vier Sortierkriterien, Richtung, Zahlenfiltern und Reset sowie Hervorhebung der Navigation umgesetzt. 260/260 lokal, Plugin kompiliert. Sortierung und Mengenfilter nutzen weiterhin Balance.Amount einschließlich Überschuss, der Balken nutzt die Anrechnung. Ingame offen.

Nächster Schritt beim Checkpoint: D Gruppen und Vergleich.

## P31-D Gruppenmatrix und Konfliktvorschau

Vier klappbare Bereiche, Fusionsfolgen aus Preview, Typwerte im Dreifachvergleich und laufende Validierung umgesetzt. 265/265 lokal, Plugin kompiliert. Native Tabellen mit eigenem Scrollen, Konfliktkarten nacheinander. Übersetzung aller Beschriftungen folgt in E.

Nächster Schritt beim Checkpoint: Sprache, Fokus und Spieldaten.

## P31-E Lokalisierung, Fokus und Spieldaten

Sprachkatalog DE und EN, einmaliger Fokus, lokale Anzeigenamen, Diagnosen und Einstellungen umgesetzt. 269/269 lokal, Plugin kompiliert. SDK-Lauf D 50598121540 grün. Schreibweise und Fokus im Client prüfen. Unbekannte externe Fehlermeldungen können Originaltext enthalten.

Nächster Schritt beim Checkpoint: F Version, SDK, Paket und Abnahmeplan.

## P31-F1 Release-Kandidat 0.3.1.0

Version 0.3.1.0, lesbarere Balken und Test der geerbten Layoutoption. Lokal Roslyn 270/270 und Package.ps1 erfolgreich, keine Compilerwarnungen. Gleicher Kanal, keine Veröffentlichung.

Nächster Schritt beim Checkpoint: SDK-Lauf prüfen und Testplan, Status und Bericht sichern.

## P31-F2 Vergleich und Regression

Lokale Änderungen im Vorlagenvergleich separat einsehbar, Entwurfsname live geprüft und Sortierrichtung aller vier Kriterien abgesichert. 275/275 lokal sowie lokale Paketprüfung erfolgreich. F1 Windows-Lauf 50598599700 erfolgreich.

Nächster Schritt beim Checkpoint: SDK- und Paketnachweis für F2 dokumentieren, Testblöcke bereitstellen.

## P31-F3 Testplan und Entwicklungsbericht

Testplan und Entwicklungsbericht dokumentiert. 275/275 Prüfungen im Windows-Lauf 50598819878, Paket 0.3.1.0 validiert, keine Veröffentlichung. 0/24 manuell geprüft.

Nächster Schritt beim Checkpoint: Block 1 ab A01 nach Freigabe mit Testdaten.

## P31-R Veröffentlichung

Am 20.12.2026 wurde [v0.3.1.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.1.0) von 09349b1 über den bestehenden Kanal veröffentlicht. Der [manuelle Release-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50599883235) bestand 275 Prüfungen mit 0 Warnungen und 0 Fehlern. Der Publish-Job verglich die öffentlichen Downloads von repo.json und latest.zip erfolgreich mit den Build-Dateien. Die Ingame-Abnahme bleibt offen.

Nächster Schritt: A01 nach Freigabe des Testblocks und der Testdaten.

## P31-UX · 20.12.2026 · Korrektur 0.3.1.1

Im Ingame-Bild von 0.3.1.0 mit einer vollständig abgeschlossenen Instanz dominierten durchgehende Linien. Die Gliederung der HTML-Referenz fehlte. Projektkopf mit Statusmarken, kurze rechtsbündige Balken neben den Namen, abgestufte Phasen und Schritte sowie Instanzkarten im Hybridlayout. Der Editor nutzt dieselbe Gliederung und zeigt die Verteilung nur bei Material an. Berechnung, Speicherung und Inventarzugriff bleiben unverändert.

Lokal 290/290 Prüfungen mit Roslyn und .NET 10, davon 15 Breiten- und Skalierungsfälle. Paketprüfung erfolgreich. Separater ImGui-Test mit synthetischen Daten ohne Spiel und ohne Itemicons in allen drei Layouts bei 650, 1050 und 1450 px für Ansicht und Editor. Einzelinstanz und zwei Instanzen geprüft, Hybrid bei 1050 px zusätzlich als Bild gesichtet. Schrift, Skalierung, echte Ziele und Bedienung im Spiel bleiben zu prüfen. Keine Abnahme, kein Start von Phase 4.

## Veröffentlichung 0.3.1.1 · 20.12.2026

[Korrektur 8bdc660](https://github.com/InvaliderName/ffxiv-project-tracker/commit/8bdc660ce4e5ca7173844d341a1e025daa887e44) · [Windows-CI](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50660366473) · [Release-Lauf 7c2dffc](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50660512464) · [v0.3.1.1](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.1.1)

Beide Builds mit 290/290 Prüfungen, ohne Compilerwarnungen oder Fehler. Der einmalige Auslöser war an Repository, main, Vorgänger und Freigabe-Commit gebunden. Der ursprüngliche Workflow wurde wiederhergestellt. Die CI verglich beide öffentlichen Dateien mit dem Paket. Separat geprüft wurden das öffentliche Manifest 0.3.1.1 und latest.zip (SHA-256 E26825F95A157D38FA6E8CE0EC5ABF9CBCC5F206CC1B88D484DE19412042B8C4). Den Download in Dalamud prüft der Auftraggeber. 0/24 manuelle Fälle für diese Version bestätigt.
