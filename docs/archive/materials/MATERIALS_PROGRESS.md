# Materialübersicht und Herkunft · Ziel 0.3.8.0

## A · Berechnungsgrundlage

Ausgangsstand 35397fb, Version 0.3.7.0 abgenommen. Balance.Calculate liefert bereits Gesamtbedarf, abgeschlossene Mengen und den je Phase zugeteilten Bestand. Die bisherige Beschriftung in Presentation.Stock bezieht sich auf den Restbedarf. Der bisherige Tooltip nennt diesen Rest je Phase ohne Step-Anteile.

Demand ergänzt die Deckung und ihre Bestandteile. Balance.Origins liefert die tatsächlichen Anteile je Instanz, Phase und Step aus derselben Aufteilung wie Progress. Bei unbekanntem Bestand bleiben offene Anteile unbekannt. Für vollständig abgeschlossene Zeilen ist kein Bestand erforderlich. Überschuss gehört nicht zur Deckung. Die Zuordnung von Mengen, Speicherung und Progress bleiben unverändert.

Lokaler API-Build und [SDK-Lauf für 01cf301](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52355058185) erfolgreich. 616 Prüfungen bestanden, darunter 30 neue in CoverageTests. Beispiele umfassen 114 von 300, Current, Cached, Manual, Qualitätsvorrang, unbekannten Bestand, explizite Null, Wiederöffnen, Reset und Summenabgleich.

## B · Entwurf

Nur in ImGuiLab. Drei Spalten mit einer Beschriftung im Balken. Für unbekannte Bestände zeigt die Probe „? (100) / 300 · ? %“. Längere Belege bleiben im selben Tooltip. Vorschlag zur Freigabe ist eine begrenzte Anzahl Zeilen mit wiederholtem Instanz- und Phasenkontext bei Seitenwechsel per Bild auf/ab. Keine zweite Ansicht und keine Datenbearbeitung. Die Zusammenfassung bleibt sichtbar.

## B · Native Probe bereitgestellt

[ImGuiLab 0.2.2.0](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.2.0) mit [Materials.cs](https://github.com/InvaliderName/ImGuiLab/blob/ac79beb/src/ProjectTrackerUiLab/Materials.cs) aus ac79beb. Lokale Prüfung aller acht Mengenbeschriftungen und bekannten Fehlmengensummen. [SDK und Veröffentlichung 9d2eada](https://github.com/InvaliderName/ImGuiLab/actions/runs/52355869348) ohne Fehler oder Warnungen, öffentliches ZIP und Manifest per SHA-256 bestätigt. Die Probe wurde getrennt vom produktiven Tracker bereitgestellt.

## B · Nutzerfreigabe am 28.12.2026

Der Nutzer hat die native Materialdarstellung visuell freigegeben und C und D beauftragt. Übernommen werden nur die drei Spalten, segmentierten Balken mit Mengen im Balken und gruppierten Herkunftsnachweise aus ac79beb. Keine Änderungen an Navigation oder Header. Die Freigabe der Probe ist keine Abnahme der produktiven Integration.

## C · Produktive Integration

Die Materialtabelle verwendet den freigegebenen Balken und den Herkunftstooltip aus ImGuiLab ac79beb mit Tracker-Canvas und realen Anteilen. Der manuelle Dialog bleibt erhalten. Labels sind auf Deutsch und Englisch verfügbar. Der Filter für Fehlmengen verwendet Shortfall, zusätzlich sind Gesamtbedarf, Deckung und Deckung in Prozent filter- und sortierbar. Der erste Testlauf erkannte eine geänderte Reihenfolge unbekannter Bestände. Die bisherige Sortierregel wurde wiederhergestellt.

Lokaler API-Build erfolgreich, 641 Prüfungen bestanden. 25 neue Fälle prüfen unter anderem Beschriftungen, Herkunft, kombinierte Filter und beide Sortierrichtungen. Als Nächstes folgen D mit Gesamtprüfung, Nutzerablauf und Veröffentlichung. Keine Ingame-Tests durch Work.

## D · Releasevorbereitung

[SDK-Prüfung C](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52359098718) mit 641 erfolgreichen Prüfungen. Zielversion 0.3.8.0. Fünf zusätzliche Prüfungen für 640 Herkunftszeilen. Lokal insgesamt 646 bestanden und Paket mit beiden Assemblies und Manifest validiert. [Abschlussbericht](MATERIALS_ABSCHLUSS.md) und [Nutzerablauf](MATERIALS_TESTPLAN.md) vorbereitet. Nächster Schritt ist der SDK-Build des Release-Kandidaten, danach Veröffentlichung und öffentlicher Downloadabgleich.

## D · Veröffentlicht

[Release-Kandidat e772172](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52359460758) und [Veröffentlichung 77d7a5d](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52359689296) erfolgreich. Beide Läufe bestätigten 646 Prüfungen, null Fehler und null Warnungen. Öffentliche Downloads von ZIP und Manifest stimmen mit den geprüften Artefakten überein. Regulärer Workflow nach einmaligem Auslöser wiederhergestellt.

## 01.01.2027 · Nutzerabnahme und Hotfix 0.3.8.1

[M-01 und M-02](MATERIALS_TESTPLAN.md) fachlich abgeschlossen. Unbekannter automatischer Bestand war im Lauf nicht gegeben. Die vier im [Abschlussbericht](MATERIALS_ABSCHLUSS.md) beschriebenen UI-Befunde werden getrennt geprüft.

UI-01 ließ sich in einem isolierten ImGui-1.88-Kontext reproduzieren. Bei 800 Pixel Fensterbreite und einem Zug um 30 Pixel nach links blieb die rechte Grenze bei 722. Die linke bewegte sich von 313 auf 340. Die Sperre NoResize verhinderte den Ausgleich über die dritte Spalte. Nach Entfernen nur dieser Sperre blieb die linke Grenze bei 313 und die rechte verschob sich von 722 auf 692. WidthFixed bestimmt weiterhin die Startbreite.

UI-02 bis UI-04 entstanden durch den spaltenabhängigen Ausrichtungsfaktor im Header und den Faktor 1 bei Fehlmengen. Der Faktor 0,5 bezieht sich jetzt jeweils auf die aktuelle Zellbreite. Materialtexte und Fortschrittsbalken bleiben unverändert.

646 bisherige Prüfungen, lokaler API-Build, ZIP und Manifest erfolgreich. [MaterialTable.ps1](../../../tests/MaterialTable.ps1) mit PowerShell 7 und DALAMUD_HOME separat ausgeführt. 24 simulierte Ziehbewegungen mit 400, 800 und 1400 Pixeln, beiden Modi, beiden Grenzen und beiden Richtungen bestanden. Ausrichtungsargumente im Quellcode geprüft. Keine Ingame-Tests durch Work. Keine Änderung von Datenformat, Speicherung oder Fachlogik. Nach SDK-Prüfung und Veröffentlichung nur [HF-01 und HF-02](MATERIALS_HOTFIX_TESTPLAN.md) durch den Nutzer.

## Veröffentlichung 0.3.8.1

[Kandidat bd2ec4f](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53148964557) und [Release d5ca093](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53149101867) mit jeweils 646 bestandenen Prüfungen, null Fehlern und null Warnungen. Paket und Manifest validiert. Der einmalige Auslöser war an den geprüften Vorgänger und die Veröffentlichungsnachricht gebunden. Regulärer Workflow wiederhergestellt. Es folgt nur noch die Nutzerprüfung HF-01 und HF-02.

## Nutzerabnahme 0.3.8.1 · 01.01.2027

[HF-01 und HF-02](MATERIALS_HOTFIX_TESTPLAN.md) nutzerseitig bestanden. Alle sechs Schritte erfolgreich, keine Abweichungen. UI-01 bis UI-04 sind bestätigt behoben. Die Materialübersicht und Herkunftsnachweise sind im vereinbarten Umfang vollständig abgenommen. Die [historische Einschränkung zu M-02](MATERIALS_TESTPLAN.md) bleibt erhalten. Keine Nachtests offen.
