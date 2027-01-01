# Window Management · Entwicklungsstand und Abschlussprotokoll

Historischer Stand. Seit 0.3.6.0 läuft der Editor im Arbeitsfenster. Die Bibliothek übernimmt die Geometrie der früheren Navigation. Siehe [Arbeitsbereich](../workspace/WORKSPACE_PROGRESS.md).

## A · Bestandsaufnahme und technische Grundlage

Basis bf67fa5, 0.3.3.3. KNOWN_ISSUES und PHASE_3_TESTS führen den im Hintergrund geöffneten Projekteditor. Diagnostics.Window ermittelte die Identität aus dem Titel. Alle Dialoge nutzten PTdialog mit FirstUseEver 900 × 540, beide Editoren PTeditor. Damit teilte ImGui Größen, Positionen und Widgetzustände trotz unterschiedlicher Titel. Nur PTnav und PT plus Projekt-GUID wurden in Layout.Geometry erfasst. Vier Fokusflags und eine separate Projekt-ID ohne gemeinsame Priorität, keine Rückgabe beim Schließen, globales Escape und das Verwerfen des Dialogdelegaten über X erklären Risiken. Die tatsächliche Vordergrundreihenfolge in Dalamud bleibt zu prüfen.

| Klasse | Bestand und Entscheidung |
|---|---|
| Arbeitsfenster | Hauptfenster mit Projects, Presets, Settings und Diagnostics, separate Navigation, jedes Pop-out, Projekteditor, Preseteditor, Materialsuche, Anforderungsauswahl, Fusionsvorschau, Vorlagenvergleich. Getrennte Schlüssel und gespeicherte Geometrie. |
| Inhaltsabhängig | Projekterstellung aus leerem Projekt oder Vorlage, Projekt- und ggf. Vorlageneinstellungen, Material bearbeiten, Instanz, Phase, Step, Ordner anlegen, Ordner, Projekt, Vorlage oder Knoten umbenennen, Beschreibung. |
| Bestätigung | Ordner, Vorlage, Projekt, Gruppe oder Knoten löschen, Projekt zurücksetzen, Abschluss trotz offener Ziele, Anforderungen prüfen, Gruppenwechsel und Direktverbindung, mit Sicherung speichern oder Vorlagenänderungen übernehmen. |
| Eingebettet und temporär | Gruppenleiste und Direktwahl im Editor, Gruppen-Popover linkPicker, Ordner-Popups, Kontextmenüs operations, project, node und rule, Untermenüs, Materialfilter, Sortier- und Operatorauswahl, Tooltips. ImGui-IDs im Elternkontext, keine separate dauerhafte Geometrie. Auswahl- und Ergebnislisten, Strukturbaum und Leisten bleiben Child-Bereiche. |

WindowPolicy definiert Größenklassen, Identitäten, Platzierung und einmalige Fokusanforderungen mit Dialogkette. Keine Schemaänderung. Vorhandene Layoutschlüssel bleiben gültig. 392 lokale Checks einschließlich 17 neuer Prüfungen für Geometrie, Fokus, Dialoge und Layout-Backup. A isoliert getestet, noch keine geänderte Fensterdarstellung. Nächster Schritt B mit Anbindung und Testmatrix. Keine Freigabe zur Veröffentlichung.


## B · Fensterintegration

Letzter bestätigter Stand A c6433d5, [CI](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/51173591185) erfolgreich. Windows.cs zentralisiert Begin/End, Erstöffnung, Scrollen, Arbeitsflächen und Fokus. Alle Aufrufer verwenden WindowKind. Die vier alten Schalter und die Pop-out-Variable entfallen. Kein Fokus bei jedem Frame. Ein erneuter Aufruf desselben Entwurfs erhält seine Eingaben. Ein anderer Entwurf bleibt gesperrt. Beim Schließen einer Rückfrage über X oder Abbrechen bleibt der vorherige Dialog mitsamt Auswahl erhalten. Erfolgreiches Übernehmen darf die Kette schließen. Das Elternfenster hat bei aktivem Dialog kein schließbares X.

Keine Migration. Der vorhandene Layout-Speicher sichert den letzten Stand beim Ersetzen. Die alten gemeinsam verwendeten ImGui-Einträge werden ignoriert. Arbeitsfenster haben skalierte Mindestmaße und individuelle persistente Geometrie, kompakte Fenster eine begrenzte Breite und automatische Höhe mit Scrollbereich. Die Hauptarbeitsfläche und bei aktivierten Viewports die gemeldeten Monitore einschließlich negativer Koordinaten dienen der Platzierung.

Lokal 392 Checks bestanden. Zehn zusätzliche Prüfungen in einem isolierten temporären ImGui-Kontext mit Testdaten und Ersatzschrift erfolgreich. Fokus zwischen Editor und Hauptfenster, erneutes Aufrufen, Eingabe, lange Bestätigung, Rückkehr zur Eingabe, simuliertes X, Materialdialog, fehlende Kompaktspeicherung und Verkleinerung der Anzeigefläche. Neue Instanz 343 × 95, Edit Material 436 × 154. Keine Ingame-Ergebnisse. Nächster Schritt C mit Versionswechsel, Paket und manueller Testmatrix.


## C · Testkandidat 0.3.3.4

Stand B 040373d, [GitHub-Prüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/51191874594) erfolgreich. Der Übersetzungsschlüssel der Projektnavigation ist nun von der Fensterkennung getrennt. Lokale Roslyn-Kompilierung, 392 Checks, zehn isolierte ImGui-Prüfungen und Paketprüfung einschließlich Manifest für 0.3.3.4 erfolgreich. Der vollständige SDK-Build erfolgt auf GitHub. Kein Zugriff auf Nutzerdaten oder das Spiel.

Die [Ingame-Matrix](WINDOW_MANAGEMENT_TESTPLAN.md) enthält 29 offene Fälle in drei Blöcken. Vor dem Update mit gesonderter Zustimmung WM-22 lesend erfassen. Veröffentlichung nur nach Freigabe. Die tatsächliche Darstellung unter Dalamud, Fokusverhalten, Mehrmonitorbetrieb und der Erhalt echter Daten beim Update sind noch offen. Nach jedem Block auf Freigabe warten.


[Prüfung des Kandidaten 6a3ef07](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/51192441612) erfolgreich. SDK-Build mit 0 Fehlern und 0 Warnungen, 392 Checks bestanden, Paket 0.3.3.4 validiert. Der Veröffentlichungsschritt wurde übersprungen. Testfreigabe und Ingame-Prüfung stehen aus.


## Testveröffentlichung 23.12.2026

Nach ausdrücklicher Freigabe wurde [v0.3.3.4](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.3.4) über den bestehenden Kanal bereitgestellt. [Workflow 51193300844](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/51193300844) für 608634d mit unverändertem Plugin-Code gegenüber 6a3ef07, 392 Checks, 0 Warnungen, 0 Fehlern. Öffentliche Downloads von Manifest und ZIP stimmten per SHA-256 mit den Artefakten überein. Der einmalige Auslöser war an Repository, main, vorherigen Commit und Commitnachricht gebunden. Der manuelle Workflow ist wiederhergestellt.

Historischer Stand vom 23.12.2026: WM-22 ist vor dem Update teilweise geprüft. Der Ingame-Nachvergleich und die drei Testblöcke sind offen. Keine technische oder gestalterische Endabnahme.

## Korrekturlauf 26.12.2026 · Ausgangspunkt 9ccb86c

Alle 29 Ergebnisse von 0.3.3.4 ausgewertet, einschließlich WM-22 bestanden. 18 bestanden, 3 fehlgeschlagen, 5 teilweise geprüft, 3 blockiert. WM-08 bleibt fehlgeschlagen und bewusst zurückgestellt bis zur Entfernung der Direktwahl im UI Refinement. Keine Änderung an dieser Variante.

Paket A · WM-17 aus dem Protokoll im Code nachvollzogen. Nach Kopf, Werkzeugleisten und horizontaler Instanzwahl bekamen Detail- und Baum-Child mit Höhe null nur den verbleibenden Rest. Der äußere Scrollbereich kann den kollabierten Child nicht vergrößern. Schmal entfällt der zusätzliche Detail-Child, der Baum behält fünf Textzeilen. Breite geteilte Bereiche bekommen mindestens zehn, der Editor für alle Layouts sechzehn Zeilen mit äußerem Scrollen. Die Materialtabelle erhält ebenfalls eine Untergrenze. Hierarchy und Sections nutzen ansonsten weiter den normalen Inhaltsfluss. Fenstergrenzen, Schlüssel und Datenformate unverändert. Lokal Roslyn mit API 15.0.5.0 und 401 Checks erfolgreich, darunter neun Höhenprüfungen. Ingame offen.

[AGENTS.md](../../../AGENTS.md) regelt dauerhaft Nutzerprüfung, gezielte Nachtests und technische Veröffentlichung im Auftrag. Frühere separate Freigabevorgaben ersetzt. Als Nächstes Dialogfokus, Scrollverhalten, Nachtestmatrix, CI und Release. Keine Ingame-Tests durch Work.

### Paket B · Dialoge und Scrollen

Paket A fa35629, [CI 52008446538](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52008446538) erfolgreich.

- WM-21 laut Protokoll nach HQ fehlgeschlagen. Direkte ImGui-Fenster meldeten den Dialogfokus nicht an Dalamuds WindowSystem. Die lokale Abfrage im Abbrechen-Button allein koordiniert das Schließen nicht mit dem Spiel. Nur der oberste aktive Dialog wird nun über WindowSystem mit RespectCloseHotkey gezeichnet. X und Hotkey nutzen denselben Rückweg wie Abbrechen. Bei zwei Schließsignalen schützt die Identität des gerenderten Dialogs den Aufrufer. Keine Tastatur-Hooks. Die Unterdrückung des Spielmenüs hängt von der aktiven Dalamud-Fokusverwaltung und der Eingabereihenfolge im Client ab. Der genaue Ablauf des ursprünglichen Tastendrucks und die Wirkung im Spiel sind nicht lokal beweisbar.
- WM-05 in einer separaten ImGui-Simulation nachvollzogen. Bei 570 px Breite rundete Auto-Fit den Abschluss von ca. 204,71 auf 204 px ab. Eine minimale Differenz genügte für eine Scrollbar. Nur Edit material nutzt als Mindesthöhe das aufgerundete Inhaltsende inklusive Polster plus einen Pixel Reserve vom letzten Frame, begrenzt auf den Arbeitsbereich. Weiterhin Auto-Fit und echtes Scrollen bei Überlauf. Keine gespeicherte Größenänderung.
- WM-07: ImGui hält den Scrollzustand des wiederverwendeten results-Child unabhängig von der neuen Suchliste. Pro neuem Picker werden äußere Ansicht und Ergebnisliste einmal auf Anfang gesetzt. Rückkehr aus einer Rückfrage verwendet dieselbe Sitzung.
- Lokal 404 Checks bestanden (neu auch Doppelabbruch, Rückkehr und veraltetes Schließsignal). Separate synthetische ImGui-Probe mit Testdaten, ohne Spiel und ohne Dalamud-Host: stabiler Materialdialog bei 12 bis 25 px Schrift ohne Scrollbalken, lange Bestätigung begrenzt, 300 Treffer, Scrollen über mehrere Frames erhalten und nach Neuöffnung bei null. Diese Probe prüft nicht die Spiel-Eingabe. Keine Änderungen an Speicherformaten oder Nutzerdaten. Alle Korrekturen ingame offen. Nächster Schritt Nachtestliste und abschließender Build.

### Paket C · Testkandidat 0.3.3.5

Paket B 573c5e3, [CI 52008867027](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52008867027) erfolgreich. Lokale Kompilierung mit Roslyn, 404/404 Prüfungen, Package.ps1 mit API 15, vierteiliger Version, ZIP-Inhalt, internem und externem Manifest und Installations-/Updatepfad erfolgreich. Vollständiger SDK-Build über Actions. [Nachtestliste](WINDOW_MANAGEMENT_TESTPLAN.md) enthält vier Korrekturen, fünf Teilfälle, drei blockierte Fälle und gezielte Dialogregressionen. Keine eigenständigen Spieltests, keine Migration, keine Änderungen an Projekt-, Vorlagen-, Fortschritts-, Cache- oder Einstellungsdaten. WM-08 bleibt nach Absprache nicht releasekritisch. Bei grünem Kandidaten ohne weitere Befunde folgt die Testveröffentlichung über den bestehenden Kanal, danach öffentliche Dateien prüfen und Nutzerabnahme abwarten.

### Technischer Abschlussbericht 26.12.2026 · vor der Nutzerabnahme

[SDK-Prüfung e583945](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52009102418) und [Veröffentlichung 3c7b5a4](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52009262527) erfolgreich. Beide mit 404 Checks, null Warnungen, null Fehlern und gültigem Paket 0.3.3.5. Keine bekannten releasekritischen Befunde. Der Einmalauslöser ersetzt technisch den hier nicht verfügbaren manuellen Workflow-Aufruf und galt nur für diesen Push auf main nach e583945. Im Dokumentationscheckpoint wieder entfernt. Quellcode zwischen Kandidat und Veröffentlichung unverändert.

- [Testrelease v0.3.3.5](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.3.5) über den einzigen Kanal. In Dalamud das vorhandene Repository aktualisieren und Project Tracker aktualisieren. Kein zweites Plugin installieren.
- [Repository-Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json) und [Installationspaket](https://github.com/InvaliderName/ffxiv-project-tracker/releases/download/v0.3.3.5/latest.zip) im Veröffentlichungsjob öffentlich heruntergeladen und jeweils per SHA-256 gegen die geprüften Artefakte bestätigt. ZIP-SHA-256: 8FCF4D0E93C2549078D204773EEE07094F5B9B5680CBEBEAEE47D5E34347BCFF. InternalName ProjectTracker, API 15, eingebettetes und externes Manifest sowie Installations- und Update-URL geprüft.
- Keine fachlichen Änderungen oder Datenmigration. Keine Ingame-Tests durch Work. Der Release belegt keine tatsächliche Eingabeverarbeitung im Spiel und keinen nutzerseitigen Updateerfolg. WM-08 bleibt fehlgeschlagen und ausgenommen. Keine weiteren Abweichungen vom Korrekturumfang.
- Zum Releasezeitpunkt stand die Ingame-Abnahme aus.

## Einordnung der Nutzerabnahme

**27.12.2026 · 0.3.3.5 im geprüften Umfang abgenommen.** Der Nutzer bestätigte ingame alle vier Korrekturen und die sieben gemeldeten Regressionen. Keine bestätigten Abnahmeblocker. [Einzelergebnisse und Prüfgrenzen](WINDOW_MANAGEMENT_TESTPLAN.md#nutzerabnahme-0335). Die 404 automatisierten Checks stammen aus der Releaseprüfung. Für diesen Dokumentationsabschluss erfolgten nur eine lesende Codeprüfung und Dokumentationsänderungen.

### WM-19 · Geometrie, Wiederöffnung und Escape

[Diagnostics.cs](../../../src/ProjectTracker/Diagnostics.cs) speichert die Liste offener Projektfenster nur bei gemeinsam aktiven Optionen unter Settings → Appearance. Erst „Separate navigation window“ blendet „Always open projects in separate windows“ ein. Erst darunter erscheint „Restore open project windows on startup“. Beim Laden berücksichtigt [Layout.Restore](../../../src/ProjectTracker.Core/Layout.cs) nur noch vorhandene Projekte. Ein manuell geöffnetes Pop-out allein aktiviert die Wiederöffnung nicht. Ohne alle drei Optionen ist das Ausbleiben erwartbar. Die konkrete Schalterstellung wurde nicht bestätigt. Größen und Positionen bleiben davon unabhängig erhalten.

[Editor.cs](../../../src/ProjectTracker/Editor.cs) sieht Escape zum Abbruch auch im Preseteditor vor, sofern der Editor Tastaturfokus hat und kein Dialog, keine Gruppenansicht oder Direktwahl, kein aktives Eingabeelement und kein Popup die Verarbeitung verhindern. Der Editor selbst läuft außerhalb des speziellen Dialoghosts in [Windows.cs](../../../src/ProjectTracker/Windows.cs). Die Beobachtung mit dem Spielmenü lässt sich ohne den konkreten Fokus- und Eingabezustand nicht abschließend erklären. WM-21 für untergeordnete Dialoge bleibt bestanden.

### WM-29 · Bestätigung und Sicherung

Bei bestehenden Projekten ruft [SaveDraft](../../../src/ProjectTracker/Editor.cs) die Änderungsvorschau auf. Nur wenn diese mindestens eine Struktur- oder Materialänderung meldet, ist „Save with backup?“ vorgesehen. Sonst wird direkt gespeichert. [Migration.Plan](../../../src/ProjectTracker.Core/Migration.cs) wertet etwa eine neu hinzugefügte Phase als Strukturänderung. Welcher Unterschied im Test tatsächlich erkannt wurde, ist unbelegt. Die beobachtete fehlende Abfrage bleibt eine Abweichung vom ursprünglichen Plan.

[ProjectStore.Edit und Storage.Write](../../../src/ProjectTracker.Core/Storage.cs) sichern beim Bearbeiten eines bestehenden Projekts den bisherigen Stand automatisch vor dem Ersetzen als `<Projekt-ID>.json.edit.<GUID>.bak` und lesen ihn zur Validierung zurück. Beim Ersetzen entsteht außerdem die reguläre `.json.bak`. Mehrere Dateien im Verzeichnis belegen für sich allein keine bestimmte Änderung. Der Zeit- und Inhaltsabgleich bleibt offen. WM-29 ist teilweise bestätigt.

WM-08 bleibt zurückgestellt. Monitorwegfall und Auflösungswechsel sind ungeprüft. [Kompatibilität und Absturz](../history/KNOWN_ISSUES-0.3.9.1.md#window-management-0335) bleiben dokumentiert. Nächster Abschnitt ist [UI Refinement](../../../ROADMAP.md), erst nach eigenem Auftrag.
