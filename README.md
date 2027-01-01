# Project Tracker

**Aktueller Stand · [0.3.9.1 vollständig im vereinbarten Umfang abgenommen](docs/archive/exchange/EXCHANGE_ABSCHLUSS.md).** Die aktive Feature-Entwicklung pausiert auf unbestimmte Zeit. Die [Roadmap](ROADMAP.md) enthält alle weiteren Vorhaben.

[0.3.8.0 · Materialübersicht und Herkunft](docs/archive/materials/MATERIALS_ABSCHLUSS.md) · [Fachliche Abnahme](docs/archive/materials/MATERIALS_TESTPLAN.md) · [Tabellenkorrektur 0.3.8.1](docs/archive/materials/MATERIALS_HOTFIX_TESTPLAN.md)

[0.3.7.0 · Eigene Aufgaben und manueller Bestand](docs/archive/tasks/FUNCTIONS_ABSCHLUSS.md) · [Nutzerabnahme bestanden](docs/archive/tasks/FUNCTIONS_TESTPLAN.md)

Dalamud-Plugin für eigene FFXIV-Projekte. Das Plugin liest Fortschrittsziele und optionale Inventardaten. Spielaktionen bleiben manuell.

[Roadmap](ROADMAP.md) · [Nutzerabnahme 0.3.6.1 bestanden](docs/archive/workspace/WORKSPACE_HOTFIX_TESTPLAN.md) · [Abnahme 0.3.6.0](docs/archive/workspace/WORKSPACE_TESTPLAN.md) · [Umsetzung](docs/archive/workspace/WORKSPACE_PROGRESS.md)

[Hotfix 0.3.5.3 · abgenommen](docs/archive/ui/UI_INTEGRATION_HOTFIX_TESTPLAN.md) · [Abgeschlossene UI-Abnahme](docs/archive/ui/UI_INTEGRATION_TESTPLAN.md) · [Funktionsmatrix](docs/archive/ui/UI_INTEGRATION_MATRIX.md) · [Integrationsstand](docs/archive/ui/UI_INTEGRATION_PROGRESS.md)

Aufruf über `/ptracker`. **Bibliothek** öffnet den letzten Bibliotheksbereich, ohne die Ansicht zu wechseln. **Arbeitsbereich** führt aus Einstellungen oder Diagnose direkt zum letzten Projekt oder zur letzten Vorlage im Hauptfenster zurück. Rechtsklick öffnet das jeweilige Menü. Einträge auf Ordner oder „Ohne Ordner“ ziehen. Zum Sortieren oberhalb oder unterhalb der Mitte einer Zielzeile ablegen. Ordner bleiben auf einer Ebene. Im Tab Fortschritt stehen Suche und Ansicht für Aufklappaktionen zur Verfügung. Notizen stehen in der Zeile. Im Editor öffnet die Gruppenkennung die Zuordnung, das Punktmenü die Strukturaktionen. „Phasenbedarf bearbeiten“ öffnet die Gesamtmengen. Bei zugeklappter Bearbeitung erscheinen nur unzugeordnete Mengen über den Steps.

## Vorlagen teilen · 0.3.9.1

Unter **Bibliothek → Vorlagen → Eigene** eine gespeicherte Vorlage rechts anklicken und **In Zwischenablage exportieren** wählen. Den kompletten Text einschließlich `ProjectTrackerPreset:1:` kopieren oder separat aufbewahren. Namen, Beschreibungen und Notizen sind enthalten. Bitte vor dem Teilen auf persönliche Angaben prüfen. Fortschritte, Inventare, Charakterbindungen, Ordner und Versionshistorien bleiben lokal.

Mit **Aus Zwischenablage importieren** entsteht direkt eine unabhängige eigene Vorlage ohne Ordner. Bei Namensgleichheit folgt ein Zusatz wie „(2)“. Der Import ersetzt keine bestehende Vorlage. Beim Export aus einem geöffneten Bearbeitungskontext zählt der letzte gespeicherte Stand.

Dalamud zeigt pro Import oder Export eine Meldung für etwa zehn Sekunden. Du kannst sie vorher schließen.

[Format und Grenzen](ARCHITECTURE.md) · [Technischer Abschluss](docs/archive/exchange/EXCHANGE_ABSCHLUSS.md) · [Nutzerabnahme](docs/archive/exchange/EXCHANGE_TESTPLAN.md)

## Eigene Aufgaben

Im Projekt- oder Vorlageneditor bei Phase oder Step über **… → + Eigene Aufgabe** Namen, optionale Beschreibung und Zielmenge eintragen. Im Gruppenverbund „Gemeinsam“ oder „Individuell“ wählen. Das Menü an der Aufgabe bietet Bearbeiten, Duplizieren, Verschieben und Entfernen. Den gesamten Entwurf speichern.

Im Projekt die Phase bzw. den Step aufklappen. Für Ziel 1 genügt die Checkbox. Bei größeren Zielen mit + und − zählen oder eine Menge eingeben und Enter drücken. Die Checkbox setzt auf das Ziel oder zurück auf null. Das Bestätigen eines übergeordneten Abschlusses erfüllt enthaltene Aufgaben. Eine Korrektur unter das Ziel öffnet betroffene Abschlüsse wieder. Automatik zählt keine Ereignisse. „Manuellen Step-Abschluss verlangen“ erzwingt weiterhin den bewussten Abschluss des Steps.

## Manueller Bestand

Projekteinstellungen → Inventarquellen → **Manueller Bestand** wählen, in den Entwurf übernehmen und Projekt speichern. Unter **Materialien → Bearbeiten** beide Bestände für das ganze Projekt eingeben. Speichern bestätigt auch 0/0. Ohne Eintrag steht „?“. „Als unbekannt markieren“ entfernt die Erfassung des Items. NQ und HQ gelten gemeinsam für alle Vorkommen dieses Items. Ein Tooltip zeigt beide gespeicherten Werte.

Automatisch verwendet ausschließlich Allagan Tools bzw. dessen Cache. Ein Ausfall wechselt den Modus nicht. Beim Umschalten bleiben beide Quellen getrennt erhalten. Manuelle Bestände selbst aktualisieren, auch nach Abgaben. Volle Deckung schließt keinen Schritt ab. Reset erhält den Bestand. Eine Projektkopie startet mit unabhängig kopiertem Bestand und ohne Fortschritt. Vorlagen enthalten keine Bestände.

## Installation

Voraussetzungen sind XIVLauncher mit Dalamud API 15 und optional Allagan Tools (Referenz 1.15.1.1). Für die erste Bestandsabfrage muss Allagan Tools aktiv sein.

Für die aktuelle Testversion unter /xlsettings → Experimental → Custom Plugin Repositories die folgende Adresse hinzufügen, aktivieren und speichern.

    https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json

Unter /xlplugins nach Project Tracker suchen und installieren. Weitere Versionen erscheinen im selben Kanal.

## Bedienung ab 0.3.1.0

Ab 0.3.1.1 zeigt Hybrid bei mehreren Instanzen eine Kartenauswahl. Bei einer Instanz steht die ganze Breite für die Struktur zur Verfügung. Details zum Zielstatus stehen im Tooltip.

[Stand von Phase 3](docs/archive/structure/PHASE_3_ABSCHLUSS.md) · [Aktuelle Testversion](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest) · [Window Management und Nutzerprüfung](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md)

Öffne `/ptracker`. Die erste Nutzung legt im vorhandenen Konfigurationsverzeichnis einen aktiven Bestand unter `tracker-v3` an. Die alten Testprojekte und Vorlagen erscheinen dort absichtlich nicht. Vorhandene Originale bleiben zusätzlich zur geprüften Sicherung unter `backups/pre-v3-…` bestehen. Itemauswahl und Allagan-Tools-Cache werden weiterverwendet.

1. Unter **Library → Projects → + Project → Empty Project** einen Namen eingeben. Die erste Instanz heißt Default. Über **… → Rename** ändern. Über **+ Phase** eine Phase anlegen.
2. **+ Item** öffnet die Suche. Teilstrings, IDs und Sternmuster wie `* Ingot` funktionieren. Mengen vor der Auswahl eingeben oder mit **Set all** auf die Auswahl anwenden. Einzelmengen sind bearbeitbar. Pro Item ist ein neuer Step möglich.
3. **+ Step** legt einen leeren Schritt an. Die Step-Zuordnung teilt den Phasenbedarf auf. Weiß, Gelb, Grün und Rot bedeuten unverteilt, teilweise, vollständig und überverteilt. Der Tooltip zeigt die Mengen. Erst **Save** schreibt die vollständige gültige Definition.
4. Über **+ Goal** einen Job mit Mindestlevel oder ein Mount wählen. **Auto** gilt auch für spätere Kinder. Rechtsklick auf das Ziel erlaubt manuelle Ausnahmen. Inventarbesitz erledigt keinen Materialverbrauch. Ein einmaliger Bedarf gehört in eine Phase genau einer Instanz.
5. Über **Project Settings** die Quellen einstellen. Die FC-Truhe ist zunächst ausgeschlossen. **Apply to draft** und danach **Save** verwenden. Bei einer Gruppierung bleiben alte Inhalte individuell. Erst **Merge Structures** führt sie nach Vorschau zusammen. Hierarchiestufen getrennt gruppieren.
6. **Progress** zeigt direkte und zugeteilte Mengen getrennt. **Materials** zeigt den Gesamtbedarf einschließlich abgeschlossener Mengen. Die Werkzeugleiste bietet Suche, Sortierung und Filter. Ein Fragezeichen steht für unbekannten Bestand. Klick auf den Inventarstatus aktualisiert die Bestände.
7. Rechtsklick auf einen Projektnamen für Bearbeitung, Duplikat, Ordner, Status, Reset, Löschung und **Save as Preset**. Unter **Library → Presets → Custom** eine Vorlage bearbeiten oder ein Projekt anlegen. Ein gelber Vorlagenname kennzeichnet eine Abweichung. Anklicken öffnet den Vergleich. Vor der Übernahme die Folgen für abgeschlossene Aufgaben prüfen.
8. **Keep Library Open** in der Bibliothek oder unter **Settings → Appearance** lässt das Fenster nach der Auswahl offen. Standardmäßig schließt es sich. **Pop out** öffnet ein eigenes Projektfenster. Eine erneute Auswahl fokussiert dieses Fenster. Für die Wiederherstellung beim Start **Always open projects in separate windows** und danach **Restore open project windows on startup** einschalten.
9. **Diagnostics** zeigt einen Bericht ohne Charakter-ID, Projekt- oder Instanznamen. **Refresh** erzeugt ihn neu. Kopie und Export verwenden diesen Stand. Export überschreibt nur `tracker-v3/diagnostics.txt`. Vor dem Teilen prüfen. **Inventory lookup** zeigt die Aufschlüsselung nach Quelle.

[Fortschritt](docs/archive/structure/PHASE_3_PROGRESS.md) · [Testmatrix](docs/archive/structure/PHASE_3_TESTS.md) · [Abschlussbericht 2.6](docs/archive/foundation/PHASE_2_6_ABSCHLUSS.md)

## Aufbau


- src/ProjectTracker enthält Einstiegspunkt, IPC-Adapter, gemeinsame Projektansicht, Editor und Diagnostik.
- src/ProjectTracker.Core enthält Inventar, Presets, Fortschritt, Materialberechnung, Speicherung und Migration.
- tests/ProjectTracker.Tests prüft synthetische Daten ohne Spielclient.
- build/Package.ps1 prüft ZIP und Manifest. .github/workflows/build.yml automatisiert Build, Tests und freigegebene Releases.

## Entwicklung

.NET SDK 10 und Dalamud-Referenzen im lokalen Hooks/dev-Verzeichnis oder über DALAMUD_HOME. In PowerShell im Projektverzeichnis ausführen.

```powershell
dotnet run --project tests/ProjectTracker.Tests -c Release
dotnet build src/ProjectTracker -c Release -o artifacts/bin
./build/Package.ps1 -InputDirectory artifacts/bin
```

Der Workflow baut bei Push und Pull Request. Für die abschließende Testversion gemäß AGENTS.md auf main „Build and verify“ manuell mit exakter vierteiliger Versionsnummer starten. Ohne Eingabe erfolgt keine Veröffentlichung. Version in Directory.Build.props und Changelog vorher abgleichen. Nur das einmal gebaute und geprüfte Paket wird veröffentlicht. Die letzte reguläre GitHub-Version liefert das Repository-Manifest.

[Recherche Phase 2.5](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) · [Abschlussbericht Phase 2](docs/archive/foundation/PHASE_2_ABSCHLUSS.md) · [Abschlussbericht Phase 1](docs/archive/foundation/PHASE_1_ABSCHLUSS.md) · [Architektur](ARCHITECTURE.md) · [Roadmap](ROADMAP.md) · [Testmatrix und Grenzen](KNOWN_ISSUES.md) · [Änderungen](CHANGELOG.md) · [Entwicklungsregeln](AGENTS.md)

Lizenz AGPL-3.0-only. Der Quellstand gehört zum jeweiligen Release-Tag. Keine Übernahme von Influx-Code.

## Entwicklung 3.1

[Historischer Entwurf 3.1](docs/archive/design/Project-Tracker-Design.html) · [Entwicklungsstand](docs/archive/presentation/PHASE_3_1_PROGRESS.md). Die HTML-Datei lässt sich offline öffnen. Das Plugin zeichnet nativ über ImGui. Die aktuelle Oberfläche ist mit 0.3.6.1 abgenommen.

Unter Einstellungen → Darstellung schaltet die globale Wahl Hybrid (Standard), Hierarchie oder Abschnitte sofort zwischen Instanzdetail, Baum und Karten um. Sie gilt auch für Entwürfe. Im schmalen Hybridfenster öffnet die Auswahl oben die Instanzliste.

**Materialien** zeigt im Balken zum Beispiel **114 (100) / 300 · 38 %**. Von 300 sind 100 abgeschlossen (grün) und weitere 14 durch Bestand gedeckt (gelb). Rechts fehlen 186 (rot). Grau und „?“ kennzeichnen unbekannten Bestand. Vollständige Deckung schließt keinen Step ab.

Den Balken überfahren, um alle Zahlen und die Zuteilung je Instanz, Phase und Step zu sehen. Bei langen Listen mit Bild auf/ab blättern. Der Materialname zeigt beim Überfahren Restbedarf und Überschuss. Bei wenig Platz öffnet „…“ die manuelle Mengeneingabe.

Suche und Filter wirken gemeinsam. **Fehlmenge > 0** zeigt nur bestätigte Fehlmengen. Gesamtbedarf, Deckung, Deckung %, Restbedarf, Bestand und Fehlmenge lassen sich filtern und in beide Richtungen sortieren. Der Prozentfilter nutzt den gerundeten Anzeigewert. Zurücksetzen löscht Suche und Bedingungen.

Die Projekteinstellungen enthalten die Inventarquellen. Für den Vorlagenvergleich die verknüpfte Vorlage anklicken.

Bei deutschem Client erscheint die Bedienoberfläche auf Deutsch, sonst auf Englisch. Eigene Bezeichnungen bleiben erhalten. Spieldaten folgen der verfügbaren Spielsprache. Suchmuster wie *onyx* ignorieren die Großschreibung. Über Diagnose bleiben Bericht, Kopieren und Dateiexport verfügbar.

[Entwicklungsbericht 0.3.1.x](docs/archive/presentation/PHASE_3_1_ABSCHLUSS.md) · [Ingame-Testplan](docs/archive/presentation/PHASE_3_1_TESTPLAN.md) · [Teststatus](docs/archive/presentation/PHASE_3_1_TESTSTATUS.md)

## Entwicklung 3.2

Im Editor ändert „Umbenennen“ bzw. „Beschreibung“ das gewählte Feld für die gesamte zugehörige Phasen- oder Stepgruppe. Instanznamen und -beschreibungen bleiben individuell. Das bloße Gruppieren gleicht vorhandene Inhalte nicht an.

[=] Gemeinsam und [•] Individuell im Material- und Zielpicker wählen oder direkt an einer Zeile umschalten. Vor der Übernahme abweichende Werte prüfen. Individuelle Ausnahmen bleiben bei der Bestätigung erhalten. Der Phasenbedarf bleibt nach dem Entfernen einer Zuweisung bestehen.

Die Matrix aus 3.2 wurde in 3.3 durch die Gruppenwahl im Editor ersetzt.

Testversion 0.3.2.0. Beim Verbinden abweichende Werte prüfen. Individuelle Ausnahmen bleiben erhalten. Die Mengenanzeige in Materials ist größer.

[UI Lab](docs/archive/ui/UI_LAB.md) · Eigenständiger, optionaler Designprototyp mit /ptui und Beispieldaten.

## 3.3 · Gruppen im Editor

Unter Einstellungen → Erscheinungsbild Layout und Bedienart getrennt wählen. Hybrid, Hierarchie und Abschnitte gelten für Ansicht und Editor. Die Seitenleiste ist voreingestellt. Auf schmalen Flächen öffnet sich die Auswahl als Popover.

- Im Projekt- oder Vorlageneditor das Gruppenfeld anklicken. Die Zahl rechts nennt die Mitgliederzahl. Rechtsklick auf den Namen öffnet das Aktionsmenü.
- Nach Name, Pfad oder exakter G-Nummer suchen. Gruppe öffnen und zuordnen. „Frei“ zeigt ungebundene Elemente der Ebene. „+ Gruppe“ erstellt eine Gruppe mit dem gewählten Element. „Lösen“ entfernt dessen Zuordnung.
- Ab 0.3.4.0 stehen Seitenleiste und Popover zur Wahl. Ältere Werte für die entfernte Direktwahl fallen auf die Seitenleiste zurück.
- Über Mitglieder die Fusion prüfen oder alle Verbindungen der Gruppe löschen. Speichern übernimmt den Entwurf. Bei Änderungen fragt der neue Editor vor dem Verwerfen nach.
- Bearbeiten öffnet den Editor mit direkt zugänglichem Namen und Beschreibung. Die Beschreibung nutzt bis zu drei Zeilen im freien Bereich des Projekt- oder Vorlagenkopfs. Bei wenig Platz zeigt der Tooltip über dem Titel den ganzen Text. … am Element enthält Ergänzungen sowie u. a. Automatik, Umbenennen und Sortieren.

In Hybrid die senkrechte Linie rechts der Instanzen ziehen. Im Editor lässt sich die Gruppenleiste über ihre linke Kante anpassen. Doppelklick stellt die jeweilige Standardbreite wieder her. Beide Werte gelten projektübergreifend.


## ImGuiLab · historischer Zwischenstand B

[Vergleich und Grenzen](docs/archive/ui/UI_LAB_PROGRESS.md) · [Manuelle Prüfungen](docs/archive/ui/UI_LAB_TESTPLAN.md). Der Tracker läuft eigenständig.


In Sections stehen ab 880 logischen Pixeln Inhaltsbreite die Instanzen 1, 3, 5 … links und 2, 4, 6 … rechts. Beide Spalten scrollen zusammen. Schmal stehen alle Instanzen in Projektfolge untereinander.

Unter Settings → Appearance → Display density (Einstellungen → Darstellung → Darstellungsdichte) sind Comfortable, Compact (Standard) und Dense global für alle Layouts und Editoren wählbar. Bei wenig Platz rücken Status und Werkzeuge in eine weitere Zeile.


[Window Management](docs/archive/ui/WINDOW_MANAGEMENT.md) wurde mit 0.3.3.5 im geprüften Umfang abgenommen.


Fenster · Es wird direkt im Hauptfenster oder im ausgelagerten Projekt bearbeitet. Es gibt einen Entwurf. Unterdialoge bleiben separat. Bei Änderungen schützen Speichern, Verwerfen und Abbrechen den Entwurf auch vor einem Wechsel.


Die [Fensterverwaltung](docs/archive/ui/WINDOW_MANAGEMENT.md) beschreibt Fensteridentitäten, Größen und Fokus. Die [Testmatrix](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md) erfasst die Ingame-Abnahme.
