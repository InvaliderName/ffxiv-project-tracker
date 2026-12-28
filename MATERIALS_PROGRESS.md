# Materialübersicht und Herkunft · Ziel 0.3.8.0

## A · Berechnungsgrundlage

Ausgangsstand 35397fb, Version 0.3.7.0 abgenommen. Balance.Calculate liefert bereits Gesamtbedarf, abgeschlossene Mengen und den je Phase zugeteilten Bestand. Die bisherige Beschriftung in Presentation.Stock bezieht sich auf den Restbedarf. Der bisherige Tooltip nennt diesen Rest je Phase ohne Step-Anteile.

Demand ergänzt die Deckung und ihre Bestandteile. Balance.Origins liefert die tatsächlichen Anteile je Instanz, Phase und Step aus derselben Aufteilung wie Progress. Bei unbekanntem Bestand bleiben offene Anteile unbekannt. Für vollständig abgeschlossene Zeilen ist kein Bestand erforderlich. Überschuss gehört nicht zur Deckung. Die Zuordnung von Mengen, Speicherung und Progress bleiben unverändert.

Lokaler API-Build erfolgreich. 616 Prüfungen bestanden, darunter 30 neue in CoverageTests. Beispiele umfassen 114 von 300, Current, Cached, Manual, Qualitätsvorrang, unbekannten Bestand, explizite Null, Wiederöffnen, Reset und Summenabgleich.

## B · Entwurf zur Zwischenabnahme

Nur in ImGuiLab. Drei Spalten mit einer Beschriftung im Balken. Für unbekannte Bestände zeigt die Probe „? (100) / 300 · ? %“. Längere Belege bleiben im selben Tooltip. Vorschlag zur Freigabe ist eine begrenzte Anzahl Zeilen mit wiederholtem Instanz- und Phasenkontext bei Seitenwechsel per Bild auf/ab. Keine zweite Ansicht und keine Datenbearbeitung. Die Zusammenfassung bleibt sichtbar.

## Noch ausstehend

Zuerst B nativ bereitstellen und Nutzerentscheidung dokumentieren. Erst danach C mit Produktivansicht, Filterung, Sortierung, manueller Bestandsbearbeitung und DE/EN. D umfasst Regressionen, kompakten Nutzerablauf, Dokumentation, Paket und Veröffentlichung. Kein Ingame-Test durch Work.
