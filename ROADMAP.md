# Project Tracker · Roadmap

**Stand 01.01.2027 · [Project Tracker 0.3.9.1](docs/archive/exchange/EXCHANGE_ABSCHLUSS.md) ist technisch geprüft und im vereinbarten Umfang vollständig nutzerseitig abgenommen.**

Die aktive Feature-Entwicklung pausiert auf unbestimmte Zeit. Das Projekt bleibt bestehen und das Repository bleibt unarchiviert. Eine Fortsetzung erfordert einen neuen Auftrag.

## Abgeschlossen · 0.3.9.0 und 0.3.9.1 · Import und Export

Vorlagen lassen sich als versionierter Text über die Zwischenablage austauschen. Jeder Import erzeugt nach Prüfung eine unabhängige eigene Vorlage. Der Nutzer hat [EX-01 mit sechs Schritten sowie HF-01 und HF-02](docs/archive/exchange/EXCHANGE_TESTPLAN.md) erfolgreich abgeschlossen.

## Abgeschlossen · 0.3.7.0

- **Custom Tasks** auf Phasen und Steps mit Name, Beschreibung, Checkbox oder Zähler. Die bisherige Pflicht zum bewussten Step-Abschluss bleibt eine eigenständige Einstellung.
- **Manuelle Materialerfassung** als Alternative zu Allagan Tools. Pro Projekt und Item werden NQ und HQ gemeinsam für alle Instanzen erfasst. Eine Bestandsangabe ist kein Abschluss.

[Plan und Fortschritt](docs/archive/tasks/FUNCTIONS_PROGRESS.md) · [Abschlussbericht](docs/archive/tasks/FUNCTIONS_ABSCHLUSS.md)

## Abgeschlossen · 0.3.8.0 und 0.3.8.1 · Erweiterte Materialübersicht und Herkunftsnachweise

Gesamtbedarf, erfüllte Mengen, angerechneten Bestand und Fehlmenge nachvollziehbar darstellen. Erfüllte Mengen nach Instanz, Phase und Step aufschlüsseln, ohne sie doppelt anzurechnen. Suche, Filter und Sortierung berücksichtigen. Das [Onyx-Beispiel](docs/archive/structure/PHASE_3_ABSCHLUSS.md) erläutert die Mengen. [Nutzerabnahme](docs/archive/materials/MATERIALS_TESTPLAN.md) abgeschlossen. Alle vier UI-Befunde bestätigt behoben. [Entwicklungsstand](docs/archive/materials/MATERIALS_PROGRESS.md) · [Abschlussbericht](docs/archive/materials/MATERIALS_ABSCHLUSS.md).

## Geplante Entwicklungsabschnitte · vorerst pausiert

Die Reihenfolge ist vorläufig. Die einzelnen Abschnitte sind noch nicht zur Umsetzung freigegeben.

1. **Weitere automatische Anforderungstypen und Datenprovider.** Mindestbestand, Erwerb und Abschlusszähler sind vorgemerkt. Die [Machbarkeitsstudie](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) bewertet unter anderem Sammlungen, Quests, Dungeons, Erfolge, Desynthese, Retainer, FC-Werkstatt und Währungen. Welche Quellen zuverlässig nutzbar sind und zuerst folgen, ist je Typ zu entscheiden.
2. **Compact Tracker.** Eine platzsparende Fortschrittsansicht für den Spielbetrieb.
3. **Praxiserprobung und gezielte Verbesserungen.** Selbst erstellte Vorlagen in typischen Spielabläufen einsetzen und daraus funktionalen Verbesserungsbedarf ableiten.
4. **Built-in Presets.** Integrierte Vorlagen auf Grundlage der erprobten Editor- und Exportfunktionen bereitstellen. Zodiac ist als Beispiel vorgesehen. Fehlende allgemeine Funktionen vorher klären.

## Langfristige Optionen

Diese Ideen haben weder eine feste Reihenfolge noch eine Umsetzungsfreigabe.

- Partieller Materialabschluss durch Buchung abgegebener oder verbrauchter Teilmengen. Bis dahin Teilabgaben über Steps aufteilen.
- Wiederholbare Projekte und Kostenplanung.
- Weitere Inventarquellen und gegebenenfalls native Inventarerfassung. Allagan Tools bleibt der optionale Standard.
- Projektübergreifende Planung, Materialreservierung und Synchronisierung über Projektgrenzen hinweg.
- Weitere Synchronisierungsfunktionen innerhalb von Projekten, etwa gemeinsame Anforderungsplatzhalter mit individueller Belegung.

## Abgeschlossene Entwicklungsabschnitte

| Abschnitt | Heutiger Stand und Detailberichte |
|---|---|
| Fundament und Projektmodell | [Inventar, Cache und Diagnose](docs/archive/foundation/PHASE_1_ABSCHLUSS.md) sowie [Projekte, Vorlagen, Materialverteilung und Sicherungen](docs/archive/foundation/PHASE_2_ABSCHLUSS.md) sind in ihrer Kernfunktion abgenommen. |
| Zustandsziele und Projektstruktur | Nach der [Datenquellenrecherche](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) wurden [Mounts, Joblevel und Vorlagenvergleich](docs/archive/foundation/PHASE_2_6_ABSCHLUSS.md) sowie [Instanzen, Phasen, Steps und Strukturfusion](docs/archive/structure/PHASE_3_ABSCHLUSS.md) technisch abgenommen. |
| Oberfläche und Synchronisierung | [Drei Layouts und Lokalisierung](docs/archive/presentation/PHASE_3_1_ABSCHLUSS.md), [Gruppen und individuelle Anforderungen](docs/archive/sync/PHASE_3_2_ABSCHLUSS.md) sowie [Gruppenwahl im Editor](docs/archive/editor/PHASE_3_3_PROGRESS.md) sind umgesetzt. Seitenleiste und Popover sind die aktuellen Bedienvarianten. |
| Fenster und UI-Integration | [Fensterverwaltung](docs/archive/ui/WINDOW_MANAGEMENT_TESTPLAN.md) im geprüften Umfang abgenommen. Auf [UI Refinement](docs/archive/ui/UI_REFINEMENT_PROGRESS.md) folgte die abgenommene [native UI-Integration](docs/archive/ui/UI_INTEGRATION_PROGRESS.md) mit [kombinierten Nutzerabläufen](docs/archive/ui/UI_INTEGRATION_TESTPLAN.md). |
| Arbeitsbereich und Bibliothek | [Integrierte Bearbeitung, Entwurfsschutz, Ordner, Drag & Drop und Projektfenster](docs/archive/workspace/WORKSPACE_TESTPLAN.md) abgenommen. [Navigation und Titelleiste](docs/archive/workspace/WORKSPACE_HOTFIX_TESTPLAN.md) abschließend bestätigt. |

[Bedienung](README.md) · [Entwicklung](docs/README.md) · [Archiv](docs/archive/README.md) · [Architektur](ARCHITECTURE.md) · [Bekannte Befunde](KNOWN_ISSUES.md) · [Änderungsverlauf](CHANGELOG.md) · [Frühere Roadmap mit historischen Zwischenständen](https://github.com/InvaliderName/ffxiv-project-tracker/blob/70bfae285037dfd7d66442c251e4addbfc4ac900/ROADMAP.md)
