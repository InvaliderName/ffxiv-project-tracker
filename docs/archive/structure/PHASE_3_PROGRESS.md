# Phase 3 · Entwicklungsstand 19.12.2026

Ziel ist 0.3.0.0 mit unabhängigen Instanzen und regulärer Oberfläche. [Verbindlicher Funktionsumfang](PHASE_3_SCOPE.md). Vor Fortsetzung [AGENTS.md](../../../AGENTS.md) und die dort genannten Dateien lesen. Ausgangsstand 3f507da178cf347dec759ea6e93d8dea72165fcc.

| Paket | Umfang | Stand |
|---|---|---|
| A | Instanzen, Gruppen, Fusion, Vererbung, Bedarf, Speicherung und Migration | Implementiert und lokal geprüft |
| B | Navigation, Ordner, Fenster, Settings | Implementiert und lokal geprüft |
| C | Progress, Materials, Icons, Filter und Bestandsstatus | Implementiert und lokal geprüft |
| D | Gemeinsamer Editor, Verwaltung, Auswahl, Validierung und Abgleich | Implementiert und lokal geprüft |
| E | Diagnostics, Regression, Dokumentation, Distribution und Abnahmematrix | Veröffentlicht, Ingame-Abnahme offen |

## Checkpoint P3-00 · Vorbereitung

Phase 2.6 technisch abgenommen. Offene Ingame-Fälle bleiben in [KNOWN_ISSUES-0.3.9.1.md](../history/KNOWN_ISSUES-0.3.9.1.md). Kein Implementierungspaket abgeschlossen. Die 184 bisherigen Tests sind der Ausgangsstand. Für Phase 3 noch keine Prüfungen oder Freigabe zur Abnahme. Keine bekannten Abweichungen. Die bestehende Installation bleibt bis zum Release unverändert.

Nächster Schritt ist der Abgleich der Quellkopie und der Basistests, danach Paket A. Die Definition soll je Instanz eigene Phasen halten. Testprojekte und Vorlagen nur nach Sicherung aus dem aktiven Bestand nehmen. Konfiguration und Inventarcache erhalten.

Der jeweils letzte Abschnitt bezeichnet den gesicherten Stand. Den Commit über die Historie dieser Datei ermitteln.

## P3-A1 Instanzmodell und Synchronisierung

Schema 2 ordnet jede Phase genau einer Instanz über Target zu. Die Liste speichert die Reihenfolge je Eigentümer. Schema 1 bleibt für die bisherigen Regressionstests lesbar. Group steuert direkte Synchronisierung, Link die Zuordnung von Kindern. Structure erstellt isolierte Fusionsvorschauen. Bei überlappenden Gruppen ist vor der Fusion eine ausdrückliche Trennung erforderlich. Automatik gilt von der ersten aktivierten Ebene bis zum Ziel. Standalone trennt freie Projektdefinitionen von Vorlagen. Workspace.Prepare sichert und prüft die bisherigen Testdaten vor der Verwendung eines separaten Unterordners tracker-v3. Originale bleiben zusätzlich erhalten.

184 Bestandsprüfungen vor dem Umbau und 216 lokale Prüfungen danach bestanden. Plugin kompiliert. Keine Ingame-Prüfung.

Nächster Schritt: Grenzfälle der Fusion und Validierung testen und Paket A abschließen.

## P3-A Core und Regression

Unabhängige Instanzen, Gruppen, Fusionsvorschau und vererbbare Zielauswertung sind im Core umgesetzt. Mehrdeutige Zuordnungen erfordern eindeutige Namen. Die Vorschau arbeitet auf einer Kopie der aktuellen Definition samt Version. Die Übernahme erfolgt über den gesicherten Edit-Pfad.

220 lokale Prüfungen bestanden. Roslyn mit .NET 10 und Dalamud 15.0.4.3. Keine Ingame-Prüfung.

Nächster Schritt: B · Navigation und Fenster aufbauen.

## P3-B Navigation und Fenster

Projects, Presets, Settings und Diagnostics teilen die Fenstersteuerung. Ordner und gespeicherte Fensterlisten liegen pro Charakter in layout-ID.json, die Preset-Navigation in layout-0.json. ImGui speichert Position und Größe unter stabilen Fenstertiteln. Die Wiederherstellung setzt separate Navigation, permanenten Fenstermodus und explizite Zustimmung voraus. Die Ansicht und Editoraktionen folgen in C und D.

224 lokale Prüfungen bestanden. Roslyn mit .NET 10 und Dalamud 15.0.4.3. Keine Ingame-Prüfung.

Nächster Schritt: C · Projektansichten und Materialfilter.

## P3-C Projektansichten und Materialfilter

Progress und Materials nutzen eine gemeinsame Zuteilung. Direkter Rest erhält zuerst Kredit, anschließend offene Steps in Anzeigereihenfolge. Überschuss erscheint einmal bei Any oder der passenden exklusiven Qualität. Unbekannte Bestände erfüllen keinen numerischen Filter. Die Ansicht nutzt langlebige Dalamud-Texturreferenzen für Item-, Mount- und Jobicons und fällt auf Text zurück. Farbverlauf, Größen und Icon-Zuordnungen sind im Spiel zu prüfen.

228 lokale Prüfungen bestanden. Roslyn mit .NET 10 und Dalamud 15.0.4.3. Keine Ingame-Prüfung.

Nächster Schritt: D · Entwurfseditor, Projektaktionen und Synchronisierung.

## P3-D1 Gemeinsamer Editor

Projekt und Preset verwenden denselben Hierarchiebaum mit einem isolierten Entwurf. Die Suchauswahl speichert Item-IDs und Mengen. Filter mit Stern werden an den äußeren Grenzen verankert. Einstellungen, Gruppen und Fusion betreffen den Entwurf bis zum Speichern. Rechtsklick öffnet Verwaltungsaktionen. Die Positionsänderung nutzt Pfeilaktionen im Kontextmenü, um Gruppenzuordnungen kontrolliert zu verschieben.

231 lokale Prüfungen inklusive Wildcards bestanden. Keine Ingame-Prüfung.

Nächster Schritt: Editor auf Randfälle bei Speichern, Abbruch, Dialogen und Gruppen prüfen.

## P3-D Editor und Verwaltung

Leere Projekte, Projekte aus Vorlagen, Save as Preset, lokale Entwürfe und Versionsvergleich sind verfügbar. Die Gruppeneinstellungen nutzen eine eigene Kopie bis Apply to draft. Ziehen am Doppelpunktgriff sortiert Geschwister, alternativ dient das Zeilenmenü. Die letzte Speicherung prüft alle Mengen und übernimmt Quellen und Definition zusammen. Bei einer fehlenden Vorlage bleibt die Projektkopie lesbar.

235 lokale Prüfungen bestanden. Roslyn mit .NET 10 und Dalamud 15.0.4.3. Keine Ingame-Prüfung.

Nächster Schritt: E · Diagnostik, Gesamtprüfung, Release und Abnahmematrix.

## P3-E1 Diagnose und Paketprüfung

Ein konsistenter Diagnosebericht mit Positivliste für technische Felder unterstützt Anzeige, Zwischenablage und Dateiexport. Geometrie separater Fenster liegt zusätzlich im Layout. Auch ein leerer Entwurf mit einer Instanz ist speicherbar. Die Testdaten bleiben als inaktive Originale und geprüfte Kopien erhalten.

243 lokale Prüfungen bestanden. Paket 0.3.0.0 und Manifest lokal validiert. Lokale ZIP-Prüfsumme 93983FCFC1228512FB3DD947304923B9127EEA783C995557059382C87F0D6055. Das Release verwendet den separaten CI-Build. Keine Ingame-Prüfung.

Nächster Schritt: GitHub-Build prüfen, Release verifizieren und Abschlussbericht sichern.

## P3-E2 Stabile Zuordnung nach Umbenennung

Merge Structures bevorzugt bestehende Zuordnungen vor der Namenssuche. Zwei bereits gekoppelte Phasen mit später unterschiedlichen Namen behalten ihre IDs und ihre Zuordnung. Abweichende Anforderungen werden zur Auswahl vorgelegt.

245 lokale Prüfungen, darunter zwei Regressionen zur Umbenennung. ZIP und Manifest erfolgreich geprüft. Lokale ZIP-Prüfsumme 97E31B2DEEE483A2A58A11C99E8BE6E6FDFBCE101E426184DAA44AB553F364E3. Keine Ingame-Prüfung.

Nächster Schritt: Windows-Build und Veröffentlichung von 0.3.0.0 prüfen.

## P3-E3 · geprüfter Build, Release offen

Der [Windows-Build 50131416215](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215) zu [9235183](https://github.com/InvaliderName/ffxiv-project-tracker/commit/923518389623578823cf26b97f87b6be02d9d2ff) meldete Dalamud 15.0.4.3, 245 bestandene Prüfungen, 0 Warnungen, 0 Fehler und ein gültiges Paket 0.3.0.0. Das [CI-Artefakt](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215/artifacts/17150613968) enthält latest.zip und repo.json. SHA-256 der inneren latest.zip laut Paketprüfung ist `33159A166C3E8DF8193DC374E0AEC4A7C6F68ADFCBB803BD81A2A0215F4FA869`.

**Historischer Zwischenstand vor Freigabe.** Die automatische Freigabeprüfung hat die Veröffentlichung über den vorgesehenen Kanal blockiert. Der manuelle Workflow auf main ist unverändert. Die öffentliche Bereitstellung, der SHA-256-Abgleich beider Downloads und das Update in Dalamud stehen aus. Nach ausdrücklicher Veröffentlichungsfreigabe den Release-Workflow für 0.3.0.0 ausführen und die Nachweise ergänzen.

[Bericht](PHASE_3_ABSCHLUSS.md) und [32 offene Ingame-Szenarien](PHASE_3_TESTS.md). Keine Abnahme von Phase 3. Keine Freigabe für Phase 4.
## P3-E4 Release-Build

Öffentliche Veröffentlichung am 17.12.2026 ausdrücklich freigegeben. Windows-Prüfung des Quellstands 9235183 erfolgreich. GitHub Actions baut den freigegebenen Release 0.3.0.0 über einen einmaligen, an Repository, Branch, Vorgänger und Committext gebundenen Auslöser. Nächster Schritt ist die Prüfung der öffentlichen Prüfsummen und die Rückkehr zur manuellen Auslösung. Alle Ingame-Fälle offen.


## P3-E5 · Distribution abgeschlossen

**[Version 0.3.0.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.0.0) am 17.12.2026 veröffentlicht.** Der [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50132266819) zu [6e985ff](https://github.com/InvaliderName/ffxiv-project-tracker/commit/6e985ffaea3e18dd45f0b7e0212eed7239d41361) bestätigte 245 Prüfungen, 0 Warnungen und 0 Fehler. Der Veröffentlichungsjob hat beide Dateien über die öffentlichen URLs heruntergeladen und mit den jeweiligen Build-Dateien verglichen. Die SHA-256-Werte beziehen sich auf den Release-Build.

| Datei | SHA-256 |
|---|---|
| repo.json | `FB4CBA20E8B9B12396E495479B47FA116EA829A8BB79BE278CD06EFAD0CB3994` |
| latest.zip | `93529EEEB834FC8EBE7CCA8B1CF2945F67A746A04EF10C60BAC0FAE3DDC17C75` |

Der einmalige Push-Auslöser wurde nach der Veröffentlichung entfernt. Die damalige separate Freigabepflicht wurde durch [AGENTS.md](../../../AGENTS.md) abgelöst.

Nächster Schritt ist die technische und visuelle Ingame-Abnahme anhand der [32 offenen Szenarien](PHASE_3_TESTS.md). Keine lokale Installation ausgeführt. Phase 4 bleibt gesperrt.

## Erststart und Sicherung

Erststart am 17.12.2026 per Screenshot bestätigt. Vier Haupttabs und leerer Projektbereich sichtbar. Lesender SHA-256-Vergleich aller 24 Dateien im bisherigen Projektordner und 8 Dateien im Vorlagenordner mit der Sicherung ergab 32 Übereinstimmungen. Die bisherige Itemauswahl ist gespeichert und der letzte Inventarstand stammt aus der Zeit vor dem Erststart. Die Anzeige unter Diagnostics ist noch offen. Nächster Schritt ist der Abgleich der Anzeige mit dem Cache vor Wiederverbindung.

## Cached nach Update

Diagnostics in 0.3.0.0 bestätigt Cached. Onyx stimmt mit dem gespeicherten Stand überein. 3 NQ und 7 HQ beim Retainer sowie 2 HQ in der FC-Truhe ergeben 12 insgesamt. Nächster Schritt ist der automatische Wechsel auf Current nach Aktivierung von Allagan Tools.

## Wiederverbindung

Nach Aktivierung von Allagan Tools wechselte Diagnostics laut Nutzer ohne manuelle Aktualisierung von Cached zu Current. Der Cache enthält einen neueren Abruf mit unverändert 3 NQ und 9 HQ Onyx, davon 2 HQ in der FC-Truhe. Nächster Schritt ist Fall 1 mit einem freien Projekt ohne Vorlage.

## Freier Entwurf

Fall 1 teilweise bestätigt. Im freien Entwurf sind Projektname, umbenannte Instanz und neue Phase sichtbar. Speicherung und anschließende Projektansicht noch offen. Nächster Schritt ist die Eingabe eines Phasenbedarfs und die Prüfung nach Save.

## Freies Projekt gespeichert

Fall 1 bestätigt. Das gespeicherte aktive Projekt hat eine benannte Instanz, eine offene Phase ohne Steps und keine Vorlagenbindung. Persönliche Quellen sind aktiv, die FC-Truhe ist ausgeschlossen. Progress zeigt Current und 10 von 120 Onyx Any (8 %). Nächster Schritt ist der Abgleich der Spalten in Materials.

## Materialtabelle

Materials zeigt für Onyx Any 120 Required, 10 Amount, 110 Missing und 8 %. Die Werte stimmen mit Progress überein. Auch nach der Duplizierung stimmt die Summe mit Progress überein. Sortierung und Filter bleiben offen. Nächster Schritt ist der Vergleich mit aktivierter FC-Truhe.

## Projektspezifische Inventarquellen

Fall 24 bestätigt. Nach Aktivierung der FC-Truhe ist die zusätzliche Quelle im Projekt gespeichert. Bei 120 Onyx Any steigt Amount von 10 auf 12, Missing fällt von 110 auf 108. Der Bestand deckt 10 % des Bedarfs. Kein Fortschritt wurde gebucht. Nächster Schritt ist die Zuordnung von 100 der 120 Onyx zu einem Step.

## Teilverteilung im Entwurf

Fall 12 bestätigt. Im ungespeicherten Entwurf zeigt der Editor für Onyx Any 100/120 und PartiallyAllocated in Gelb. 20 bleiben unverteilt. Die Projektdatei enthält weiterhin 120 und keinen Step. Bei 100/90 erscheint Overallocated in Rot. Der Speicherversuch meldet 10 Überschuss und lässt den Entwurf offen. Die Projektdatei bleibt bei Revision 2 mit Bedarf 120 ohne Step. Die Meldung nennt nur die Item-ID. Nach Korrektur auf 120 enthält Revision 3 einen Step mit 100 Onyx. Progress zeigt 12/20 direkt und 0/100 im Step. Die 12 vorhandenen Onyx zählen einmal.

## Manueller Step-Abschluss

Nach manuellem Abschluss des Steps zeigt Progress 100 Onyx als erledigt. Die Phase bleibt bei „1 / 1 Open“, weil 20 Onyx direkt zur Phase gehören. 12/20 ergeben rechnerisch 8 fehlende Onyx. Revision 6 bestätigt genau den abgeschlossenen Step und die offene Phase. Nach Step-Abschluss bestätigt der Nutzer in Materials für Onyx Any 20 Required, 12 Amount und 8 Missing.

## Instanz dupliziert und umbenannt

Revision 7 enthält zwei ausgewählte Instanzen mit eigenen Step-IDs. Im Original bleibt ein Step abgeschlossen, die umbenannte Kopie startet offen. Progress rechnet die 12 Onyx nur im Original an. Aus 20 und 120 Restbedarf ergeben sich 140 insgesamt und 128 fehlende Onyx. Der Nutzer bestätigt in Materials für beide Instanzen zusammen 140 Required, 12 Amount und 128 Missing.

## Unabhängige Bearbeitung im Entwurf

Fall 4 bestätigt. Im Entwurf bleibt das Original gelb bei 100/120. Nur die Kopie zeigt mit zwei Steps zu 100 und 50 Onyx grün 150/150 (FullyAllocated). Vor dem Speichern enthält Revision 7 weiterhin zweimal 120 mit je einem Step. Progress und Revision 8 bestätigen nach dem Speichern im Original 120 mit einem abgeschlossenen Step zu 100 und in der Kopie 150 mit zwei offenen Steps zu 100 und 50.

## Nachträgliche Gruppierung

Revision 9 bestätigt eine gemeinsame Gruppe für beide Instanzen. Bestehende Phasen und Steps bleiben ungruppiert. Die Bedarfe von 120 und 150 Onyx bleiben erhalten. Nur der Step im Original ist abgeschlossen.

## Neue Phase in gruppierten Instanzen

Fälle 6 und 7 im Entwurf geprüft. Beide Instanzen zeigen die neue Phase mit Gruppensymbol. Die bisherigen Phasen behalten ihre Verteilung von 100/120 und 150/150. Vor dem Speichern enthält Revision 9 weiterhin nur die zwei ungruppierten Phasen. Prüfung der gemeinsamen Phasengruppe nach dem Speichern steht aus.

## 18.12.2026 · Ingame-Tests 14–16 mit Computer Use

Im Projekt „Computer-Use-Test“ wurde Automatic Completion vor dem Anlegen der Phase „Automatik 14-16“ aktiviert. Die Anzeige [Auto] reichte bis zu den Zielen. „Job und Mount“ schloss mit Company Chocobo und Reaper 100/100 automatisch ab. Im bestehenden Automatiktest waren nach Aktualisierung beide Phasen abgeschlossen.

„Handarbeit“ mit manueller Aufgabe und „Verbrauch“ mit einem Onyx blieben trotz erfülltem Mount-Ziel und Onyx 1/1 offen. Nach manuellem Abhaken beider Steps stieg die Phase von 1/3 auf 3/3. Im Spiel wurde kein Material verbraucht.

„Hold open“ am Reaper-Ziel ließ den historischen Abschluss bestehen. Nach Wiederöffnen des Steps und „Release hold“ am Step verhinderte die Zielsperre den automatischen Abschluss. „Use definition“ am Ziel und Aktualisieren brachten das Projekt wieder auf 100 %. Nach erneutem manuellen Öffnen blieb der Step trotz „Refresh goals“ offen. Endstand 2/3 Steps, 0/1 Phasen, nur die Step-Sperre aktiv.

Die drei Fälle sind für aktuelle unterstützte Ziele bestätigt. Veraltete oder nicht unterstützte Ziele wurden in diesem Durchlauf nicht geprüft. Pause vor der Fortsetzung von Fall 17 (Filter und Sortierung) bis zur Freigabe. Die Phasenabnahme steht aus.

## 19.12.2026 · Block 2 · Materialfilter und Sortierung (Fall 17)

Im separaten Projekt „Filtertest 17“ wurden fünf Materialien mit Qualität Any und Inventarstatus Current geprüft. Die Tabelle zeigt die beobachtete Reihenfolge bei aufsteigender Sortierung nach Missing. Ein zweiter Klick kehrte die Reihenfolge exakt um.

| Material | Required | Amount | Missing |
|---|---:|---:|---:|
| Fire Crystal | 1 | 30028 | 0 |
| Onyx Knifefish | 3 | 0 | 3 |
| Onyx | 100 | 12 | 88 |
| Raw Onyx | 50000 | 4 | 49996 |
| Ice Crystal | 99999 | 30072 | 69927 |

Alle Fehlmengen stimmen. Amount > 0 blendete Onyx Knifefish aus, zusätzlich Missing > 0 auch Fire Crystal. Mit „onyx“ im Namensfilter blieben Raw Onyx und Onyx in absteigender Fehlmengenfolge. Alle drei aktiven Filter waren gelb markiert. „Reset filters“ entfernte die Markierungen und stellte alle fünf Zeilen in alphabetischer Reihenfolge wieder her.

Das Testprojekt bleibt gespeichert. Für den Vergleich „unbekannt“ mit einem echten Nullbestand fehlte ein unbekannter Wert. Diesen Teil von Fall 17 zusammen mit Fall 25 in einer unbenutzten Umgebung ohne Cache prüfen. Pause vor Block 3 (Fall 18).

## 19.12.2026 · Block 3 · Navigation, Fenster und Darstellung (18–23)

Ingame mit 0.3.0.0 bei 2560 × 1440 geprüft. Fälle 18–21 und 23 bestätigt, Fall 22 teilweise bestätigt.

- **Fall 18.** Horizontale Projektleiste durch separates vertikales Fenster ersetzt. Nach Schließen über Open navigation wieder verfügbar. Rückwechsel mit allen vier Projekten bestätigt.
- **Fall 19.** Zwei Testordner angelegt, Filtertest 17 verschoben, Ordner umbenannt und per Down umsortiert. Beide Ordner entfernt. Das Projekt bleibt mit fünf Materialien erhalten. Langer Ordnername in schmaler Navigation abgeschnitten, siehe [KNOWN_ISSUES-0.3.9.1.md](../history/KNOWN_ISSUES-0.3.9.1.md).
- **Fall 20.** Filtertest 17 und Materialtest gleichzeitig abgekoppelt. Erneute Auswahl holt das verdeckte Fenster nach vorn. Schließen lässt die Hauptansicht leer, erneute Auswahl öffnet das Projekt dort. Im permanenten Modus öffnet die Auswahl eigene Fenster ohne sichtbare Duplikate. Beide und die Navigation bleiben nach Schließen des Hauptfensters offen.
- **Fall 21.** Mit Restore project windows on startup Project Tracker über Dalamud deaktiviert und reaktiviert. Beide Projekte und die Navigation erschienen automatisch an ihren vorherigen Positionen. Das verkleinerte Fenster blieb klein. Kein Neustart des Spiels.
- **Fall 22.** Alle Äste geschlossen, erste Instanz einzeln geöffnet und Zustand nach erneuter Auswahl bestätigt. ++ öffnet wieder alle. − Steps klappt Herstellung und Sichtprüfung ein, Nachbearbeitung bleibt offen. Mit Remember blieb nach Plugin-Reload Produktion geschlossen und Produktion 2 offen. Für − Phases fehlte eine abgeschlossene Phase als Positivbeispiel.
- **Fall 23.** Gradient und Solid verglichen. Materials ohne Icons bei weiterhin sichtbaren Progress-Icons. Globales Abschalten entfernt die Icons in beiden Projektfenstern. Onyx-Tooltip im schmalen Fenster lesbar (Allocated 100 · Available 12). Nach Rückstellung wieder fünf Materialicons.

Beide Testordner entfernt, Projektfortschritt unangetastet. Separate Navigation, permanente Fenster, Wiederherstellung und Speicherung der Baumzustände wieder aus. Gradient und alle Iconoptionen wieder an. Filtertest 17 zeigt unter Materials wieder Current und für Onyx 100 / 12 / 88. Für Fall 22 bei Gelegenheit eine abgeschlossene und eine offene Phase gemeinsam mit „− Phases“ prüfen. Pause vor Block 4 bis zur Freigabe.

## 19.12.2026 · Block 4 · Inventarquellen und Cache (24–25)

- **Fall 24, bereits bestätigt.** Die FC-Truhe erhöhte den Onyx-Bestand von 10 auf 12. Der Test wurde nicht wiederholt.
- **Fall 25, teilweise bestätigt.** In „Filtertest 17“ blieb Materials geöffnet. Beim Deaktivieren von Allagan Tools 1.15.1.1 wechselte die Projektanzeige von Current (grün) auf Cached (gelb). Nach dem Einschalten blieb Cached kurz sichtbar, dann erschien ohne manuellen Abruf wieder Current.

| Material | Bedarf | Bestand in allen drei Zuständen | Fehlmenge |
|---|---:|---:|---:|
| Fire Crystal | 1 | 30028 | 0 |
| Ice Crystal | 99999 | 30072 | 69927 |
| Onyx | 100 | 12 | 88 |
| Onyx Knifefish | 3 | 0 | 3 |
| Raw Onyx | 50000 | 4 | 49996 |

Allagan Tools ist wieder aktiv. Der bekannte Nullbestand bei Onyx Knifefish blieb erhalten. Für die Abgrenzung zu unbekanntem Bestand fehlt eine unbenutzte Umgebung ohne Anbieter und ohne Cache (Fälle 17 und 25). Keine Cache-Dateien gelöscht. Pause vor Block 5 bis zur Freigabe.

## 19.12.2026 · Block 5 · Vorlagen (26–29)

„Filtertest 17“ als eigene Vorlage „Test 26“ gespeichert. „Test 29 A“ startete mit weißer Referenz und allen fünf Mengen (Raw Onyx 50000, Onyx Knifefish 3, Onyx 100, Fire Crystal 1, Ice Crystal 99999). Onyx lokal auf 120 erhöht, „Lokaler Schritt“ ergänzt und Projekt dupliziert. Gelbe Referenz schon vor der Vorlagenänderung sichtbar.

Vorlage v2 auf 150 Onyx geändert und „Vorlagenschritt“ ergänzt. Vergleich v1 → v2 abgebrochen, erneut geöffnet und beide Entscheidungen getrennt mit Sicherung bestätigt. Im Original blieben 120 und der erledigte lokale Schritt erhalten (1/2), in der Kopie galten 150 (0/2). Beide Projekte enthalten beide Schritte. Für beide liegen eigene Migrationssicherungen vor. Die Konfliktauswahl nennt Onyx, die anschließende Änderungsvorschau zeigt wieder 27725.
