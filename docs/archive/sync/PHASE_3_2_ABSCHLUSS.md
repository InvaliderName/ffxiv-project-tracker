# Phase 3.2 · Vorläufiger technischer Abschlussbericht

Stand 21.12.2026 · Testversion veröffentlicht, keine technische oder ergonomische Abnahme.

## Checkpoints auf main

| Commit | Inhalt | Windows-Lauf |
|---|---|---|
| bd0fc3c | Gruppentexte und Freigaberegel | 50685066894 |
| d8d7b8c | Anforderungen und Matrixmodell | 50685807469 |
| 06b803e | ImGui-Matrix | 50686282314 |
| c9500ad | Integration, Kompatibilität, Version 0.3.2.0 | 50691254836 |

## Verhalten

Phasen- und Steptexte folgen der jeweiligen Gruppe. Instanztexte und Fortschritte bleiben individuell. Bestehende Verknüpfungen überstehen Namenswechsel. Ein Beitritt gleicht Inhalte nicht rückwirkend an. Die explizite Fusion kann fehlende Elemente ergänzen und verwendet für die Konfliktauswahl nur bereits vorhandene Quellen.

Materialien und Goals lassen sich direkt individuell anlegen oder lösen. Gemeinsame Änderungen lassen lokale Ausnahmen bestehen. Bei Kollisionen beim Anlegen oder erneuten Verbinden kann nach Rückfrage die konfliktfreie Teilmenge übernommen werden. Abweichende gemeinsame Werte vor dem Wiederverbinden prüfen. Die zentrale Materialprüfung bleibt maßgeblich. Eine individuelle Stepzeile ergänzt fehlenden lokalen Phasenbedarf. Beim Entfernen oder Qualitätswechsel bleibt der bisherige Bedarf unver­teilt. Die lokale Kennzeichnung gehört zur Definition, einschließlich Kopien und Vorlagenvergleich. Keine Übertragung von Abschlussdaten durch Gruppenwechsel.

Die drei Matrizen zeigen Namen und Elternkontext, gemeinsame Ansichtssortierung, bedarfsgerechte Höhen und feste Gruppenspalten mit fixierten Köpfen und Namensspalte. G-Nummern sind je Ebene verdichtet und keine gespeicherten Schlüssel. Beim erneuten Laden kann sich die sichtbare Reihenfolge aus der Struktur ergeben. Gruppenauflösung entfernt Verknüpfungen. Leere neue Spalten sind temporär. Ab 49 Gruppen zusätzliche Seitennavigation wegen der Tabellenbreite. Sehr schmale Fenster können zusätzliche Scrollwege erfordern. DE/EN, Layouts und größere Materials-Schrift im Spiel prüfen.

## Daten und Nachweise

Optionales Individual-Feld, fehlend oder false bedeutet bisheriges Verhalten. Kein Schemawechsel, keine Umschreibung beim Laden und keine separate Migration. Kompatibilität und bytegleiche Bearbeitungssicherung mit synthetischen Altdaten geprüft. Kein realer Nutzerdatenbestand getestet. Vor Update Sicherung behalten, kein ungeprüftes Downgrade mit neuen Feldern.

353 lokale Prüfungen und 353 im Windows-Lauf bestanden, darunter synthetische zehn Jobs mit acht Phasen und sieben Steps je Phase, individuelle Waffen und Materia, gemeinsame Mengen, Fusion und Drei-Wege-Vergleich. Separate ImGui-Probe ersetzt keine Ingame-Abnahme.

[Windows-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50691254836) mit 0 Fehlern und 0 Warnungen. Paket und repo.json für ProjectTracker, API 15, ein Kanal geprüft. SHA256 von latest.zip dieses Laufs lautet 9FBB593E4F5F9AC31777EA8F3E65F2E42F27F39EF693C1B7244B5ABBCACE661D. Spätere Pakete separat prüfen.

## Veröffentlichung am 21.12.2026

[Release-Lauf 50692137266](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50692137266) · Commit 8b58532 · 353/353 Prüfungen, 0 Warnungen, 0 Fehler. [Testversion 0.3.2.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.2.0) veröffentlicht. Der Workflow hat die öffentlichen Downloads von repo.json und latest.zip per Hash mit den Build-Dateien verglichen. SHA256 von latest.zip lautet CCE39B243B527EF82F5E6274E7519FDDA0E143467FC71DFB8577647F99ECD1CA. Regulärer Ingame-Updateweg und Abnahme offen.

## Offen

Reguläres Update, Bestand und Ergonomie gemäß PHASE_3_2_TESTPLAN.md und PHASE_3_2_TESTSTATUS.md in sechs einzeln freizugebenden Blöcken prüfen. Alle 20 Fälle offen. Abschlussbericht nach Durchführung ergänzen. Keine weitere Phase begonnen.
