# Abschlussbericht Phase 3 · Project Tracker 0.3.0.0

Stand 17.12.2026. **Testversion veröffentlicht. Die visuelle und technische Ingame-Abnahme durch den Auftraggeber ist offen.** Die Testfreigabe für Phase 3 umfasst keine Folgephase.

## Ergebnis

Die alte Testansicht wurde durch einen gemeinsamen Arbeitsbereich für Projekte und Vorlagen ersetzt. Ein Projekt kann frei oder aus einer Vorlage entstehen. Unterschiedlich aufgebaute Instanzen teilen einen projektweiten Materialpool. Nur bewusst gewählte Gruppen koppeln Änderungen. Das Plugin liest Zustandsinformationen und führt keine Spielaktionen aus.

| Paket | Umgesetzt | Nachweis vor der Spielprüfung |
|---|---|---|
| A | Instanzen, Gruppen, Fusion, Vererbung, Speicherung, Migration | 220 Prüfungen nach dem Paket, weitere Regressionen im Abschluss |
| B | Haupttabs, integrierte und separate Navigation, Ordner, Projektfenster und Appearance | 224 Prüfungen kumuliert. Fensterzustände und Ordner im Datenmodell geprüft |
| C | Progress, Materials, Bestandsindikator, Icons, Balken und Filter | 228 Prüfungen kumuliert. Teilmengen und Filter geprüft |
| D | Gemeinsamer Editor, Auswahl, Gruppenverwaltung, Save as Preset, Vergleich und Synchronisierung | 235 Prüfungen kumuliert. Suche, unabhängige Kopien, Speicherung, Löschen geprüft |
| E | Diagnose, Layout, Regression, Paket, Release und Abnahmematrix | 245 Prüfungen kumuliert. Diagnosedaten, Geometrie, leere Projekte, unabhängige Instanzen und umbenannte Zuordnungen geprüft |

Alle Zahlen bezeichnen Prüfungen der Konsolen-Suite. Ein erfolgreicher Build belegt keine visuelle Prüfung. Es wurden weder der Spielclient bedient noch die installierte Version oder produktive Nutzerdaten für die Tests verändert.

## Architektur und bewusste Entscheidungen

- **Instanzen.** Definition 2 hält die Phasen in einer geordneten Liste. Jede Phase verweist über Target auf genau eine Instanz. Das vermeidet doppelte Speicherkopien und erhält bestehende IDs bei Sortierung und Umbenennung. Einmaliger Bedarf lässt sich in einer eigenen Phase einer einzigen Instanz erfassen. Duplikate beginnen ohne Fortschritt. Der Typ Preset dient als gemeinsames Definitionsformat. Standalone-Projekte besitzen keine Vorlagenbasis und erzeugen keine versteckte Vorlage.
- **Gruppen.** Group regelt die Synchronisierung der betreffenden Ebene. Link identifiziert zusammengehörige Kinder. Eindeutige Namen ermöglichen die erste Zuordnung. Vorhandene Inhalte bleiben beim Beitritt bestehen. Neue gemeinsame Phasen und Steps erhalten jeweils eigene Gruppen. Lokale Namen, Bindungen und Fortschritte bleiben getrennt.
- **Fusion.** Eine Kopie zeigt Ergänzungen und Konflikte. Zuordnungen haben Vorrang vor Namen. Bei konkurrierenden Inhalten wird pro betroffener Definition eine Quelle gewählt. Die Funktion bildet keine Summe konkurrierender Mengen. Erst die übergeordnete Speicherung validiert den vollständigen Entwurf verbindlich und sichert den vorherigen Stand.
- **Automatik.** Die erste aktive Einstellung auf dem Weg vom Projekt bis zum Ziel wirkt auf alle folgenden Ebenen. Mount- und Jobziele benötigen einen aktuellen Nachweis oder eine manuelle Bestätigung. Verbrauch und manuelle Aufgaben bleiben manuell. Inactive und Archived erhalten keine automatischen Buchungen. Gespeicherte Ausnahmen bleiben von den Messwerten getrennt.
- **Materialbedarf.** Die Phase besitzt den Gesamtbedarf. Der unverteilte Rest und offene Steps teilen sich den bereits für diese Phase angerechneten Bestand. Exklusive Qualitäten haben Vorrang vor Any. Die Materials-Tabelle zeigt Überschuss nur einmal. Für unbekannte Bestände bleibt die Fehlmenge unbekannt.
- **Abgleich.** Der Vergleich wertet Strukturen und Beziehungen unabhängig von den konkreten IDs aus. Updates verwenden die gemeinsame Basis, die lokale Definition und die neue Vorlage. Gelb bedeutet eine Abweichung. Bei Konflikten stehen beide Werte zur Wahl. Ungültige Kombinationen erfordern eine explizite Entscheidung. Gelöschte Vorlagen lassen vorhandene Projektkopien nutzbar.
- **Diagnose.** Ein Bericht aus ausgewählten technischen Feldern versorgt Anzeige, Zwischenablage und Export. Persönliche Namen, Charakter-IDs, Dateipfade und freie Fehlermeldungen fehlen bewusst. Item- und Ziel-IDs sowie Bestände bleiben für die Analyse sichtbar. Es gibt keinen automatischen Upload.

## Installation und Daten

Unter `/xlplugins` die vorhandene Installation aktualisieren. [Bestehendes Dalamud-Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json). [Bedienung und Erstinstallation](README.md).

Das erste Laden sichert die bisherigen Verzeichnisse projects und presets unter backups/pre-v3-… und prüft die Kopien mit SHA-256. Die alte Ablage bleibt zusätzlich erhalten. Ein neuer Unterordner tracker-v3 im selben Pluginverzeichnis trennt den aktiven Bestand von den Testdaten. Die Testprojekte werden nicht übernommen. Die alte Konfiguration und der Inventarcache bleiben am bisherigen Ort. Erststart am 17.12.2026 per Screenshot bestätigt. Vier Haupttabs und leerer Projektbereich sichtbar. Lesender SHA-256-Vergleich aller 24 Dateien im bisherigen Projektordner und 8 Dateien im Vorlagenordner mit der Sicherung ergab 32 Übereinstimmungen. Die bisherige Itemauswahl ist gespeichert und der letzte Inventarstand stammt aus der Zeit vor dem Erststart. Diagnostics in 0.3.0.0 bestätigt Cached. Onyx stimmt mit dem gespeicherten Stand überein. 3 NQ und 7 HQ beim Retainer sowie 2 HQ in der FC-Truhe ergeben 12 insgesamt.

## Qualität und Grenzen

Die lokale Prüfung verwendete Roslyn, .NET 10 und installierte Dalamud-15.0.4.3-Referenzen. Alle 184 bisherigen und 61 zusätzlichen Prüfungen bestanden. Das lokale Paket mit beiden Assemblies und dem Pluginmanifest wurde geprüft. Die Prüfsummen lokal und in CI erstellter Pakete beziehen sich jeweils auf den eigenen Build.

Der [Windows-Build 50131416215](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215) zu [9235183](https://github.com/InvaliderName/ffxiv-project-tracker/commit/923518389623578823cf26b97f87b6be02d9d2ff) meldete Dalamud 15.0.4.3, 245 bestandene Prüfungen, 0 Warnungen, 0 Fehler und ein gültiges Paket 0.3.0.0. Das [CI-Artefakt](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215/artifacts/17150613968) enthält latest.zip und repo.json. SHA-256 der inneren latest.zip laut Paketprüfung ist `33159A166C3E8DF8193DC374E0AEC4A7C6F68ADFCBB803BD81A2A0215F4FA869`.

**[Version 0.3.0.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.0.0) am 17.12.2026 veröffentlicht.** Der [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50132266819) zu [6e985ff](https://github.com/InvaliderName/ffxiv-project-tracker/commit/6e985ffaea3e18dd45f0b7e0212eed7239d41361) bestätigte 245 Prüfungen, 0 Warnungen und 0 Fehler. Der Veröffentlichungsjob hat beide Dateien über die öffentlichen URLs heruntergeladen und mit den jeweiligen Build-Dateien verglichen. Die SHA-256-Werte beziehen sich auf den Release-Build.

| Datei | SHA-256 |
|---|---|
| repo.json | `FB4CBA20E8B9B12396E495479B47FA116EA829A8BB79BE278CD06EFAD0CB3994` |
| latest.zip | `93529EEEB834FC8EBE7CCA8B1CF2945F67A746A04EF10C60BAC0FAE3DDC17C75` |

Der einmalige Push-Auslöser wurde nach der Veröffentlichung entfernt. Weitere Veröffentlichungen erfordern eine neue Freigabe.

## Offene Prüfungen

Fall 1 bestätigt. Das gespeicherte aktive Projekt hat eine benannte Instanz, eine offene Phase ohne Steps und keine Vorlagenbindung. Persönliche Quellen sind aktiv, die FC-Truhe ist ausgeschlossen. Progress zeigt Current und 10 von 120 Onyx Any (8 %). Materials zeigt für Onyx Any 120 Required, 10 Amount, 110 Missing und 8 %. Die Werte stimmen mit Progress überein. Auch nach der Duplizierung stimmt die Summe mit Progress überein. Sortierung und Filter bleiben offen. Fall 24 bestätigt. Nach Aktivierung der FC-Truhe ist die zusätzliche Quelle im Projekt gespeichert. Bei 120 Onyx Any steigt Amount von 10 auf 12, Missing fällt von 110 auf 108. Der Bestand deckt 10 % des Bedarfs. Kein Fortschritt wurde gebucht. Fall 12 bestätigt. Im ungespeicherten Entwurf zeigt der Editor für Onyx Any 100/120 und PartiallyAllocated in Gelb. 20 bleiben unverteilt. Die Projektdatei enthält weiterhin 120 und keinen Step. Bei 100/90 erscheint Overallocated in Rot. Der Speicherversuch meldet 10 Überschuss und lässt den Entwurf offen. Die Projektdatei bleibt bei Revision 2 mit Bedarf 120 ohne Step. Die Meldung nennt nur die Item-ID. Nach Korrektur auf 120 enthält Revision 3 einen Step mit 100 Onyx. Progress zeigt 12/20 direkt und 0/100 im Step. Die 12 vorhandenen Onyx zählen einmal. [Fall 25](PHASE_3_TESTS.md) ist teilweise bestätigt. Nach Aktivierung von Allagan Tools wechselte Diagnostics laut Nutzer ohne manuelle Aktualisierung von Cached zu Current. Der Cache enthält einen neueren Abruf mit unverändert 3 NQ und 9 HQ Onyx, davon 2 HQ in der FC-Truhe. Revision 7 enthält zwei ausgewählte Instanzen mit eigenen Step-IDs. Im Original bleibt ein Step abgeschlossen, die umbenannte Kopie startet offen. Progress rechnet die 12 Onyx nur im Original an. Aus 20 und 120 Restbedarf ergeben sich 140 insgesamt und 128 fehlende Onyx. Der Nutzer bestätigt in Materials für beide Instanzen zusammen 140 Required, 12 Amount und 128 Missing. Fall 4 bestätigt. Im Entwurf bleibt das Original gelb bei 100/120. Nur die Kopie zeigt mit zwei Steps zu 100 und 50 Onyx grün 150/150 (FullyAllocated). Vor dem Speichern enthält Revision 7 weiterhin zweimal 120 mit je einem Step. Progress und Revision 8 bestätigen nach dem Speichern im Original 120 mit einem abgeschlossenen Step zu 100 und in der Kopie 150 mit zwei offenen Steps zu 100 und 50. Revision 9 bestätigt eine gemeinsame Gruppe für beide Instanzen. Bestehende Phasen und Steps bleiben ungruppiert. Die Bedarfe von 120 und 150 Onyx bleiben erhalten. Nur der Step im Original ist abgeschlossen. Fälle 6 und 7 im Entwurf geprüft. Beide Instanzen zeigen die neue Phase mit Gruppensymbol. Die bisherigen Phasen behalten ihre Verteilung von 100/120 und 150/150. Vor dem Speichern enthält Revision 9 weiterhin nur die zwei ungruppierten Phasen. Prüfung der gemeinsamen Phasengruppe nach dem Speichern steht aus. Anschließend neue Steps in der Gruppe, Abbruch, Konflikte und Speicherung testen. Zuletzt Fenster, Skalierung, Drag & Drop, Icon-Zuordnungen und Diagnostics prüfen.

Bei nicht eindeutigen Namen oder überlappenden Fremdgruppen kann die Fusion eine Klärung verlangen. Komplexe Konflikte zeigen teilweise technische Werte. Eine Änderung der Anzeige ist erst nach der visuellen Prüfung zu bewerten. Der Bereich Built-in bleibt leer. Die [ausstehenden Prüfungen früherer Phasen](KNOWN_ISSUES.md) bleiben bestehen. Phase 4 wurde nicht begonnen.

## Gesicherte Arbeitsschritte

- [847322d](https://github.com/InvaliderName/ffxiv-project-tracker/commit/847322ddc6813dd6809a1983a1f22c9abdca38a0) P3-00 Record acceptance, permanent checkpoint rules and phase 3 scope
- [5483b2c](https://github.com/InvaliderName/ffxiv-project-tracker/commit/5483b2cd4d20533a974de6bc011cee1f09528d2c) P3-A1 Instanzmodell und Synchronisierung
- [8dc9207](https://github.com/InvaliderName/ffxiv-project-tracker/commit/8dc92072db87bc74d41d6caa6aadb9033e74b04c) P3-A Core und Regression
- [7899f94](https://github.com/InvaliderName/ffxiv-project-tracker/commit/7899f942a31701533a97b4adf92071f4713ef908) P3-B Navigation und Fenster
- [2ad86ce](https://github.com/InvaliderName/ffxiv-project-tracker/commit/2ad86ced19d642f840646cf0d49e30878a523a46) P3-C Projektansichten und Materialfilter
- [0efe357](https://github.com/InvaliderName/ffxiv-project-tracker/commit/0efe357dc1d79af37c7b5b851d565efd4022b31d) P3-D1 Gemeinsamer Editor
- [02f9b27](https://github.com/InvaliderName/ffxiv-project-tracker/commit/02f9b27c349ea184b2017dfe321824c692820d98) P3-D Editor und Verwaltung
- [cf811e4](https://github.com/InvaliderName/ffxiv-project-tracker/commit/cf811e44fe7fdd3f430e8a71c1d5e1b22c6825d9) P3-E1 Diagnose und Paketprüfung
- [9235183](https://github.com/InvaliderName/ffxiv-project-tracker/commit/923518389623578823cf26b97f87b6be02d9d2ff) P3-E2 Stabile Zuordnung nach Umbenennung

[Fortschrittsprotokoll](PHASE_3_PROGRESS.md) · [Architektur](ARCHITECTURE.md) · [Entwicklungsregeln](AGENTS.md)