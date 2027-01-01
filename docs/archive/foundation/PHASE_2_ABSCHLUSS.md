# Abschlussbericht Phase 2 – Generische Kernlogik

**15. Dezember 2026 · Project Tracker 0.2.0.0 · Technische Testversion**

Die technische Kernfunktionalität von Phase 1 ist abgenommen. Die Projektlogik und die technische Testansicht von Phase 2 sind implementiert. Der Datenerhalt beim Update und die wesentlichen Projektfunktionen sind im Spiel bestätigt. Die technische Kernfunktionalität und die durchgeführten Funktionstests wurden am 16.12.2026 formal abgenommen. Phase 3 wurde nicht begonnen.

## Übergabe

- [Implementierung und Tests](https://github.com/InvaliderName/ffxiv-project-tracker/commit/4bf6a1d5df2640326684d67037c647f25319b0d3)
- [Erster Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49614840504)
- [Release-Commit](https://github.com/InvaliderName/ffxiv-project-tracker/commit/8144ea0d4a993aa5f3163b3c30d764b8415f12b5) und [Release-Workflow](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49615263367)
- [Testrelease 0.2.0.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.2.0.0)
- [Architektur](../../../ARCHITECTURE.md) · [Testmatrix](../history/KNOWN_ISSUES-0.3.9.1.md) · [Roadmap](../../../ROADMAP.md)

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

Die GitHub-Anbindung unterstützte keinen direkten manuellen Workflow-Start. Die ausdrückliche Freigabe wurde deshalb mit einem einmaligen Auslöser auf main umgesetzt, begrenzt auf den geprüften Vorgängercommit, das Repository und die Release-Nachricht für 0.2.0.0. Die reguläre Versions- und Paketprüfung blieb aktiv. Der Abschlusscommit entfernt diesen Auslöser. Die damalige separate Freigabepflicht wurde durch [AGENTS.md](../../../AGENTS.md) abgelöst.

Die Tests nutzen temporäre Verzeichnisse und synthetische Daten. Sie prüfen unter anderem das Rechenbeispiel 90 Bedarf, 30 erledigt, 45 angerechnet und 15 fehlend, die Priorisierung von HQ und NQ, unveränderte gespeicherte Stände nach Fehlern, Charaktertrennung, Archivschutz und das tatsächliche Wiedereinlesen von Sicherungen. Die Prüfung von Assemblies und JSON ersetzt keinen Test in einem laufenden Spiel.

## Manuelle Prüfung von 0.2.0.0

| Bereich | Ergebnis im Spiel |
|---|---|
| Update | Bei deaktiviertem Allagan Tools blieben Auswahl, Abrufzeit und Bestände erhalten. Nach Reaktivierung wechselte die Anzeige selbstständig auf Current. |
| Validierung | Drei Steps à 30 bei einem Soll von 80 ergaben 10 Überschuss. Der Entwurf blieb erhalten, der gespeicherte Stand unverändert. Die Korrektur auf 100 ließ sich speichern. |
| Material und Quellen | Zwei Instanzen mit gemeinsamem Bestand, einmaligem Qualitätsbedarf und optionaler FC-Truhe geprüft. Exklusive Anforderungen erhielten Vorrang vor Any. |
| Fortschritt | Getrennte Instanzen, unverteilte Restmenge, Phasenabschluss und Wiederöffnen mit erhaltenen Steps sowie Wiederöffnen über einen materialfreien Step bestätigt. |
| Verwaltung | Inactive blieb bearbeitbar, Archived sperrte Änderungen. Nach der Rückkehr zu Active und nach Neuladen des Plugins blieb der Fortschritt erhalten. |
| Migration | Die Vorschau ließ das Projekt unverändert. Nach Übernahme der Mengenänderung von v3 auf v6 blieben 90 erledigt. Nach dem späteren Reset und zwei erneut erledigten Steps entfernte v8 Step 3 aus beiden Instanzen. Von 300 blieben 240 offen. |
| Reset | Abbruch ohne Änderung. Nach Bestätigung waren beide Instanzen zurückgesetzt, Definition, Status und Quellen erhalten. |
| Unabhängigkeit | Nach Duplizieren der Vorlage und Löschen des Originals blieb das Projekt mit Fortschritt und Materialberechnung nutzbar. |

Ergänzend wurden lokal der identische Cache-Hash vor und nach dem Update sowie Inhalt und Prüfsummen der Migrations- und Reset-Sicherungen geprüft. Beim Entfernen von Step 3 blieben die IDs der anderen Steps und der gespeicherte Fortschritt erhalten. Eine Wiederherstellung im laufenden Spiel wurde nicht durchgeführt.

## Offene Prüfungen

Für die Projektansicht stehen der Vergleich von Current und Cached sowie das Verhalten ganz ohne Bestand im Spiel aus. Der vollständige Spielneustart mit Projektdaten ist ebenfalls offen. Der Plugin-Neustart wurde geprüft. Den produktiven Cache für diese Tests erhalten.

Aus Phase 1 bleiben unter anderem der Mengenvergleich der Saddlebags, Start ohne Cache, Zu- und Abgänge, Rücktransfer, Stapelteilung, manuelle Aktualisierung und die Anzahl aktiver Installationen offen. Der Charakterwechsel wurde mangels Zweitcharakter nur automatisiert geprüft. Details stehen in der [Testmatrix](../history/KNOWN_ISSUES-0.3.9.1.md).

## Empfehlung

Die Kernlogik ist aus technischer Sicht bereit für die Planung von Phase 3. Es gibt keinen bekannten blockierenden Befund aus den durchgeführten Prüfungen. Die geplante Oberfläche soll Projektbearbeitung, Vorlagenbearbeitung und Neuanlage klar unterscheiden und lokale Projektänderungen bei späteren Vorlagenupdates schützen. Die Restprüfungen bleiben dokumentiert. Vor dem Editor folgt die [Recherche aus Phase 2.5](PHASE_2_5_RECHERCHE.md). Für die Umsetzung ist eine separate Freigabe erforderlich.
