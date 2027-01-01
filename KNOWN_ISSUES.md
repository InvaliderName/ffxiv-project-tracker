# Prüfstand und bekannte Einschränkungen

## 0.3.9.1 · Vorlagenaustausch abgenommen

[EX-01, HF-01 und HF-02](docs/archive/exchange/EXCHANGE_TESTPLAN.md) sind nutzerseitig bestanden. Für den Vorlagenaustausch sind keine Prüfungen offen.

## 0.3.8.1 · Materialübersicht abgenommen

[HF-01 und HF-02](docs/archive/materials/MATERIALS_HOTFIX_TESTPLAN.md) bestätigen die Behebung von UI-01 bis UI-04. Zur historisch nicht erreichten automatischen Bestandskonstellation siehe [M-02](docs/archive/materials/MATERIALS_TESTPLAN.md).

## 0.3.7.0 · Bedienung und Kompatibilität

Die Mengen sind ganze Zahlen bis 2.147.483.647 je Feld. Bei sehr schmalen Zeilen rücken die Zähler unter den Namen. NQ und HQ werden gemeinsam bestätigt. Keine Rückwärtskompatibilität älterer Plugin-Versionen mit neu gespeicherten Aufgaben oder manuellen Beständen.

**Stand 28.12.2026 · 0.3.6.1.** UI-Integration und Arbeitsbereich einschließlich der Korrekturen sind [abgenommen](docs/archive/workspace/WORKSPACE_HOTFIX_TESTPLAN.md). Frühere Prüfanweisungen und Statusangaben zu abgelösten Oberflächen dokumentieren den damaligen Stand. Sie sind keine aktuellen Abnahmeaufgaben. Unabhängige Befunde bleiben dokumentiert.

**0.3.1.1 · Historische Sichtprüfung.** In 0.3.1.0 fehlte bei einer abgeschlossenen Instanz die visuelle Trennung der Ebenen. Korrektur in Ansicht und Editor im Spiel gegen die HTML-Referenz prüfen, auch mit langen Namen und UI-Skalierung.

## Phase 3 · technische Testversion

**Lange Ordnernamen (19.12.2026).** Bei rund 290 Pixeln Breite schneidet die separate Projektnavigation den Testnamen „T19 Navigation und Materialvergleich mit besonders langem Ordnernamen“ ab. Im Test war kein Tooltip mit dem vollständigen Namen sichtbar. Ordnerverwaltung und Projekterhalt funktionieren.

**Sprachmix (offen).** Der Editor kombiniert englische Schaltflächen und Statuswerte wie „Save“ und „Overallocated“ mit deutschen Fehlermeldungen. Eine einheitliche Regel für alle Fenster, Dialoge, Statusangaben, Tooltips und Meldungen steht aus. Bei automatischer Auswahl sind unterstützte Sprachen und Ersatzsprache zu klären. Selbst vergebene Namen und Freitexte bleiben unverändert.

**Itemnamen in Validierungsfehlern (offen).** Im Project Editor erscheint bei Überverteilung „Item 27725 (Any)“. Projekt- und Preset-Editor sollen den gleichen Namen wie die Materialzeile anzeigen, hier „Onyx (Any)“. Die ID dient nur als Ersatz, falls der Name unbekannt ist. Im Preset-Editor noch zu prüfen.

**Fensterfokus (offen).** Der Project Editor öffnet sich laut Ingame-Rückmeldung hinter dem Hauptfenster. Für alle Plugin-Fenster gilt künftig dieselbe Regel. Beim gezielten Öffnen oder erneuten Aufrufen soll das Fenster einmalig in den Vordergrund kommen und den Eingabefokus erhalten. Die übrigen Fenster sind noch zu prüfen.

0.3.0.0 ist veröffentlicht. Beide Downloads sind geprüft. Erststart und Sicherung bestätigt. Cached in der Inventarsuche bestätigt. Bei aufgeklappter Inventarliste mit vielen leeren Quellen bleibt dem Bericht nur wenig Platz.

[Stand 20.12.2026](docs/archive/structure/PHASE_3_TESTS.md) · 29 bestätigt, 3 teilweise geprüft. [Nachweise](docs/archive/structure/PHASE_3_BLOCK_5_6.md) einschließlich vollständigem Neustart.

**Veraltete Fehler (13).** Nach Korrektur auf 150/150 blieben beide Meldungen bis zum erneuten Speicherversuch sichtbar. Nach Änderungen nur noch zutreffende Fehler anzeigen. Beide Editoren nachprüfen.

**Unbekannter Bestand (17 und 25).** Die Kernlogik unterscheidet unbekannt und null. Anzeige und Filter im Spiel in einer frischen Umgebung ohne Allagan Tools und ohne Cache nachprüfen.

Das Level-Feld nahm eingefügten Text („reaper“) an. Vor dem Speichern auf 100 korrigiert. Ob sich ungültige Werte speichern lassen, bleibt ungeprüft.

Bei Phasen ohne Steps erscheint „0 / 0 Open“. Eine reine Statusanzeige wäre verständlicher. Im Editor stehen die Namen hinter unterschiedlich vielen Bedienelementen. Dadurch ist die Hierarchie beim Überfliegen schwerer zu erkennen. Der Fensterfokus bleibt als ergänzende Prüfung offen. Die automatische Wiederverbindung in Diagnostics ist bestätigt. Der Built-in-Bereich bleibt absichtlich leer. Dialoge für komplexe Fusionskonflikte können technische Daten enthalten.

Die Gruppenfusion verweigert mehrdeutige Namen oder überlappende untergeordnete Fremdgruppen. Vor der Fusion Namen präzisieren oder Gruppen lösen. Die Vorschau zeigt teils JSON, interne Schlüssel oder Item-IDs. Bei Gruppensymbolen ist das Gegenstück unklar. In der Vorschau die betroffenen Instanzen, Konfliktwerte und entstehenden Verbindungen benennen.

## Phase 2.6 – technisch abgenommen, Einzelprüfungen offen

- [Abschlussbericht und Testmatrix](docs/archive/foundation/PHASE_2_6_ABSCHLUSS.md) – 9 Fälle bestätigt, 7 teilweise bestätigt, 4 offen. Beide Konfliktentscheidungen samt Sicherungen sind geprüft.
- Vorrangig offen sind die gemischte Phase, eine manuelle Zielkorrektur, das Wiederöffnen eines automatischen Steps (9–11) und die Übernahme unabhängig ergänzter lokaler und vorlagenseitiger Steps (19).
- Aktiven Job direkt abgleichen (4), Level-Sync prüfen (8) und Sonderfälle zu unbenutztem Mount-Item und geteiltem Jobindex nachholen (3, 5). Blue Mage wurde erfolgreich abgeglichen.
- Vorlagen- und Archivinhalt sowie Offline-Cache beim Update (1), Reset-Abbruch (14) und weitere Ausnahmen, Zielabschlüsse und Cached bei Ausfall nach Neuladen (17) bleiben offen.
- Die Testoberfläche vergibt Step-Namen automatisch und bietet kein Feld für individuelle Instanznamen.
- Bedienbarkeit für Phase 3 – bei erfülltem Ziel bleibt „Erledigt setzen“ sichtbar. Messwert, automatischen Phasenabschluss und optionale manuelle Korrektur klarer unterscheiden.
- Questfreischaltung, Zeitpunkt der ersten gültigen Mount-Abfrage und lokalisierte Katalogeinträge im Spiel prüfen. Negative Messungen bei fehlendem Nachweis nicht erzwingen.
- Technische Testansicht ohne vollständigen Editor. Rollen, Bindungen und Neuzuordnung entfallener Instanzen nur im Kern. Technische Konfliktpfade können IDs enthalten. Bei strukturell ungültigem Merge nur explizite Gesamtwahl. Keine weiteren Anbieter.
- Schemawechsel erst beim Schreiben. Vor einem Downgrade alte Dateien aus geprüften Sicherungen wiederherstellen. Automatisch erreichbare Ziele können nach Reset erneut abschließen.
- Alte offene Ingame-Prüfungen bleiben gültig.

## Phase 2.5 – offene Forschungsfragen, keine Fehler der Testversion

Die [Recherche und der spätere Testplan](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) sind dokumentiert. Insbesondere Jobzugang bei geteilter Erfahrung, Desynthesegrenze, Retainer-EP, Schiffsgenerationen, Slotfreischaltungen sowie Vollständigkeit nativer Lager sind vor einer Nutzung zu prüfen. Keine neuen Ingame-Tests in Phase 2.5.

## Phase 2 – Prüfstand für 0.2.0.0

Kernfunktionalität und durchgeführte Funktionstests am 16.12.2026 formal abgenommen. Die verbleibenden Prüfungen sind weiterhin offen und blockieren die Planung nicht.

Lokal wurden mit Roslyn, .NET 10 und den vorhandenen Dalamud-Referenzen 116 Prüfungen einschließlich 42 aus Phase 1 ausgeführt. Der [Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49614840504) bestätigte alle 116 Prüfungen, die Kompilierung der Testoberfläche ohne Warnungen und Fehler sowie die Paketprüfung. Der [Release-Job](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49615263367) bestätigte die veröffentlichten Downloads per Hashvergleich. Die wesentlichen Projektprüfungen im Spiel sind abgeschlossen. Offene Fälle sind separat gekennzeichnet.

### Datenerhalt beim Update

Bestätigt am 15.12.2026 für 0.1.0.1 → 0.2.0.0 bei deaktiviertem Allagan Tools. Itemauswahl, Cached, Abrufzeit, Lager- und Qualitätsmengen blieben erhalten. SHA-256 der Cache-Datei vor und nach dem Update identisch. Wiederverbindung in 0.2.0.0 mit Current und neuer Abrufzeit bestätigt. Anzahl aktiver Installationen noch nicht separat bestätigt.

Testentwurf in Version 0 mit drei gleich großen Steps, vollständiger Verteilung, einmaligem Qualitätsbedarf und materialfreier Aufgabe angezeigt. Erstes Speichern und Ablehnung der Überverteilung bestätigt.

1. In 0.1.0.1 ein Item mit bekanntem Bestand auswählen. Allagan Tools deaktivieren und Cached abwarten. Auswahl, letzten Abruf, Gesamt- und Einzelmengen notieren.
2. In /xlplugins Project Tracker im bisherigen Kanal auf 0.2.0.0 aktualisieren. Keine Neuinstallation, keine Cache-Dateien löschen.
3. Ohne Allagan Tools /ptracker öffnen. Version, genau eine aktive Installation, Cached, Item, Zeit und Einzelmengen vergleichen. Erst danach Allagan Tools aktivieren und selbstständigen Wechsel auf Current prüfen.

### Weitere Ingame-Prüfungen

| Fall | Ergebnis oder offenes Prüfziel |
|---|---|
| Preset mit 90 und drei Steps à 30 speichern, Soll auf 80 reduzieren | Bestätigt – Overallocated und 10 Überschuss. Entwurf mit 80 erhalten, Datei enthielt beim abgelehnten Speichern ausschließlich Version 1 mit 90 und drei Steps à 30. |
| Soll auf 100 korrigieren, neue Version speichern | Korrektur und Speicherung bestätigt. Auch unverändertes Speichern erzeugt eine neue Version. Drei erledigte Steps lassen wie vorgesehen 10 offen. In Instanz A setzt der manuelle Phasenabschluss den Rest auf 0. Nach Wiederöffnung bleiben alle drei Steps erledigt und der unverteilte Rest beträgt wieder 10. Im Spiel bestätigt. |
| Zwei Instanzen mit korrigiertem Soll | Bestätigt – 200 Any insgesamt plus einmal 5 NQ und 10 HQ. Exklusive Anforderungen zuerst bedient, keine Doppelanrechnung. Bestätigt – 90 erledigt in A, B unverändert. Die Testansicht zeigt die Fehlmengen je Qualitätsregel, keine zusätzliche Summe pro Item. |
| Quellen umschalten | Bestätigt – Company anfangs aus, nach Aktivierung im Projekt gespeichert. Der zusätzliche HQ-Bestand wurde einmal für HQ Only angerechnet. NQ Only, Any und Fortschritt blieben unverändert. |
| Ohne Anbieter und ohne Bestand | Im Spiel noch offen – Projektfortschritt und Rest sichtbar, Fehlmenge unbekannt. Mit Cache identische Berechnung wie Current. |
| Instanz A, materialfreien Step „Prüfen“ wieder öffnen | Im Spiel bestätigt – beim Entfernen des Hakens verschwindet auch der Haken der Phase „Aufgabe“. |
| Inactive, Archived, wieder Active | Im Spiel bestätigt – unter Inactive ließ sich ein Step ändern. Archived sperrte den Fortschritt. Nach der Rückkehr zu Active war der Fortschritt erhalten und wieder bearbeitbar. |
| Plugin neu laden | Im Spiel bestätigt – Preset-Version, Projekt, Status, Fortschritt beider Instanzen und Inventarquellen blieben erhalten. Der Restbedarf stimmte nach dem Neuladen weiterhin. Ein vollständiger Spielneustart wurde für diese Projektdaten noch nicht geprüft. |
| Vorschau einer Mengenänderung | Im Spiel bestätigt – das aktive Projekt bleibt auf v3 mit 100 pro Instanz und drei erledigten Steps in A. Die Vorschau für v6 zeigt die Umbenennung und 100 → 150. |
| Übernahme von v6 nach Mengenänderung | Im Spiel bestätigt – je Instanz 150 Onyx (Any). In A bleiben drei Steps erledigt (90 erledigt, 60 offen), in B bleiben 150 offen. Insgesamt 210 von 300 offen. Migrationssicherung lokal gelesen und SHA-256 geprüft – v3 mit 100 pro Instanz und drei erledigten Steps. |
| Neue Preset-Version, Step hinzufügen oder löschen | Vorschau im Spiel bestätigt – v8 meldet die Umbenennung und das Entfernen von Step 3. In v6 ist Step 3 noch in beiden Instanzen sichtbar. A hat zwei erledigte Steps und 90 offen, B hat 150 offen. Nach Übernahme von v8 fehlt Step 3 in beiden Instanzen. In A bleiben Steps 1 und 2 erledigt und die Materialphase offen. Restbedarf unverändert bei 90 + 150 = 240 (Any). Lokaler Vergleich der v6-Sicherung mit v8 bestätigt gültige SHA-256-Prüfsummen, identische IDs der verbliebenen Steps und unveränderten Fortschritt. |
| Reset abbrechen, dann bestätigen | Im Spiel bestätigt – Abbruch ohne Änderung, nach Bestätigung je 150 offen und 0 erledigt. Lokaler Vergleich mit der Reset-Sicherung (SHA-256 geprüft) bestätigt drei erledigte Steps vor dem Reset und leeren Fortschritt danach. Projekt-ID, Name, Definition v6, Instanzauswahl, Status und Quellen blieben erhalten. Keine Wiederherstellung durchgeführt. |
| Vorlage duplizieren und Original löschen | Im Spiel bestätigt – nach dem Duplizieren und Löschen der Originalvorlage blieb das bestehende Projekt mit Fortschritt und Materialberechnung nutzbar. |

Die technische Oberfläche bearbeitet Mengen, Steps und die synthetische Struktur in begrenztem Umfang. Individuelle Owner-Ausschlüsse und Neuzuordnung entfallener Instanzen sind Kernfunktionen ohne eigene Bedienelemente. Sicherungen verbleiben lokal. Bei Datenfehlern siehe [Wiederherstellung](ARCHITECTURE.md). Vollständiger Editor und visuelle Migrationsvorschau folgen erst nach separater Freigabe.

## Phase 1 – lokal geprüft (erster Stand)

Windows, Dalamud 15.0.4.3, Referenz Allagan Tools 1.15.1.1. Roslyn-Kompilierung gegen lokale .NET-10- und Dalamud-Assemblies. 28 synthetische Kernprüfungen bestanden. Paketinhalt, Assembly-Versionen und JSON lokal geprüft. Dies ist kein SDK-/Actions-Lauf und kein Nachweis des Verhaltens im Spiel.

## GitHub Actions

[Build 5](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49479338343) für 0.1.0.1 bestanden. 42 Prüfungen, keine Compilerwarnungen oder Fehler. ZIP und Manifest nach Veröffentlichung per Hashvergleich bestätigt.

[Build 3](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49476606521) unter Windows mit .NET SDK 10.0.405, Dalamud.NET.Sdk 15.0.0 und Dalamud 15.0.4.3. 36 synthetische Prüfungen bestanden, Build ohne Compilerwarnungen und Fehler. Paket und Manifest validiert. Keine Aussage über die tatsächliche IPC im Spiel.

## Phase 1 – verbleibende Punkte


- Öffentliche Downloads von repo.json und latest.zip per SHA-256 im Release-Job bestätigt. Custom Repository für die installierte Version bestätigt. Datenerhalt beim Update auf 0.2.0.0 bestätigt. Lokales .NET SDK fehlt.
- Owner erscheinen als IDs. Nur erfasste Quellen des aktiven Charakters werden summiert. Eine noch nie erfasste Quelle fehlt in der Liste. Verfügbarkeit und Entnahmerechte in der FC sind nicht geprüft.
- Leerantworten oder dauerhaft entfernte bisherige Lager können den Cache auf Cached halten. Echte Owner-Wechsel und leere Lager im Spiel prüfen. Keine automatische Löschung. Dateien vorher sichern.
- Numerisches IPC-Format ohne explizite Versionskennung. Nach Allagan-Tools-Updates erneut mit bekannten Beständen vergleichen. Gleichzeitige Umlagerungen können bis zur Folgeabfrage sichtbar sein.
- Last beim ersten Aufbau der lokalen Itemliste und bei vielen Ownern im Spiel prüfen. Bei defekter Hauptdatei und ebenfalls ungültiger Sicherung ist ein neuer erfolgreicher Abruf nötig.

## Phase 1 – Kernfunktionalität abgenommen, Einzelprüfungen teilweise offen

Am 15.12.2026 bestätigte Dalamud das Update auf 0.1.0.1. Erster erfolgreicher Abruf nach dem Slotfehler in 0.1.0.0. Itemauswahl und Mengen der Anzeige stimmen mit den lokalen Dateien überein. Inventar, beide Saddlebags, Retainer, FC-Truhe und Kristalle erscheinen als Quellen. Bei einer Kristallsorte stimmen alle positiven Einzelmengen und die Summe mit Allagan Tools überein. Für die Saddlebags fehlt der Mengenvergleich. Alle nicht ausdrücklich bestätigten Prüfungen bleiben offen.

| Test | Erwartung |
|---|---|
| Start mit Allagan Tools | Bestätigt für 0.1.0.1 – verbunden und Current |
| Start ohne Anbieter und ohne Cache | Platzhalter statt Null und verständliche Meldung |
| Deaktivieren im Betrieb | Bestätigt – Wechsel auf Cached, Bestand erhalten, Itemwechsel im Cache möglich |
| Plugin oder Spiel ohne Anbieter neu starten | Bestätigt nach Spielneustart mit deaktiviertem Allagan Tools – Cached, Itemauswahl, Abrufzeit, Summe und Einzelmengen unverändert |
| Anbieter wieder aktivieren | Bestätigt – ohne manuellen Abruf von Cached auf Current gewechselt, neuer Zeitstempel bei unveränderten Einzelmengen und gleicher Summe |
| Neustart ohne Cache mit Anbieter | Erster gültiger Abruf erzeugt Bestand |
| Item erhalten, dann entfernen | Passende Zu- und Abnahme nach Aktualisierung |
| Stapel zum Retainer verschieben und zurück | Hinweg für Kristalle im Cache bestätigt. Abgang und Zugang gleich groß, Gesamtbestand unverändert. Automatische Aktualisierung vom Nutzer bestätigt. Rückweg offen. |
| Mehrmals aktualisieren, Stapel aufteilen | Keine doppelten Mengen |
| HQ und NQ vergleichen | Bestätigt nach Qualitätsreduktion und Umverteilung. Beide Teilmengen und Summe stimmen über drei Quellen hinweg. |
| Beide Saddlebags separat öffnen | Richtige Zuordnung, Premium nur sofern verfügbar |
| FC-Truhe öffnen | Bestätigt – die im Spielprotokoll belegte HQ-Einlagerung erscheint einmal beim FC-Owner und einmal in der Gesamtsumme. |
| Charakter wechseln und zurück | Ingame mangels Zweitcharakter nicht durchführbar. Charaktertrennung nur automatisiert geprüft. |
| Aktualisieren anklicken | Neuer Zeitstempel bei Erfolg, alter Stand bei Fehler |
| Plugin aktualisieren | Versionswechsel, Itemauswahl und Cache bestätigt. Anzahl aktiver Installationen noch offen. |

Ohne Cache mit einem bisher ungenutzten Charakter testen. Vor dem Update ausgewähltes Item und Mengen notieren. Für den Cache-Test nach dem Update Allagan Tools zunächst deaktiviert lassen.

## 3.1 · Prüfung offen

Native Darstellung, Skalierung und Fokus im Spiel abnehmen. Phase 3 Nr. 13, 17 und 25 gezielt nachprüfen. Keine Löschung des bestehenden Caches.

Gegenüber dem Webentwurf sind Tabellen separat scrollbar, Gruppen ab 49 seitenweise erreichbar und Konflikte vertikal angeordnet. Browservergleich im Spiel bei 650/1050/1450 px nachholen. Diagnosebericht und unerwartete Laufzeitfehler können technische Originaltexte enthalten.

## A2 · Individuelle Anforderungen und B1 · Matrixmodell

Ingame-Sichtprüfung und Update ausstehend. Die vorherige Version liest strikt und kann Dateien mit neu gesetzter Individual-Markierung nicht öffnen. Vor einem Downgrade gesicherte kompatible Daten verwenden. Kein Zugriff auf produktive Daten.

## B2 · Gruppenmatrix

Bei mehr als 48 Gruppen pro Ebene bleiben zusätzliche Seiten mit horizontaler Bildlaufleiste. Bei sehr kleinen Höhen kann auch das Einstellungsfenster scrollen. Lange Namen sind gekürzt, der vollständige Pfad steht im Tooltip. Im Spiel Schriftzeichen, Skalierung und Gruppenklicks prüfen.

## C1 · Integration 0.3.2.0

Keine Rückwärtsfreigabe für ältere Programmversionen nach dem Speichern individueller Zeilen. Vor dem Update vollständige Sicherung behalten. Spielschrift, Skalierung und reale Bedienung noch offen.

UI Lab · Nur visuelle Beispiele, keine echte Synchronisierung oder Fortschrittsberechnung. Schrift und Fenstergrößen im Spiel noch ungeprüft.

## 3.3 · Editor und Gruppen

Die ImGui-Probe verwendet eine Ersatzschrift. Lange Namen werden teilweise gekürzt und per Tooltip ergänzt. Schrift, DPI, Dialogfokus, Scrollen und Update im Spiel bleiben offen. Frühere Matrixprüfungen durch die Editorfälle ersetzen. Offene fachliche 3.2-Fälle bleiben gültig.

3.3.1 · Bei geringer Breite bleiben der horizontale Instanzstreifen und das Gruppen-Popover aktiv. Dort gibt es keine vertikale Trennlinie. Prüfung mit Spielschrift und DPI steht aus.


## Lab-Integration B

Reale Schrift, Hover, Scrollen und Laufzeit bei vollständig geöffnetem Großprojekt noch ingame prüfen. Lokale Messwerte und Unterschiede siehe [Vergleich](docs/archive/ui/UI_LAB_PROGRESS.md).


0.3.3.3 · Kompakte Bedienflächen und Umbruch des Kopfbereichs bei Spielschrift, langer deutscher Beschriftung und individueller UI-Skalierung ingame prüfen. Sehr lange Namen bleiben per Tooltip lesbar.

## Window Management 0.3.3.5

Am 27.12.2026 im geprüften Umfang abgenommen. [Nutzerergebnisse](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md#nutzerabnahme-0335) · [Codeeinordnung](docs/archive/ui/WINDOW_MANAGEMENT.md#einordnung-der-nutzerabnahme). Die vier Korrekturen sind bestätigt.

- **WM-08** bleibt fehlgeschlagen und bewusst zurückgestellt. Direct Selection wurde im UI Refinement entfernt. Sidebar und Popover bleiben.
- **WM-19** · Escape öffnete das Spielmenü bei offenem Preseteditor. Auslöser ungeklärt. Wiederöffnung von Pop-outs ist an drei Einstellungen gebunden. Deren Zustand beim Test ist unbekannt.
- **WM-26** · Bei „Enable multi-monitor windows“ konnte ein Klick auf X den Fokus und den Mauszeiger zurück ins Spiel versetzen. Nach Abschalten der FFXIV-Mausbegrenzung schloss das externe Fenster auch im Wiederholungstest sofort. Interne Ursache offen, kein Plugin-Defekt nachgewiesen. Monitorwegfall und bei WM-27 der Auflösungswechsel wurden bewusst ausgelassen.
- **WM-29** · Keine separate Sicherungsfrage beobachtet. Backup-Dateien vorhanden, Prüfung des konkreten Vorzustands anhand von Zeit und Inhalt offen.
- **UX** · Freiflächen in Sections und fehlende Rückfrage beim Verwerfen ungespeicherter Entwürfe sind für UI Refinement vorgemerkt.

### Einmaliger Absturz während der Nutzerprüfung

Ohne aktive Eingabe trat eine `System.AccessViolationException` auf. Im sichtbaren Stack standen unter anderem folgende Aufrufe.

- `Dalamud.Interface.ImGuiBackend.Helpers.ReShadePeeler.BelongsInReShadeDll`
- `Dalamud.Interface.ImGuiBackend.Helpers.ReShadePeeler.IsReShadedComObject`
- `Dalamud.Interface.ImGuiBackend.Renderers.Dx11Renderer.ViewportData.CreateDComposition`
- `Dalamud.Interface.ImGuiBackend.Renderers.Dx11Renderer.ViewportHandler.OnCreateWindow`
- `ImGui::UpdatePlatformWindows`

Project Tracker erschien im sichtbaren Ausschnitt nicht. ReShade blieb installiert und aktiv. Nach dem Neustart konnte der Nutzer die Tests abschließen, ohne einen weiteren Absturz zu melden. Das TSpack liegt gesichert beim Nutzer und wurde nicht analysiert. Ursache ungeklärt, kein Zusammenhang mit Project Tracker oder ReShade nachgewiesen. Kein bestätigter reproduzierbarer Plugin-Fehler. Bei Wiederholung gegebenenfalls gesondert untersuchen.

## UI Refinement · historischer Prüfstand vor der UI-Integration

WM-08 bleibt historisch fehlgeschlagen. Die Bedienvariante ist im Entwicklungsstand entfernt, die beiden verbleibenden Varianten und der Rückfall alter Einstellungen benötigen Nutzerprüfung. Der neue Entwurfsschutz einschließlich Escape und der Wechsel zwischen Dialog- und Editorfokus sind ingame offen.

Die Zwischenabnahme im Lab umfasst feste Spalten und Settings. Spalten können am Ende unterschiedlich lang sein. Bei schmalem Editor bleibt das Popover die Ausweichdarstellung der Seitenleiste. Reale Eingabefolge, Skalierung und Leistung sind im [Testplan 0.3.4.0](docs/archive/ui/UI_REFINEMENT_TESTPLAN.md) offen. Keine belegte neue releasekritische Störung.

## UI-Integration bis 0.3.5.3 · abgenommen

[Abnahme](docs/archive/ui/UI_INTEGRATION_TESTPLAN.md) und [Hotfix](docs/archive/ui/UI_INTEGRATION_HOTFIX_TESTPLAN.md) abgeschlossen. Keine offenen Befunde aus diesen Abläufen.

## 0.3.5.4

[D-01](docs/archive/ui/UI_INTEGRATION_DETAILS_TESTPLAN.md) abgeschlossen. Der gewünschte Umbruch ist in 0.3.5.5 umgesetzt, [D-02](docs/archive/ui/UI_INTEGRATION_DETAILS_TESTPLAN.md#d-02) nutzerseitig bestanden.

### Sporadischer Fokusverlust bei mehreren Fenstern · Nutzerbefund vom 28.12.2026

Im Abnahmekontext 0.3.5.4 meldet der Nutzer, dass das erwartete Fenster bei „Create Project“ aus einem Preset nicht in den Vordergrund kam. Beim direkten zweiten Versuch funktionierte der Fokus laut Nutzer. Laut weiterer Rückmeldung tritt das Problem sporadisch auch bei anderen Fenstern auf. Die weiteren Fenstertypen sind noch nicht benannt. Eine gemeinsame Ursache ist nicht nachgewiesen. Ein verlässlicher Auslöser ist noch unbekannt. Erwartet wird beim Aufruf der Projekteditor mit dem neuen Entwurf. Ob der Editor hinter dem Hauptfenster lag oder erst das Projektfenster nach Save betroffen war, ist noch zu klären. Keine Aussage über Escape oder Datenverlust.

Beim Beispiel „Create Project“ rufen der Button und das Vorlagen-Kontextmenü FromPreset und Start auf. Start fordert Editorfokus an. Die Fokuskorrektur HF-02 für blockierende Unterdialoge greift bei einem eigenständigen Editor nicht. Ursache offen, keine Korrektur oder eigene Ingame-Prüfung. Getrennt von HF-02 und D-01 verfolgen.

Untersuchung 28.12.2026 · WindowFlow.Take verbraucht eine Anforderung vor Begin. Hauptfenster, Navigation und Pop-outs verwenden SetNextWindowFocus. Für aktive Editoren und Dialoge verwendet Windows.cs BringToFront. In der lokal geprüften Dalamud-Version 15.0.5.0 setzt Window.BringToFront bei geöffnetem Fenster RequestFocus. WindowHost.DrawInternal gibt dies einmal an SetNextWindowFocus weiter und löscht die Anforderung. Der Tracker prüft bei verwalteten Fenstern im selben Frame zusätzlich IsWindowFocused und setzt ggf. SetWindowFocus. ObserveOwner reagiert auf einen erneut fokussierten gesperrten Aufrufer eines Dialogs.

Ein späterer Fokuswechsel wäre bei frei bedienbaren Fenstern damit nicht von einem absichtlichen Wechsel unterscheidbar. Weder ein solcher Ablauf noch ein allgemeiner Dalamud-Fehler ist nachgewiesen. Keine Änderung der Fokussteuerung. Beim nächsten zufälligen Auftreten wären Aufrufer, Zielfenster, Zeitpunkt (Öffnen oder Speichern), Monitor und Reaktion auf Tastatureingabe hilfreich.
