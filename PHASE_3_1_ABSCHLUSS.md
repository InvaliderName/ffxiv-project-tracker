# Phase 3.1 · Entwicklungsbericht 0.3.1.x

20.12.2026 · Implementiert und automatisiert geprüft. Die Ingame-Prüfung sowie die technische und gestalterische Abnahme stehen aus. Nach der manuellen Abnahme diesen Bericht um den getesteten Stand, Befunde und Entscheidungen ergänzen.

[Arbeitsstand](PHASE_3_1_PROGRESS.md) · [Testplan](PHASE_3_1_TESTPLAN.md) · [Teststatus](PHASE_3_1_TESTSTATUS.md)

## Umsetzung auf main

| Checkpoint | Ergebnis |
| --- | --- |
| d31eab4 | [Freigegebene HTML-Referenz](docs/design/Project-Tracker-Design.html), Designregeln und gemeinsames Theme mit lokal begrenzten ImGui-Stilen |
| 9ca94e2 | A Hybrid als Standard, B Hierarchie, C Abschnitte. Gemeinsame Strukturdarstellung für Projekt und Editor, globale Auswahl in den Darstellungseinstellungen |
| 2732b73 | Navigation und Materialansicht mit Suche, vier Sortierkriterien, Richtung, Filtern und Rücksetzen |
| fa16c58 | Projekteinstellungen, Gruppenmatrix, Fusion und Vorlagenabgleich |
| fc4afe1 | Sprache, Spieldaten und einmalige Fokussierung beim Öffnen |
| 7e53742 | Versionsstand und Paketprüfung |
| dd2f48a | Lokale Änderungen im Vergleich, Prüfung des Entwurfsnamens und zusätzliche Sortiertests |

Die Layouts nutzen gemeinsame Inhalte, Aktionen und Zustände. Hybrid kombiniert Auswahl und Detailbereich, Hierarchie zeigt kompakte Zeilen und Abschnitte trennen die Instanzen räumlich. Die Mengen stehen beim Material. Validierungsinformationen folgen dem aktuellen Entwurf. Die abschließende Prüfung beim Speichern bleibt bestehen.

Materialzeilen kombinieren Name, Qualität und optionales Icon mit angerechnetem Bestand, Restbedarf, Fehlmenge und Prozentbalken. Unbekannte Mengen bleiben unterscheidbar. Im Onyx-Beispiel mit 100 erledigten Einheiten und 14 angerechneten Einheiten lautet die Darstellung 14/200 (186), 7 %. Gesamtbedarf und Herkunft sind zurückgestellt.

Allgemeine Einstellungen und die drei Gruppenebenen stehen untereinander und sind getrennt einklappbar. Plus erstellt Gruppen, Zellen ändern die Mitgliedschaft, Wechsel erfordern Bestätigung. Das Kopfmenü bietet Fusion und Auflösung. Beim Zusammenführen aktualisiert die bestehende Vorschau die Konsequenzen der Auswahl. 120 Onyx bei 150 zugewiesenen Einheiten ergeben 30 Überschuss. Die Wahl von 150 deckt die Verteilung. Der Vorlagenvergleich zeigt Basis, Projekt und Vorlage sowie lokale Änderungen. Die zusätzlichen Vergleichsfelder dienen der Anzeige und werden nicht persistiert.

Die Bedienoberfläche folgt dem deutschen Client, sonst verwendet sie Englisch. Spielnamen stammen aus den verfügbaren Spielinformationen. Für Items wird der formatierte Spielname mit Rückgriff auf den Datenblattnamen verwendet. Suchvergleiche ignorieren Großschreibung, ohne Nutzernamen oder die Anzeige umzuschreiben. Generierte Meldungen, Originalschreibweise und Sprachfallback im Client gegenprüfen. Die Zuordnung bestehender Meldungstexte kann bei abweichenden Formulierungen Lücken haben. Diagnosen und externe Ausnahmen können technische Texte enthalten.

## Abweichungen und Grenzen

ImGui verwendet flächige Farben, eine kompakte Auswahl im Hybridlayout und gleich hohe Karten je Reihe. Dadurch kann bei unterschiedlich langen Instanzen Freiraum entstehen. Fixierte Tabellenköpfe und Namensspalten erfordern eigene Scrollflächen. Ab 49 Gruppen begrenzen Seiten die Spaltenzahl pro Tabelle. Konfliktoptionen stehen untereinander, damit lange Inhalte auch in schmalen Fenstern lesbar bleiben. Im Spiel insbesondere Mausradübergänge, Fokus, Skalierung, Kontrast, große Strukturen und Fensterpositionen bei 650, 1050 und 1450 px mit der Referenz vergleichen.

## Nachweise und Datenerhalt

- Ausgangspunkt 4e5085e mit 245 Prüfungen. 275/275 lokal mit Roslyn und .NET 10 sowie im [Windows-SDK-Lauf für dd2f48a](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50598819878). 0 Warnungen, 0 Fehler. Zusätzliche Prüfungen betreffen u. a. Layoutpersistenz, Sprache, Validierung, Vergleichsdaten, Gruppen und Materialsortierung. Die Tests prüfen keine gerenderten Spielfenster.
- Dalamud 15.0.4.3, API 15. Paket und Manifest für 0.3.1.0 erfolgreich validiert. [CI-Artefakt](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50598819878/artifacts/17355181311), SHA-256 des hochgeladenen Artefaktarchivs `a9249626992be41ed5d3bcdc30f8f2c632eed5acd39349f62f38c52b83b3c195`. Dieser Entwicklungslauf übersprang die Veröffentlichung.
- Am 20.12.2026 wurde [v0.3.1.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.1.0) von 09349b1 über den bestehenden Kanal veröffentlicht. Der [manuelle Release-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50599883235) bestand 275 Prüfungen mit 0 Warnungen und 0 Fehlern. Der Publish-Job verglich die öffentlichen Downloads von repo.json und latest.zip erfolgreich mit den Build-Dateien. Die Ingame-Abnahme bleibt offen.
- Gleicher interner Name und gleiche Datenpfade. Die Layoutauswahl ergänzt die Konfiguration mit Standard Hybrid. Keine Datenmigration oder Änderung der Berechnungs-, Gruppen- und Entscheidungsregeln vorgesehen. Produktivdaten und Cache blieben unangetastet. Der Datenerhalt bei einem tatsächlich installierten Update von 0.3.0.0 ist noch nicht bestätigt. Dafür A01 bis A04 mit freigegebenen Kopien durchführen.

## Manuelle Abnahme

0 von 24 Fällen durchgeführt. Kein laufender Spielclient bei der Prüfung und keine Freigabe für den ersten Block mit Testdaten. Die offenen Einzelprüfungen der Phase 3 sind B06 (13), C04 (17) und C05 (25). Keine Ergebnisse aus früheren Versionen angerechnet.

Empfehlung: Block 1 mit dem geprüften Paket und freigegebenem Testbestand beginnen. Nach jedem Block Ergebnisse sichern und auf Freigabe warten. Technische Abnahme erst nach erfolgreicher Update- und Regressionsprüfung empfehlen, gestalterische Abnahme nach Sichtprüfung aller drei Layouts und Dialoge. Release und Phase 4 bleiben gesonderten Entscheidungen vorbehalten.

## P31-UX · 20.12.2026 · Korrektur 0.3.1.1

Im Ingame-Bild von 0.3.1.0 mit einer vollständig abgeschlossenen Instanz dominierten durchgehende Linien. Die Gliederung der HTML-Referenz fehlte. Projektkopf mit Statusmarken, kurze rechtsbündige Balken neben den Namen, abgestufte Phasen und Schritte sowie Instanzkarten im Hybridlayout. Der Editor nutzt dieselbe Gliederung und zeigt die Verteilung nur bei Material an. Berechnung, Speicherung und Inventarzugriff bleiben unverändert.

Lokal 290/290 Prüfungen mit Roslyn und .NET 10, davon 15 Breiten- und Skalierungsfälle. Paketprüfung erfolgreich. Separater ImGui-Test mit synthetischen Daten ohne Spiel und ohne Itemicons in allen drei Layouts bei 650, 1050 und 1450 px für Ansicht und Editor. Einzelinstanz und zwei Instanzen geprüft, Hybrid bei 1050 px zusätzlich als Bild gesichtet. Schrift, Skalierung, echte Ziele und Bedienung im Spiel bleiben zu prüfen. Keine Abnahme, kein Start von Phase 4.

## Veröffentlichung 0.3.1.1 · 20.12.2026

[Korrektur 8bdc660](https://github.com/InvaliderName/ffxiv-project-tracker/commit/8bdc660ce4e5ca7173844d341a1e025daa887e44) · [Windows-CI](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50660366473) · [Release-Lauf 7c2dffc](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50660512464) · [v0.3.1.1](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.1.1)

Beide Builds mit 290/290 Prüfungen, ohne Compilerwarnungen oder Fehler. Der einmalige Auslöser war an Repository, main, Vorgänger und Freigabe-Commit gebunden. Der ursprüngliche Workflow wurde wiederhergestellt. Die CI verglich beide öffentlichen Dateien mit dem Paket. Separat geprüft wurden das öffentliche Manifest 0.3.1.1 und latest.zip (SHA-256 E26825F95A157D38FA6E8CE0EC5ABF9CBCC5F206CC1B88D484DE19412042B8C4). Den Download in Dalamud prüft der Auftraggeber. 0/24 manuelle Fälle für diese Version bestätigt.
