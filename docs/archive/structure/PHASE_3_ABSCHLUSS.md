# Abschlussbericht Phase 3 · Project Tracker 0.3.0.0

Stand 20.12.2026 · **Der Testlauf ist abgeschlossen. 29 von 32 Ingame-Fällen sind bestätigt, drei teilweise geprüft.** Die formale Abnahme durch den Auftraggeber bleibt offen. Der nächste Schritt ist die Konzeption der Oberfläche. Phase 4 wurde nicht begonnen.

## Ergebnis

Die alte Testansicht wurde durch einen gemeinsamen Arbeitsbereich für Projekte und Vorlagen ersetzt. Ein Projekt kann frei oder aus einer Vorlage entstehen. Unterschiedlich aufgebaute Instanzen teilen einen projektweiten Materialpool. Nur bewusst gewählte Gruppen koppeln Änderungen. Das Plugin liest Zustandsinformationen und führt keine Spielaktionen aus.

| Paket | Umgesetzt | Nachweis vor der Spielprüfung |
|---|---|---|
| A | Instanzen, Gruppen, Fusion, Vererbung, Speicherung, Migration | 220 Prüfungen nach dem Paket, weitere Regressionen im Abschluss |
| B | Haupttabs, integrierte und separate Navigation, Ordner, Projektfenster und Appearance | 224 Prüfungen kumuliert. Fensterzustände und Ordner im Datenmodell geprüft |
| C | Progress, Materials, Bestandsindikator, Icons, Balken und Filter | 228 Prüfungen kumuliert. Teilmengen und Filter geprüft |
| D | Gemeinsamer Editor, Auswahl, Gruppenverwaltung, Save as Preset, Vergleich und Synchronisierung | 235 Prüfungen kumuliert. Suche, unabhängige Kopien, Speicherung, Löschen geprüft |
| E | Diagnose, Layout, Regression, Paket, Release und Abnahmematrix | 245 Prüfungen kumuliert. Diagnosedaten, Geometrie, leere Projekte, unabhängige Instanzen und umbenannte Zuordnungen geprüft |

Alle Zahlen bezeichnen Prüfungen der Konsolen-Suite. Ein erfolgreicher Build belegt keine visuelle Prüfung. Die Konsolen-Suite lief getrennt vom Spiel. Die folgenden Ingame-Ergebnisse stammen aus der veröffentlichten Testversion.

## Architektur und bewusste Entscheidungen

- **Instanzen.** Definition 2 hält die Phasen in einer geordneten Liste. Jede Phase verweist über Target auf genau eine Instanz. Das vermeidet doppelte Speicherkopien und erhält bestehende IDs bei Sortierung und Umbenennung. Einmaliger Bedarf lässt sich in einer eigenen Phase einer einzigen Instanz erfassen. Duplikate beginnen ohne Fortschritt. Der Typ Preset dient als gemeinsames Definitionsformat. Standalone-Projekte besitzen keine Vorlagenbasis und erzeugen keine versteckte Vorlage.
- **Gruppen.** Group regelt die Synchronisierung der betreffenden Ebene. Link identifiziert zusammengehörige Kinder. Eindeutige Namen ermöglichen die erste Zuordnung. Vorhandene Inhalte bleiben beim Beitritt bestehen. Neue gemeinsame Phasen und Steps erhalten jeweils eigene Gruppen. Lokale Namen, Bindungen und Fortschritte bleiben getrennt.
- **Fusion.** Eine Kopie zeigt Ergänzungen und Konflikte. Zuordnungen haben Vorrang vor Namen. Bei konkurrierenden Inhalten wird pro betroffener Definition eine Quelle gewählt. Die Funktion bildet keine Summe konkurrierender Mengen. Erst die übergeordnete Speicherung validiert den vollständigen Entwurf verbindlich und sichert den vorherigen Stand.
- **Automatik.** Die erste aktive Einstellung auf dem Weg vom Projekt bis zum Ziel wirkt auf alle folgenden Ebenen. Mount- und Jobziele benötigen einen aktuellen Nachweis oder eine manuelle Bestätigung. Verbrauch und manuelle Aufgaben bleiben manuell. Inactive und Archived erhalten keine automatischen Buchungen. Gespeicherte Ausnahmen bleiben von den Messwerten getrennt.
- **Materialbedarf.** Die Phase besitzt den Gesamtbedarf. Der unverteilte Rest und offene Steps teilen sich den bereits für diese Phase angerechneten Bestand. Exklusive Qualitäten haben Vorrang vor Any. Die Materials-Tabelle zeigt Überschuss nur einmal. Für unbekannte Bestände bleibt die Fehlmenge unbekannt.
- **Abgleich.** Der Vergleich wertet Strukturen und Beziehungen unabhängig von den konkreten IDs aus. Updates verwenden die gemeinsame Basis, die lokale Definition und die neue Vorlage. Gelb bedeutet eine Abweichung. Bei Konflikten stehen beide Werte zur Wahl. Ungültige Kombinationen erfordern eine explizite Entscheidung. Gelöschte Vorlagen lassen vorhandene Projektkopien nutzbar.
- **Diagnose.** Ein Bericht aus ausgewählten technischen Feldern versorgt Anzeige, Zwischenablage und Export. Persönliche Namen, Charakter-IDs, Dateipfade und freie Fehlermeldungen fehlen bewusst. Item- und Ziel-IDs sowie Bestände bleiben für die Analyse sichtbar. Es gibt keinen automatischen Upload.

## Installation und Daten

Unter `/xlplugins` die vorhandene Installation aktualisieren. [Bestehendes Dalamud-Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json). [Bedienung und Erstinstallation](../history/README-0.3.9.1.md).

Das erste Laden sichert die bisherigen Verzeichnisse projects und presets unter backups/pre-v3-… und prüft die Kopien mit SHA-256. Die alte Ablage bleibt zusätzlich erhalten. Ein neuer Unterordner tracker-v3 im selben Pluginverzeichnis trennt den aktiven Bestand von den Testdaten. Die Testprojekte werden nicht übernommen. Die alte Konfiguration und der Inventarcache bleiben am bisherigen Ort. Erststart am 17.12.2026 per Screenshot bestätigt. Vier Haupttabs und leerer Projektbereich sichtbar. Lesender SHA-256-Vergleich aller 24 Dateien im bisherigen Projektordner und 8 Dateien im Vorlagenordner mit der Sicherung ergab 32 Übereinstimmungen. Die bisherige Itemauswahl ist gespeichert und der letzte Inventarstand stammt aus der Zeit vor dem Erststart. Diagnostics in 0.3.0.0 bestätigt Cached. Onyx stimmt mit dem gespeicherten Stand überein. 3 NQ und 7 HQ beim Retainer sowie 2 HQ in der FC-Truhe ergeben 12 insgesamt.

## Qualität und Grenzen

Die lokale Prüfung verwendete Roslyn, .NET 10 und installierte Dalamud-15.0.4.3-Referenzen. Alle 184 bisherigen und 61 zusätzlichen Prüfungen bestanden. Das lokale Paket mit beiden Assemblies und dem Pluginmanifest wurde geprüft. Die Prüfsummen lokal und in CI erstellter Pakete beziehen sich jeweils auf den eigenen Build.

Der [Windows-Build 50131416215](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215) zu [9235183](https://github.com/InvaliderName/ffxiv-project-tracker/commit/923518389623578823cf26b97f87b6be02d9d2ff) meldete Dalamud 15.0.4.3, 245 bestandene Prüfungen, 0 Warnungen, 0 Fehler und ein gültiges Paket 0.3.0.0. Das [CI-Artefakt](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50131416215/artifacts/17150613968) enthält latest.zip und repo.json. SHA-256 der inneren latest.zip laut Paketprüfung ist `33159A166C3E8DF8193DC374E0AEC4A7C6F68ADFCBB803BD81A2A0215F4FA869`.

**[Version 0.3.0.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.0.0) am 17.12.2026 veröffentlicht.** Der [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50132266819) zu [6e985ff](https://github.com/InvaliderName/ffxiv-project-tracker/commit/6e985ffaea3e18dd45f0b7e0212eed7239d41361) bestätigte 245 Prüfungen, 0 Warnungen und 0 Fehler. Der Veröffentlichungsjob hat beide Dateien über die öffentlichen URLs heruntergeladen und mit den jeweiligen Build-Dateien verglichen. Die SHA-256-Werte beziehen sich auf den Release-Build.

| Datei | SHA-256 |
|---|---|
| repo.json | `FB4CBA20E8B9B12396E495479B47FA116EA829A8BB79BE278CD06EFAD0CB3994` |
| latest.zip | `93529EEEB834FC8EBE7CCA8B1CF2945F67A746A04EF10C60BAC0FAE3DDC17C75` |

Der einmalige Push-Auslöser wurde nach der Veröffentlichung entfernt. Die damalige separate Freigabepflicht wurde durch [AGENTS.md](../../../AGENTS.md) abgelöst.

## Ingame-Ergebnisse vom 17. bis 20.12.2026

[Einzelprotokoll aller 32 Fälle](PHASE_3_TESTS.md) · [Blöcke 5 und 6 mit Nachprüfungen](PHASE_3_BLOCK_5_6.md) · [Entwicklungs- und Testverlauf](PHASE_3_PROGRESS.md)

| Bereich | Ergebnis im Spiel |
|---|---|
| Instanzen und Gruppen | Kopien starteten ohne übernommenen Fortschritt. Neue Phasen und Schritte erschienen in beiden gruppierten Instanzen. Nach dem Trennen blieben neue Schritte lokal. Der Abbruch einer Fusion ließ die gespeicherte Struktur unverändert. |
| Material und Quellen | Die FC-Truhe erhöhte den angerechneten Bestand von 10 auf 12 Onyx, ohne einen Abschluss zu buchen. Beim Wechsel von aktuellen zu zwischengespeicherten Daten und zurück blieben alle fünf geprüften Mengen und Fehlmengen stabil. |
| Vorlagen | Beide Entscheidungen beim Abgleich mit Version 2 blieben nach dem Neustart erhalten. Eine Variante behielt 120 Onyx und einen von zwei erledigten Schritten, die andere 150 Onyx und zwei offene Schritte. |
| Reset und Neustart | Alle acht Projekte luden ohne Warnung. Die Materialkopie behielt zehn Gruppen und sechs Quellen bei null Abschlüssen. Die Automatikkopie erfüllte beide Phasen wieder ohne Ausnahme. |
| Diagnose | Die 86 Zeilen aus der Zwischenablage stimmten nach Vereinheitlichung der Zeilenenden mit dem Dateiexport überein. Die Projektdateien blieben beim Export unverändert. |

### Drei teilweise geprüfte Fälle

- **13 · Validierung.** Der Editor blockierte das Speichern bei Überverteilung und zeigte beide Fehler an. Nach der Korrektur blieben die Meldungen bis zum nächsten Speicherversuch stehen. Nach der UI-Korrektur in Projekt und Vorlage prüfen, ob „Onyx (Any)“ erscheint und jeder behobene Fehler sofort verschwindet, während andere Fehler sichtbar bleiben.
- **17 und 25 · Unbekannter Bestand.** Im separaten Prozess blieben Bestand und Fehlmenge ohne Daten unbekannt. Der Nullfilter unterschied diesen Zustand von einem bekannten Nullbestand. In einer frischen Spielumgebung ohne Anbieter und ohne Cache noch Anzeige, Projektindikator und Filter prüfen. Den bestehenden Cache erhalten.

## Übergabe an die Konzeption

Die folgenden Punkte sind Arbeitsgrundlage für den Entwurf. Die veröffentlichte Version bleibt unverändert.

1. **Materialübersicht.** Heute zeigt die Tabelle beim Onyx-Beispiel 200 Restbedarf, 14 Bestand und 186 fehlend. Für die Projektansicht sind 300 Gesamtbedarf und **114 (100) / 300 · 38 %** vorgesehen. Die 100 aus erledigten Schritten sind in den 114 enthalten. Der Tooltip soll die 100 der Herstellung in der Instanz Produktion zuordnen und die 14 aus dem Bestand separat zeigen. Wie sich wiederkehrende Phasen- und Schrittnamen knapp unterscheiden lassen, bleibt offen. [Späterer Abschluss der Materialübersicht](../materials/MATERIALS_ABSCHLUSS.md)
2. **Gruppen und Konflikte.** Vor der Übernahme anzeigen, welche Elemente neu entstehen und welche zusammengehören. Im Test verbindet die Fusion Verpackung mit Verpackung und Versand mit Versand über beide Instanzen hinweg. Für Onyx die Wahl zwischen 120 und 150 samt Auswirkung auf die Verteilung erklären. JSON, interne Schlüssel und technische Gruppenangaben aus der Nutzeransicht heraushalten.
3. **Fenster und Lesbarkeit.** Alle gezielt geöffneten Fenster einmalig nach vorne holen. Lange Namen zugänglich machen, die Hierarchie lesbar ausrichten und leere Phasen verständlich kennzeichnen. Der Fokus ist eine ergänzende Prüfung außerhalb der 32 Fälle.
4. **Sprache.** Einheitlich Deutsch, Englisch oder Anpassung an die Spielsprache festlegen. Bei automatischer Auswahl die Ersatzsprache klären. Selbst vergebene Namen bleiben erhalten.

[Weitere Einschränkungen und frühere Restprüfungen](../history/KNOWN_ISSUES-0.3.9.1.md) bleiben dokumentiert. Der Bereich für integrierte Vorlagen ist weiterhin leer.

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

[Fortschrittsprotokoll](PHASE_3_PROGRESS.md) · [Architektur](../../../ARCHITECTURE.md) · [Entwicklungsregeln](../../../AGENTS.md)
