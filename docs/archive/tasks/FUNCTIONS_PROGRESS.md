# Custom Tasks und manuelle Materialerfassung · 0.3.7.0

## A · Analyse abgeschlossen

Basis 4b0d4f9, API-Build und 530 lokale Prüfungen erfolgreich. Step.Manual verhindert in Project.Evaluate den automatischen Abschluss eines Steps auch nach Erfüllung seiner Ziele. Weder eigene ID noch Name, Beschreibung oder Fortschrittsfeld existieren dafür. Die Daten gehören zum Step und dessen Abschluss. Eine Umwandlung würde das Verhalten bei Wiederöffnung verändern. Das Flag bleibt unter präziserer Beschriftung bestehen. Keine Migration oder Neuberechnung alter Abschlüsse.

B verwendet Requirement, Link und Individual, die vorhandenen Editor- und Vergleichspfade sowie getrennte Zähler je PhaseKey und Anforderungs-ID. Zieländerungen behalten höchstens die neue Zielmenge. Keine Spielabfrage. C ergänzt einen optionalen Projektmodus und NQ/HQ-Paare je Item vor der gemeinsamen Zuteilung in Balance. Ohne Eintrag unbekannt. Kopien erhalten einen unabhängigen Stand. Keine Bestände in Presets. D prüft Zusammenspiel, Altstände, Paket und Veröffentlichung.

Vorhandene Widgets, Mengenfelder, Menüs und Dialoge reichen aus. Keine neue Lab-Probe. Nächster Schritt B, danach C und D. Keine Ingame-Tests durch Work.

## B · Custom Tasks

A b3808a6. Aufgaben in Phasen und Steps über die vorhandenen Menüs, gruppenfähig oder individuell. Eigene IDs je Kopie, stabiler Link statt Zuordnung über identische Namen oder Mengen. Keine Messabfrage, kein Materialbedarf. Zähler direkt oder per ±, Checkbox für Abschluss und Rücksetzung auf null. Bestehende Sicherungen und Versionsvergleiche greifen weiter. 555 lokale Prüfungen inklusive 25 neuer Fälle bestanden, API-Build erfolgreich. Keine visuelle Abnahme. Weiter mit C.

## C · Manueller Bestand

B 45c3dbb. Projektmodus und manuelle NQ/HQ-Paare umgesetzt. Leere Erfassung bleibt unbekannt, explizite Null ist bekannt. Bestehende Zuteilung teilt einen Bestand über alle Instanzen. Änderungen unter Materialien, keine parallele Progress-Eingabe. 576 lokale Prüfungen inklusive 21 neuer Fälle bestanden, API-Build erfolgreich. Weiter mit D, Integration beider Funktionen, Nutzerablauf und Release.

## D · Gesamtprüfung

Paket C f133f8e im [SDK-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52332244034) mit 576 Prüfungen bestätigt. Zehn zusätzliche Integrationsfälle, schmale Zähler und ausdrücklicher Hinweis vor dem Füllen offener Aufgaben. Lokaler API-Build für 0.3.7.0, 586 Prüfungen, ZIP und Manifest erfolgreich. [Nutzerablauf](FUNCTIONS_TESTPLAN.md) vorbereitet. Als Nächstes SDK-Prüfung, Veröffentlichung und öffentlicher Downloadabgleich.

## Release

[SDK-Kandidat 11c73d2](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52333162810) und [Veröffentlichung 4daeb82](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52333457015) erfolgreich mit jeweils 586 Prüfungen, null Fehlern und null Warnungen. Paket und Manifest öffentlich geladen und mit den Release-Artefakten abgeglichen. Einmaligen Push-Auslöser mit festem Vorgänger und Committext entfernt und Standardworkflow wiederhergestellt.

## Abgeschlossen am 28.12.2026

Der Nutzer hat [F-01 bis F-03](FUNCTIONS_TESTPLAN.md) ohne Abweichungen bestanden. Damit ist der [Entwicklungsabschnitt](FUNCTIONS_ABSCHLUSS.md) vollständig abgenommen.
