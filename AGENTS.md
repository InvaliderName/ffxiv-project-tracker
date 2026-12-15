# Verbindliche Entwicklungsregeln

Vor jedem Auftrag README.md, CHANGELOG.md, ROADMAP.md, ARCHITECTURE.md, KNOWN_ISSUES.md und diese Datei lesen. Den aktuellen Stand und die Freigabe prüfen. Keine folgende Phase selbstständig beginnen.

## Umfang

- Nur dieses Repository bearbeiten. Generische Kernlogik ohne projektspezifische Fallunterscheidungen. Zuerst eine allgemeine Fähigkeit prüfen, bevor eine Vorlage erweitert wird.
- Ausschließlich lesende öffentliche Allagan-Tools-IPC. Keine Reflection auf andere Plugins, keine Manipulation fremder Daten, keine Automatisierung von Spielaktionen. Keine vorsorglichen Hooks für spätere Inhaltsabschlüsse.
- Genau ein InternalName ProjectTracker, ein Konfigurationsverzeichnis, ein Manifest und ein Release-Kanal. Publikation nur mit Freigabe. Die Ersteinrichtung einschließlich Testbuild in Phase 1 ist freigegeben.
- Keine Nutzerdaten in Git, CI, Logs oder Pakete übernehmen. Charaktere und Owner trennen. Letzten gültigen Stand bei Fehlern bewahren. Keine unbekannten Mengen als Null darstellen.
- Vor Datenmigrationen sichern und Wiederherstellung testen. Alte Daten nie bei Updates ungefragt zurücksetzen.

## Dokumentationspflicht bei jedem Auftrag

1. Jede funktionale Änderung unter Unreleased in CHANGELOG.md aufnehmen. Beim Release unter der veröffentlichten Versionsnummer mit Datum einordnen.
2. README.md an Installation, Bedienung und Voraussetzungen anpassen. Architekturentscheidungen, Datenformate und Schnittstellen in ARCHITECTURE.md nachführen.
3. ROADMAP.md mit aktuellem Stand, abgeschlossenen Aufgaben und abgenommenen Phasen pflegen. Beschlossene, geplante und implementierte Funktionen getrennt ausweisen.
4. Fehler, Grenzen, offene Fragen und ausstehende manuelle Prüfungen in KNOWN_ISSUES.md führen. Behobene Fehler dort entfernen und im Changelog dokumentieren.
5. Tests ergänzen und ausführen. Lokale, CI- und Ingame-Ergebnisse getrennt belegen. Keine ungetestete Funktion als bestanden dokumentieren. Betroffene Dokumentation zusammen mit der Änderung committen.

## Zustandsziele ab Phase 2.6

- Nur projektbezogene Spielwerte lesen, keine XP- oder Statistikprofile. Nur öffentliche Dalamud-Dienste für Mounts und Joblevel. Native Inventarerfassung ist zurückgestellt.
- Automatische Buchungen nur für Active und mit aktuellem Nachweis oder bewusster manueller Entscheidung. Historische Abschlüsse von Messwerten trennen. Ausnahmen beim Wiederöffnen respektieren.
- Beim Bearbeiten und Aktualisieren Basis, lokale Definition und neue Vorlage vergleichen. Unbekannte Formate unverändert lassen. Vor Schemawechsel Original sichern und prüfen.

## Schutz von Projektständen

- Presets charakterübergreifend, Projekte und Fortschritt charakterbezogen speichern. Niemals Bestände fremder Charaktere anrechnen.
- Für alle Teilansichten dieselbe projektweite Bestandszuteilung verwenden. Keine Fortschrittsbuchung aus Inventaränderungen.
- Reset und strukturelle Übernahme nur nach expliziter Entscheidung und erfolgreicher Sicherung. Tests ausschließlich in isolierten temporären Verzeichnissen durchführen.
