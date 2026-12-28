# Project Tracker · Roadmap

**Stand 28.12.2026 · [Version 0.3.6.1](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.6.1) ist veröffentlicht und abgenommen.** Die UI-Integration, der integrierte Editor, die Bibliothek und die anschließenden Korrekturen sind abgeschlossen. Für diese Abschnitte stehen keine manuellen Prüfungen mehr aus.

## Nächster Abschnitt · Funktionale Erweiterungen

Beide Funktionen sind gemeinsam vorgesehen. Die fachliche und technische Konzeption sowie die Umsetzung benötigen einen gesonderten Auftrag.

| Funktion | Geplanter Umfang |
|---|---|
| **Custom Tasks** | Frei definierbare manuelle Aufgaben mit Namen, optionaler Beschreibung und eigener Zielmenge. Der Fortschritt ist binär oder mengenbasiert. Aufgaben erscheinen unabhängig von Materialanforderungen. |
| **Partieller Materialfortschritt** | Bereits verbrauchte oder abgegebene Mengen manuell erfassen. Diese Teilmengen verringern den verbleibenden Bedarf. Bereits erfüllte Mengen und aktuell verfügbarer Bestand bleiben getrennt erkennbar. |

Ein Beispiel verdeutlicht die Trennung. Von 100 benötigten Einheiten wurden 30 abgegeben. Der Restbedarf beträgt 70. Liegen davon 20 im Inventar, fehlen noch 50. Die 20 im Inventar sind noch keine erfüllte Menge.

Wie Custom Tasks mit der bisherigen manuellen Aufgabe zusammenwirken, bleibt für die Konzeption offen.

## Weitere geplante Entwicklungsabschnitte

Die Reihenfolge ist vorläufig. Die einzelnen Abschnitte sind noch nicht zur Umsetzung freigegeben.

1. **Erweiterte Materialübersicht und Herkunftsnachweise.** Gesamtbedarf, erfüllte Mengen, angerechneten Bestand und Fehlmenge nachvollziehbar darstellen. Erfüllte Mengen nach Instanz, Phase und Step aufschlüsseln, ohne sie doppelt anzurechnen. Suche, Filter und Sortierung berücksichtigen. Das [Onyx-Beispiel](PHASE_3_ABSCHLUSS.md) erläutert die Mengen. Die genaue Darstellung bleibt offen.
2. **Weitere automatische Anforderungstypen und Datenprovider.** Mindestbestand, Erwerb und Abschlusszähler sind vorgemerkt. Die [Machbarkeitsstudie](PHASE_2_5_RECHERCHE.md) bewertet unter anderem Sammlungen, Quests, Dungeons, Erfolge, Desynthese, Retainer, FC-Werkstatt und Währungen. Welche Quellen zuverlässig nutzbar sind und zuerst folgen, ist je Typ zu entscheiden.
3. **Compact Tracker.** Eine platzsparende Fortschrittsansicht für den Spielbetrieb.
4. **Import und Export.** Eigene Vorlagen austauschen, einschließlich Import aus der Zwischenablage mit Vorschau.
5. **Praxiserprobung und gezielte Verbesserungen.** Selbst erstellte Vorlagen in typischen Spielabläufen einsetzen und daraus funktionalen Verbesserungsbedarf ableiten.
6. **Built-in Presets.** Integrierte Vorlagen auf Grundlage der erprobten Editor- und Exportfunktionen bereitstellen. Zodiac ist als Beispiel vorgesehen. Fehlende allgemeine Funktionen vorher klären.

## Langfristige Optionen

Diese Ideen haben weder eine feste Reihenfolge noch eine Umsetzungsfreigabe.

- Wiederholbare Projekte und Kostenplanung.
- Weitere Inventarquellen und gegebenenfalls native Inventarerfassung. Allagan Tools bleibt der optionale Standard.
- Projektübergreifende Planung, Materialreservierung und Synchronisierung über Projektgrenzen hinweg.
- Weitere Synchronisierungsfunktionen innerhalb von Projekten, etwa gemeinsame Anforderungsplatzhalter mit individueller Belegung.

## Abgeschlossene Entwicklungsabschnitte

| Abschnitt | Heutiger Stand und Detailberichte |
|---|---|
| Fundament und Projektmodell | [Inventar, Cache und Diagnose](PHASE_1_ABSCHLUSS.md) sowie [Projekte, Vorlagen, Materialverteilung und Sicherungen](PHASE_2_ABSCHLUSS.md) sind in ihrer Kernfunktion abgenommen. |
| Zustandsziele und Projektstruktur | Nach der [Datenquellenrecherche](PHASE_2_5_RECHERCHE.md) wurden [Mounts, Joblevel und Vorlagenvergleich](PHASE_2_6_ABSCHLUSS.md) sowie [Instanzen, Phasen, Steps und Strukturfusion](PHASE_3_ABSCHLUSS.md) technisch abgenommen. |
| Oberfläche und Synchronisierung | [Drei Layouts und Lokalisierung](PHASE_3_1_ABSCHLUSS.md), [Gruppen und individuelle Anforderungen](PHASE_3_2_ABSCHLUSS.md) sowie [Gruppenwahl im Editor](PHASE_3_3_PROGRESS.md) sind umgesetzt. Seitenleiste und Popover sind die aktuellen Bedienvarianten. |
| Fenster und UI-Integration | [Fensterverwaltung](WINDOW_MANAGEMENT_TESTPLAN.md) im geprüften Umfang abgenommen. Auf [UI Refinement](UI_REFINEMENT_PROGRESS.md) folgte die abgenommene [native UI-Integration](UI_INTEGRATION_PROGRESS.md) mit [kombinierten Nutzerabläufen](UI_INTEGRATION_TESTPLAN.md). |
| Arbeitsbereich und Bibliothek | [Integrierte Bearbeitung, Entwurfsschutz, Ordner, Drag & Drop und Projektfenster](WORKSPACE_TESTPLAN.md) abgenommen. [Navigation und Titelleiste](WORKSPACE_HOTFIX_TESTPLAN.md) abschließend bestätigt. |

[Bedienung](README.md) · [Architektur](ARCHITECTURE.md) · [Bekannte Befunde](KNOWN_ISSUES.md) · [Änderungsverlauf](CHANGELOG.md) · [Frühere Roadmap mit historischen Zwischenständen](https://github.com/InvaliderName/ffxiv-project-tracker/blob/70bfae285037dfd7d66442c251e4addbfc4ac900/ROADMAP.md)
