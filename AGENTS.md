# Verbindliche Entwicklungsregeln

Vor jedem Auftrag README.md, CHANGELOG.md, ROADMAP.md, ARCHITECTURE.md, KNOWN_ISSUES.md und diese Datei lesen. Den aktuellen Stand und die Freigabe prüfen. Keine folgende Phase selbstständig beginnen.

## Umfang

- Nur dieses Repository bearbeiten. Generische Kernlogik ohne projektspezifische Fallunterscheidungen. Zuerst eine allgemeine Fähigkeit prüfen, bevor eine Vorlage erweitert wird.
- Ausschließlich lesende öffentliche Allagan-Tools-IPC. Keine Reflection auf andere Plugins, keine Manipulation fremder Daten, keine Automatisierung von Spielaktionen. Keine vorsorglichen Hooks für spätere Inhaltsabschlüsse.
- Genau ein InternalName ProjectTracker, ein Konfigurationsverzeichnis, ein Manifest und ein Release-Kanal. Veröffentlichung nach den unten stehenden Regeln.
- Keine Nutzerdaten in Git, CI, Logs oder Pakete übernehmen. Charaktere und Owner trennen. Letzten gültigen Stand bei Fehlern bewahren. Keine unbekannten Mengen als Null darstellen.
- Vor Datenmigrationen sichern und Wiederherstellung testen. Alte Daten nie bei Updates ungefragt zurücksetzen.

## Dokumentationspflicht bei jedem Auftrag

1. Jede funktionale Änderung unter Unreleased in CHANGELOG.md aufnehmen. Beim Release unter der veröffentlichten Versionsnummer mit Datum einordnen.
2. README.md an Installation, Bedienung und Voraussetzungen anpassen. Architekturentscheidungen, Datenformate und Schnittstellen in ARCHITECTURE.md nachführen.
3. ROADMAP.md mit aktuellem Stand, abgeschlossenen Aufgaben und abgenommenen Phasen pflegen. Beschlossene, geplante und implementierte Funktionen getrennt ausweisen.
4. Fehler, Grenzen, offene Fragen und ausstehende manuelle Prüfungen in KNOWN_ISSUES.md führen. Behobene Fehler dort entfernen und im Changelog dokumentieren.
5. Tests ergänzen und ausführen. Lokale, CI- und Ingame-Ergebnisse getrennt belegen. Keine ungetestete Funktion als bestanden dokumentieren. Betroffene Dokumentation zusammen mit der Änderung committen.

### Ablage und Verweise

- Die [README](README.md) bleibt ein kompakter englischer Einstieg für Spieler. Build- und Prüfhinweise stehen im [Entwicklerleitfaden](docs/README.md). Im Stamm bleiben die aktuellen Referenzen AGENTS, ROADMAP, ARCHITECTURE, CHANGELOG und KNOWN_ISSUES.
- Fortschrittsberichte, Testpläne und Abschlussberichte für neue Aufträge unter `docs/<thema>/` führen. Abgeschlossene Unterlagen einschließlich historischer Befunde nach `docs/archive/<thema>/` verschieben und im [Archivindex](docs/archive/README.md) verlinken. Die ursprünglichen Ergebnisse und Einschränkungen erhalten. Alte Arbeitsaufträge im Archiv sind keine aktuellen Anweisungen.
- Bei Verschiebungen relative Links, Abschnittsanker und Pfade in Skripten und Workflows prüfen. In KNOWN_ISSUES bleiben aktuelle Einschränkungen und offene Prüfungen. Die Entwicklungspause bleibt bis zu einem ausdrücklichen neuen Auftrag bestehen.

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

Vor dem Test einen eigenständig ausführbaren Testplan im Repository ablegen. Pro ID Funktion, Ziel, Voraussetzungen, Testdaten, Ausgangszustand, Schritte, Soll, Abhängigkeiten, Wiederherstellung, Ist, Status, Abweichungen und Hinweise festhalten. Gemeinsame Angaben dürfen referenziert werden. Die manuelle Matrix bildet den relevanten Prüfumfang in zusammenhängenden Arbeitsabläufen ab.

Zuerst den natürlichen Arbeitsablauf nach Abhängigkeiten und benötigten Daten entwerfen, danach Funktionen und Test-IDs zuordnen. Nummerierung bestimmt keine Reihenfolge. Kompakte, handlungsorientierte Anweisungen schreiben. Die interne Funktionsmatrix dient der Abdeckung und wird nicht als Einzelaufgabenliste reproduziert.

Testdaten möglichst einmal vollständig für alle Folgeblöcke anlegen. Erstellen, Bearbeiten und Speichern dabei bereits als Prüfung nutzen. Das gespeicherte Projekt wieder öffnen, zusätzliche Änderungen abbrechen oder verwerfen, den gespeicherten Stand prüfen und für weitere Blöcke weiterverwenden. Unnötiges Zurücksetzen und Neuanlegen vermeiden. Destruktive Aktionen wie Reset und Löschen möglichst erst ganz am Ende durchführen.

Bei Korrekturen die manuelle Abnahme ausschließlich auf die korrigierten Fehler und direkt betroffene Funktionen begrenzen. Bestandene Funktionen nur bei konkretem Regressionsverdacht wiederholen. Keine pauschale Wiederholung unveränderter Geschäftslogik. Automatisierte Regressionstests weiterhin vollständig ausführen.
 Standardmäßig testet der Nutzer, bei Bedarf gemeinsam mit ChatGPT. Work führt Ingame-Tests ausschließlich auf ausdrücklichen Testauftrag aus. Entwicklungsauftrag und Release erteilen diesen nicht. Rückmeldungen mit Version und Datum als „nutzerseitig geprüft“ in die bestehende Matrix übernehmen. Bestandene Fälle nur bei möglicher Auswirkung erneut prüfen. Automatisierte Tests, Build und Dokumentation bleiben vollständig verpflichtend. Nur freigegebene Testdaten, keine Gameplay-Automatisierung.

Nach jedem geprüften Arbeitsablauf die zugehörigen IDs, Ist-Datenstand, Ergebnis (Bestanden, Fehlgeschlagen, Teilweise geprüft, Nicht begonnen oder Blockiert), funktionale Fehler und UX-Mängel getrennt, Restschritte und nächsten Arbeitsablauf fortlaufend dokumentieren, committen und pushen. Fehler mit Reproduktion belegen. Prüfung und Korrektur trennen. Bei Tests durch Work nach jedem Block Ergebnisse und offene Punkte berichten und auf Freigabe warten.

## Veröffentlichung und Abnahme

Jeder Entwicklungs- und Korrekturauftrag umfasst die Veröffentlichung seiner abschließenden testfähigen Version im bestehenden Kanal ohne separate Freigabe. Explizite abweichende Anweisungen gehen vor. Zwischenstände sind keine Pflichtreleases.

Ablauf: Auftrag → Implementierung → vollständiger Build und automatisierte Tests → Dokumentation → technische Veröffentlichung → manuelle Ingame-Tests durch den Nutzer → Nutzerabnahme oder Korrekturauftrag.

Vor Veröffentlichung müssen Build, alle automatisierten Tests, Paket- und Manifestprüfung erfolgreich, Version und Changelog aktuell und der Implementierungsstand vollständig dokumentiert sein. Keine bekannten releasekritischen Fehler. Bei begründeten Zweifeln (insbesondere Datenverlust, Sicherheitsrisiken, Regressionen, fehlgeschlagene Prüfungen, inkonsistente oder unvollständige Umsetzung, Paket- oder Manifestfehler) aussetzen, konkrete Bedenken melden und weiteres Vorgehen abstimmen. Ausstehende Ingame-Tests allein blockieren die dafür notwendige Veröffentlichung nicht. Zurückgestellte Fehler und nicht kritische Einschränkungen weiterhin nach Risiko bewerten und dokumentieren.

### Zwischen- und Abschlussberichte

Unveränderte Befunde aus KNOWN_ISSUES.md nur erneut erwähnen, wenn neue Erkenntnisse vorliegen, sich der Status geändert hat oder der Befund die aktuelle Umsetzung unmittelbar beeinträchtigt. Die Pflicht zur vollständigen Pflege der Projektdokumentation bleibt bestehen.

Anschließend Releaseverfügbarkeit, öffentliches ZIP, Repository-Manifest und Versionsübereinstimmung prüfen und dokumentieren. Veröffentlichung bedeutet ausschließlich technische Installierbarkeit. Auf die abschließende funktionale und gestalterische Ingame-Abnahme durch den Nutzer oder weitere Anweisungen warten. Keine Folgephase eigenständig beginnen.
