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

## Incremental Documentation and Development Checkpoints

Entwicklungsphasen, die aus mehreren Arbeitspaketen oder klar voneinander abgrenzbaren Implementierungsabschnitten bestehen, müssen inkrementell dokumentiert werden.

Ein Arbeitspaket gilt erst dann als abgeschlossen, wenn:

1. Die vorgesehenen Änderungen implementiert wurden.
2. Die für das Arbeitspaket relevanten Tests durchgeführt wurden.
3. Die Ergebnisse und gegebenenfalls bestehenden Einschränkungen dokumentiert wurden.
4. Sämtliche betroffenen Repository-Dokumentationen aktualisiert wurden.
5. Der aktuelle Entwicklungsstand durch nachvollziehbare Git-Commits gesichert wurde.
6. Der gesicherte Entwicklungsstand in das Remote-Repository übertragen wurde.

Die Dokumentation darf nicht gesammelt auf das Ende einer Entwicklungsphase verschoben werden.

Vor Beginn des nächsten Arbeitspakets muss ein nachvollziehbarer Entwicklungscheckpoint vorliegen.

Bei umfangreichen Arbeitspaketen sind zusätzliche Zwischencheckpoints nach wesentlichen technischen Meilensteinen vorzusehen.

Die Dokumentation muss jederzeit ausreichend aussagekräftig sein, damit eine neue Entwicklungs- oder Agent-Session ohne Zugriff auf den vorherigen Gesprächsverlauf die Arbeit selbstständig am korrekten Punkt fortsetzen kann.

Dabei müssen folgende Zustände eindeutig voneinander unterschieden werden:

- Geplant.
- In Bearbeitung.
- Implementiert.
- Automatisiert getestet.
- Manuell getestet.
- Durch den Auftraggeber abgenommen.

Nicht durchgeführte Tests dürfen nicht als erfolgreich durchgeführt dokumentiert werden.

Bekannte Fehler, Einschränkungen, offene Entscheidungen und Abweichungen vom Entwicklungsauftrag sind zeitnah zu dokumentieren.

Die kontinuierliche Dokumentation ist Bestandteil der Definition of Done eines Arbeitspakets und keine optionale Abschlussaufgabe.

Ein Entwicklungscheckpoint stellt nicht automatisch eine öffentliche Plugin-Version oder eine abgeschlossene Phasenabnahme dar.

## Verbindliche UI- und UX-Regeln ab 3.1

ImGuiLab (InvaliderName/ImGuiLab) ist die verbindliche visuelle und technische Referenz. MGDB und HTML bleiben Entwurfsquellen.

1. Funktion und Bedienung konzipieren.
2. Bei umfangreichen Änderungen bei Bedarf HTML-Prototyp erstellen.
3. Neue Komponenten zuerst in ImGuiLab entwickeln und ingame prüfen.
4. Abgenommene Renderer aus dem geprüften Lab-Commit übernehmen, Daten und Aktionen im Tracker anbinden. Quelle und Abweichungen dokumentieren. Keine Laufzeitkopplung.
5. Funktion und Gestaltung getrennt abnehmen. Für kleine Änderungen an vorhandenen Komponenten entfällt der vollständige Zyklus.

Designwerte zentral pflegen, Komponenten in allen Fenstern und allen drei Layouts wiederverwenden. Bei Erweiterungen immer Projekt, Editor und sämtliche Layouts berücksichtigen. Keine Funktion aus gestalterischen Gründen streichen. Neue Texte zentral lokalisieren. Verständliche Namen statt IDs, JSON und technischer Werte verwenden. Spielschreibweise und Nutzereingaben erhalten, Suchnormalisierung isolieren.

## Manueller Prüfstandard für jede Phase

Vor dem Test einen eigenständig ausführbaren Testplan im Repository ablegen. Pro ID Funktion, Ziel, Voraussetzungen, Testdaten, Ausgangszustand, Schritte, Soll, Abhängigkeiten, Wiederherstellung, Ist, Status, Abweichungen und Hinweise festhalten. Gemeinsame Angaben dürfen referenziert werden. Durchführung durch Auftraggeber, gemeinsam oder mit freigegebenem Computer Use ermöglichen. Nur freigegebene Testdaten, keine Gameplay-Automatisierung.

Nach jedem Fall Ist-Datenstand, Ergebnis (Bestanden, Fehlgeschlagen, Teilweise geprüft, Nicht begonnen oder Blockiert), funktionale Fehler und UX-Mängel getrennt, Restschritte und nächste ID fortlaufend dokumentieren, committen und pushen. Fehler mit Reproduktion belegen. Prüfung und Korrektur trennen. Nach jedem Block Ergebnisse und offene Punkte berichten und auf Freigabe warten.

## Veröffentlichung und Abnahme

Nach erfolgreichem Build, Tests und Paketprüfung die ausdrückliche Freigabe der Testveröffentlichung einholen. Danach über den bestehenden Kanal veröffentlichen und erst dann den regulären Updateweg im Spiel testen. Die Veröffentlichung einer Testversion ist keine Phasenabnahme. Erst die ausdrückliche technische und ergonomische Abnahme durch den Auftraggeber schließt die Phase ab.
