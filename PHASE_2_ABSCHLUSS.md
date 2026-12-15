# Abschlussbericht Phase 2 – Generische Kernlogik

**15. Dezember 2026 · Project Tracker 0.2.0.0 · Technische Testversion**

Die technische Kernfunktionalität von Phase 1 ist abgenommen. Die Projektlogik und die technische Testansicht von Phase 2 sind implementiert. Die Ingame-Abnahme von Phase 2 und der Datenerhalt über das Update stehen aus. Phase 3 wurde nicht begonnen.

## Übergabe

- [Implementierung und Tests](https://github.com/InvaliderName/ffxiv-project-tracker/commit/4bf6a1d5df2640326684d67037c647f25319b0d3)
- [Erster Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49614840504)
- [Release-Commit](https://github.com/InvaliderName/ffxiv-project-tracker/commit/8144ea0d4a993aa5f3163b3c30d764b8415f12b5) und [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49615263367)
- [Testrelease 0.2.0.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.2.0.0)
- [Architektur](ARCHITECTURE.md) · [Testmatrix](KNOWN_ISSUES.md) · [Roadmap](ROADMAP.md)

InternalName ProjectTracker und der bestehende Kanal bleiben unverändert. Die Installations- und Update-URL lautet `https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json`. Keine zweite Installation einrichten.

## Funktionsumfang

| Bereich | Ergebnis |
|---|---|
| Presets | Unabhängige Entwürfe mit stabilen IDs, Historie, Kopieren, Löschen, optionalen Instanzen und gesammelten Fehlern. Beim Speichern bleibt der letzte gültige Stand bei Fehlern erhalten. |
| Verteilung | Eine zentrale Funktion liefert Bedarf, Step-Anteile, Rest, Überschuss und Einzel- und Phasenstatus. Step-Zuordnungen teilen den bestehenden Bedarf auf. |
| Fortschritt | Manuelle Phasen und Steps je Instanz, globale Phasen und variantenspezifische Phasen. Wiederöffnen erhält erledigte Steps. Ein vollständiger Step-Satz schließt die Phase nur bei vollständiger Deckung. |
| Material | Ein gemeinsamer Pool je Projekt. Exklusive Qualität vor Any, danach Phasen- und Instanzreihenfolge. Any verbraucht NQ vor HQ. Summen und Teilansichten verwenden dieselbe Zuteilung. |
| Quellen | Persönliche Lager als Standard, FC-Truhe optional. Ausschluss einzelner Owner im Kern. Fremder oder unbekannter Bestand lässt die Fehlmenge offen. |
| Verwaltung | Active und Inactive bearbeitbar, Archived geschützt und wiederherstellbar. Reset aller Instanzen nach Bestätigung mit Sicherung. |
| Versionen | Text-, Mengen-, Reihenfolge- und Strukturänderungen vergleichen. Übernahme nur explizit, Abgleich über stabile IDs, separate Sicherungen und Schutz bei entfallenen Instanzen. |

## Speicher und Grenzen

Die Projektlogik liegt in ProjectTracker.Core. Der IPC-Adapter, Inventardecoder, Cache und das Format der bisherigen Itemauswahl blieben unverändert. Presets liegen charakterübergreifend unter `presets`, Projektstände unter `projects/{ContentId}` im bisherigen Plugin-Verzeichnis. Strukturkopien halten Projekte nach dem Löschen ihrer Vorlage benutzbar. JSON-Schema 1 verwendet Prüfsummen, einen atomaren Austausch und Sicherungen. Beschädigte Projektdateien bleiben erhalten. Die manuelle Wiederherstellung ist in der Architektur beschrieben.

Einmalige Materialien stehen in einer separaten projektweiten Phase. Ihre Mengen zählen genau einmal in der Gesamtsumme. Beim expliziten Wiederöffnen kann eine Phase mit erledigten Steps null Rest haben. Bei der Übernahme geänderter Materialmengen bleiben erledigte Step-IDs erhalten und werden mit der neuen Zuordnung berechnet. Geänderte Phasen öffnen sich erneut. Mengenänderungen deshalb vorab in der Vorschau und den Fortschritt nach der Übernahme prüfen.

Die technische Oberfläche erzeugt auf Anforderung ein synthetisches Preset mit einem selbst ausgewählten Item. Für diesen Test ein Item wählen, das in HQ und NQ existiert. Für Quellen ohne erfasste Lager kann keine vollständige Abdeckung zugesichert werden. Die Auswahl einzelner Owner und die Neuzuordnung entfallener Instanzen sind nur im Kern verfügbar. Keine automatische Aufräumfunktion für Versionsverläufe und Sicherungen.

## Nachweise

Lokal bestanden mit Roslyn und .NET 10 alle 116 synthetischen Prüfungen (42 bestehende und 74 neue). GitHub Actions bestätigte das Ergebnis auf Windows, mit 0 Compilerwarnungen und 0 Fehlern. Der erste Windows-Build installierte .NET SDK 10.0.405. Die Referenzen sind Dalamud.NET.Sdk 15.0.0 und Dalamud 15.0.4.3. Das vollständige SDK war lokal nicht installiert. Beide DLL-Versionen, das Plugin-Manifest und die Einträge im Installationspaket wurden geprüft. Der Release-Job lud repo.json und latest.zip öffentlich herunter und verglich die SHA-256-Prüfsummen erfolgreich.

SHA-256 von latest.zip für v0.2.0.0: `038E8DC0CF0635A81CDB232F7DAA4F508BE6BFC58900FA552FAE8F8C6A3208C2`.

Die GitHub-Anbindung unterstützte keinen direkten manuellen Workflow-Start. Die ausdrückliche Freigabe wurde deshalb mit einem einmaligen Auslöser auf main umgesetzt, begrenzt auf den geprüften Vorgängercommit, das Repository und die Release-Nachricht für 0.2.0.0. Die reguläre Versions- und Paketprüfung blieb aktiv. Der Abschlusscommit entfernt diesen Auslöser. Weitere Veröffentlichungen erfordern eine eigene Freigabe.

Die Tests nutzen temporäre Verzeichnisse und synthetische Daten. Sie prüfen unter anderem das Rechenbeispiel 90 Bedarf, 30 erledigt, 45 angerechnet und 15 fehlend, die Priorisierung von HQ und NQ, unveränderte gespeicherte Stände nach Fehlern, Charaktertrennung, Archivschutz und das tatsächliche Wiedereinlesen von Sicherungen. Die Prüfung von Assemblies und JSON ersetzt keinen Test in einem laufenden Spiel.

## Manuelle Abnahme – alle folgenden Fälle offen

1. **Vor dem Update** in 0.1.0.1 Allagan Tools deaktivieren. Bei Cached die Auswahl, Abrufzeit, Summe und Lagerwerte festhalten. Über /xlplugins auf 0.2.0.0 aktualisieren. Vor dem Aktivieren von Allagan Tools die Werte unter /ptracker vergleichen. Danach selbstständigen Wechsel auf Current prüfen.
2. **Entwurf** unter /ptracker ein Item auswählen, Projekte (Test) → Presets → Test-Preset aus gewähltem Item. Zuerst speichern. Das Soll von 90 auf 80 setzen. Die drei Steps mit je 30 müssen 10 Überschuss auslösen. Auf 90 korrigieren, speichern, A und B auswählen und Projekt erzeugen.
3. **Bedarf** ohne Fortschritt 180 Any über A und B sowie einmal 5 NQ und 10 HQ prüfen. Ein Step reduziert nur A um 30. Company umschalten und die Teilmengen mit der Diagnose abgleichen. Nach dem Wiederöffnen der gesamten Phase die abgeschlossenen Steps einzeln korrigieren.
4. **Persistenz** inaktiv setzen, bearbeiten und Plugin neu laden. Projekt und Quellen vergleichen, archivieren, Schreibschutz prüfen und wieder aktivieren.
5. **Migration** im gespeicherten Preset einen Step entfernen, speichern und das unveränderte Projekt prüfen. Preset-Update prüfen, Übernahme bestätigen und Fortschritt der übrigen Steps vergleichen. Bei Bedarf die Vorlage löschen und das Projekt erneut laden.
6. **Reset** zuerst abbrechen, dann bestätigen. Fortschritt aller Instanzen muss leer sein. Einstellungen und Name bleiben bestehen. Die individuelle Sicherung muss vorhanden sein.

Weitere offene Punkte aus Phase 1 sind insbesondere der Mengenabgleich für Saddlebags, Start ohne Cache, echte Zu- und Abgänge, Rücktransfer, Stapelteilung und manuelles Aktualisieren. Der Charakterwechsel wurde nur automatisiert geprüft. Den produktiven Cache für diese Tests nicht entfernen.

## Empfehlung

Die Planung der Bedienoberfläche kann auf den vorhandenen Kernfunktionen aufbauen. Vor der Implementierung von Phase 3 sollten der Update-Test, die Qualitätsverteilung über mehrere Instanzen und die Sicherungen im Spiel abgenommen werden. Eine separate Freigabe bleibt erforderlich.
