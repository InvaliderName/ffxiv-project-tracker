# Materialübersicht und Herkunft · Ziel 0.3.8.0

## A · Berechnungsgrundlage

Ausgangsstand 35397fb, Version 0.3.7.0 abgenommen. Balance.Calculate liefert bereits Gesamtbedarf, abgeschlossene Mengen und den je Phase zugeteilten Bestand. Die bisherige Beschriftung in Presentation.Stock bezieht sich auf den Restbedarf. Der bisherige Tooltip nennt diesen Rest je Phase ohne Step-Anteile.

Demand ergänzt die Deckung und ihre Bestandteile. Balance.Origins liefert die tatsächlichen Anteile je Instanz, Phase und Step aus derselben Aufteilung wie Progress. Bei unbekanntem Bestand bleiben offene Anteile unbekannt. Für vollständig abgeschlossene Zeilen ist kein Bestand erforderlich. Überschuss gehört nicht zur Deckung. Die Zuordnung von Mengen, Speicherung und Progress bleiben unverändert.

Lokaler API-Build und [SDK-Lauf für 01cf301](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52355058185) erfolgreich. 616 Prüfungen bestanden, darunter 30 neue in CoverageTests. Beispiele umfassen 114 von 300, Current, Cached, Manual, Qualitätsvorrang, unbekannten Bestand, explizite Null, Wiederöffnen, Reset und Summenabgleich.

## B · Entwurf zur Zwischenabnahme

Nur in ImGuiLab. Drei Spalten mit einer Beschriftung im Balken. Für unbekannte Bestände zeigt die Probe „? (100) / 300 · ? %“. Längere Belege bleiben im selben Tooltip. Vorschlag zur Freigabe ist eine begrenzte Anzahl Zeilen mit wiederholtem Instanz- und Phasenkontext bei Seitenwechsel per Bild auf/ab. Keine zweite Ansicht und keine Datenbearbeitung. Die Zusammenfassung bleibt sichtbar.

## B · Native Probe bereitgestellt

[ImGuiLab 0.2.2.0](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.2.0) mit [Materials.cs](https://github.com/InvaliderName/ImGuiLab/blob/ac79beb/src/ProjectTrackerUiLab/Materials.cs) aus ac79beb. Lokale Prüfung aller acht Mengenbeschriftungen und bekannten Fehlmengensummen. [SDK und Veröffentlichung 9d2eada](https://github.com/InvaliderName/ImGuiLab/actions/runs/52355869348) ohne Fehler oder Warnungen, öffentliches ZIP und Manifest per SHA-256 bestätigt. Nur die Veröffentlichung der Lab-Probe wurde freigegeben. Der Tracker bleibt auf 0.3.7.0.

[Prüfablauf im Lab](https://github.com/InvaliderName/ImGuiLab/blob/main/README.md) mit /ptui unter Materialien. Onyx überfahren, Silver und Darksteel vergleichen, bei Alumina Salts den unbekannten Rest prüfen. Fenster schmaler ziehen und bei Thavnairian Mist mit Bild auf/ab blättern. Entscheidung zu Balken, Beschriftung und gruppiertem Tooltip einschließlich Seitenwechsel offen.

## Noch ausstehend

Zuerst Nutzerentscheidung zu B abwarten und dokumentieren. Erst danach C mit Produktivansicht, Filterung, Sortierung, manueller Bestandsbearbeitung, bestehender Einstellung für Farbverläufe und DE/EN. D umfasst Regressionen, kompakten Nutzerablauf, Dokumentation, Paket und Veröffentlichung. Kein Ingame-Test durch Work.
