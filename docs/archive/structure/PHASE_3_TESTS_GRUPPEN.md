# Phase 3 – Gruppensynchronisierung

Ergänzung zu [Ingame-Abnahme](PHASE_3_TESTS.md) vom 18.12.2026. Dieser Nachtrag aktualisiert die dort noch offenen Prüfungen der Fälle 6–11.

- [x] 6. Eine neu angelegte Phase erscheint in beiden gruppierten Instanzen.
- [x] 7. Die neuen Phasen bilden nach dem Speichern eine gemeinsame Gruppe.
- [x] 8. Ein neu angelegter Step erscheint in beiden Phasen. Die Steps teilen sich eine Gruppe und besitzen eigenständige IDs.

Manuell im Spiel geprüft und mit dem gespeicherten Zustand abgeglichen. Der Abschluss des einzigen Steps einer materialfreien Phase schließt diese nur in der betreffenden Instanz ab. In der anderen Instanz bleiben Phase und Step offen.

## Fall 9 – Gruppenwechsel im Entwurf

Nach dem Wechsel einer Instanz in eine andere Gruppe erscheint eine neue Phase nur in der bearbeiteten Instanz. Ein neuer Step in den weiterhin gekoppelten Phasen erscheint in beiden Instanzen. Vor dem Speichern ist die bisherige Instanzgruppe in der Projektdatei erhalten.


## Fall 9 – Vorschau vor der Bestätigung

Der Dialog bietet eine Sicherung an und kündigt die Wiederöffnung einer abgeschlossenen Phase ohne Verlust erledigter Steps an. Die Zuordnung zur betroffenen Phase wurde lokal geprüft.

Offene UI-Nachbesserung für die Vorschau. Instanz und Phase mit Namen anzeigen, technische Schlüssel und boolesche Werte durch verständliche Folgen ersetzen. Gleichnamige Ergänzungen je Instanz unterscheiden und Änderungen an Gruppen und Automatik getrennt benennen. Die derzeitige Sammelmeldung lässt die tatsächliche Änderung offen.

## Fall 9 – nach dem Speichern bestätigt

- [x] Die Instanzen sind in getrennten Gruppen. Die gekoppelte Phase bleibt synchronisiert. Die zusätzliche Phase erscheint nur in der ersten Instanz, der neue Step in beiden.
- [x] Die zuvor abgeschlossene Phase ist wieder offen. Alle bisherigen Step-Abschlüsse sind unverändert erhalten. Der neue Step ist in beiden Instanzen offen.
- [x] Die lokale Änderungssicherung enthält den vorherigen Projektstand und stimmt bytegenau mit der regulären Sicherung überein. Eine Wiederherstellung wurde nicht ausgeführt.

## Fall 10 – Aufheben der Phasengruppierung

Der neue Step wurde in der entkoppelten Phase der zweiten Instanz angelegt und erscheint nur dort. Die bereits gekoppelten Steps zeigen weiterhin in beiden Instanzen Gruppensymbole. Der Nutzer hat die Eingabe in der zweiten Instanz bestätigt. Die Prüfung nach dem Speichern bestätigt die Trennung.

- [x] Die zweite Phase ist unabhängig. Der zusätzliche Step bleibt lokal, die bisherigen Step-Gruppen und der getrennte Fortschritt bleiben erhalten.

## Fall 11 – Fusionsvorschau

Die Vorschau zeigt Ergänzungen in beiden Richtungen und bietet die abweichenden Phasenbedarfe getrennt zur Auswahl an. Speichern der gültigen Fusion und Sicherung sind noch offen.

Offene UI-Nachbesserung. Die Auswahl zeigt rohes JSON, interne Item-IDs und technische Verknüpfungshinweise. Die Vorschau sollte die Unterschiede je Instanz mit Itemnamen, Qualität und Menge sowie die Richtung der Ergänzungen zeigen. Bei der Auswahl muss erkennbar sein, ob der Bedarf alle zusammengeführten Step-Zuordnungen abdeckt.

## Fall 11 – Abbruch und Gruppenanzeige

Nach Abbruch der Vorschau blieben die unterschiedlichen Strukturen im Editor erhalten. Der lokale Dateivergleich vor und nach dem Abbruch bestätigt einen bytegleichen Projektstand.

Offene UI-Nachbesserung in Editor und Fortschrittsansicht. Auch Phasen in getrennten Gruppen mit jeweils nur einem Mitglied tragen dasselbe gelbe Gruppensymbol. Dadurch entsteht der Eindruck einer aktiven Kopplung. Einzelmitglieder sollten als „Keine weitere Phase verbunden“ erkennbar sein. Bei aktiver Kopplung sollte ein Tooltip die anderen Mitglieder mit Instanz und Phase benennen. Bei der Abnahme beide Zustände vergleichen.

## Fall 11c – Überverteilung in der Vorschau

Die Auswahl des kleineren Phasenbedarfs führt zu zwei korrekten, gleichzeitig sichtbaren Fehlermeldungen, je einer pro Instanz. Die gespeicherte Projektdatei bleibt bytegleich. Die Prüfung der Vorschau belegt noch keine Speichersperre.

Hohe Priorität für die Bedienbarkeit. Vor der Auswahl je Variante den Itemnamen, die Qualität, den Bedarf je Instanz, die Summe der Step-Mengen und den Überschuss direkt gegenüberstellen. Identische Fehler mit den betroffenen Instanzen zusammenfassen. Eine andere Variante soll ohne Neustart der Vorschau wählbar sein.

## Fall 11c – Gruppendialog nach der Vorschau

Nach dem ersten „Apply to draft“ zeigt der Gruppendialog die zusammengeführten Einträge. Der Projekteditor zeigt noch die ursprünglichen Strukturen. Die Projektdatei blieb bytegleich. Die Übernahme in den Editor ist im nächsten Abschnitt dokumentiert.

Offene UI-Nachbesserung. Die lange Liste aus Pfaden, Dropdowns und wiederholten Fusionsbuttons nutzt nur einen kleinen Teil der Fensterbreite. Gruppen mit ihren Mitgliedern nach Ebene aufklappbar anzeigen, die Fusion je Gruppe einmal anbieten und die Aktionen beim Scrollen sichtbar halten. Die beiden gleichlautenden Schaltflächen nach ihrem Ziel unterscheiden, etwa „Fusion in Gruppeneinstellungen übernehmen“ und „Änderungen in Projektentwurf übernehmen“.

## Fall 11c – Projektentwurf nach der Fusion

Nach der zweiten Übernahme zeigt der Editor in beiden Instanzen die vereinigten Phasen und Steps. Beide betroffenen Phasen sind rot als überverteilt markiert. Der Entwurf bleibt bearbeitbar. Die gespeicherte Projektdatei blieb bis hierhin bytegleich. Die Prüfung beim Speichern folgt in Fall 11d.

Beobachtung zur Reihenfolge. Jede Instanz zeigt ihre bisherige eigene Phase vor der aus der anderen Instanz ergänzten Phase. Dadurch unterscheiden sich die letzten beiden Positionen trotz gleicher Inhalte.

## Fall 11d – Speichervalidierung und Mehrfachfehler (Fall 13)

Der Editor verweigert das Speichern und zeigt beide Überverteilungen gleichzeitig mit Instanz, Phase, Qualität, Mengen und beteiligten Steps an. Der zusammengeführte Entwurf bleibt offen. Der lokale Dateivergleich bestätigt einen bytegleichen Projektstand gegenüber dem Stand vor der Fusion. Die Anzeige des Itemnamens anstelle der ID bleibt als UI-Nachbesserung offen.

## Fall 11e – Synchronisierte Korrektur im Entwurf

Die Änderung des Phasenbedarfs in einer Instanz wurde laut Ingame-Test automatisch auf die gekoppelte Phase übertragen. Beide Verteilungen erscheinen vollständig und grün. Die gespeicherte Projektdatei blieb bis zum erneuten Speicherversuch bytegleich mit dem Ausgangsstand.

Offener Anzeigefehler. Beide Fehlermeldungen des abgelehnten Speicherversuchs zeigen nach der Korrektur weiterhin den alten Bedarf und Überschuss. Bei Änderungen betroffene Hinweise aktualisieren oder entfernen. Weiterhin gültige Fehler müssen erkennbar bleiben. Die erneute Speicherung und Sicherung stehen noch aus.

## Fall 11f – Bestätigung vor dem Speichern

Beim erneuten Speicherversuch verschwinden die veralteten Fehlermeldungen. Die Vorschau zeigt Ergänzungen, eine Mengenänderung und Änderungen an Gruppierung oder Automatik. Sie kündigt keinen Verlust von Step-Abschlüssen an. Bis zur Bestätigung blieb der gespeicherte Stand bytegleich. Die Prüfung der Sicherung und der erhaltenen Abschlüsse nach der Übernahme steht noch aus.

## Fall 11 – Ergebnis nach Bestätigung

- [x] Die Fusion ist gespeichert. Beide Instanzen enthalten alle Phasen und Steps jeweils einmal. Entsprechende Phasen und Steps sind paarweise gruppiert. Die korrigierten Bedarfe wurden ohne Addition übernommen.
- [x] Der Vergleich mit der Änderungssicherung bestätigt, dass dieselben Steps abgeschlossen bleiben. Die zweite Instanz hat keinen Fortschritt übernommen.
- [x] Die Änderungssicherung stimmt bytegenau mit der Projektdatei vor der Fusion überein. Eine Wiederherstellung wurde nicht ausgeführt.

Die unterschiedliche Reihenfolge der ergänzten Phasen bleibt auch nach dem Speichern sichtbar. Die Hinweise zur Bedienbarkeit bleiben offen.

## Materialübersicht nach der Fusion

Die bisherige Anzeige von Restbedarf, angerechnetem Bestand und Fehlmenge stimmt im Spiel mit der Berechnung überein.

### Herkunft des erledigten Anteils – geplant, noch nicht implementiert

Die Übersicht soll den Gesamtbedarf, die abgedeckte Menge mit dem darin enthaltenen erledigten Anteil in Klammern und die Fehlmenge zeigen. Der Materialbalken bezieht sich auf den Gesamtbedarf. Beim Hover über den Wert ist der erledigte Anteil für das jeweilige Item und die Qualität nachvollziehbar nach Instanz, Phase und abgeschlossenem Step mit Einzelmengen aufzuschlüsseln. Direkt durch Phasenabschluss erledigten Rest separat ausweisen. Keine Doppelzählung von Phasen und Steps. Der angerechnete Inventarbestand steht getrennt davon. Die Beiträge müssen zusammen den Klammerwert ergeben.

Gestaltungsvorschlag für die Abnahme: nach Instanz und Phase gruppieren, Beiträge einrücken und Mengen rechts ausrichten. Lange Pfade vermeiden. Gleichnamige Steps in verschiedenen Instanzen müssen ohne Vorwissen unterscheidbar sein.

## Orientierung über den Instanznamen – Vorschlag für die weitere Konzeptarbeit

Instanznamen sind in der Praxis voraussichtlich gut unterscheidbar. Gleichnamige Phasen und Steps in verschiedenen Instanzen sind dagegen normal und erwünscht. Daraus folgt keine Pflicht zu eindeutigen Anzeigenamen.

Für Material-Tooltips, Gruppierungsverwaltung, Fehlermeldungen und Fusionsvorschauen soll die Instanz als primäre Orientierung dienen. Vorgeschlagen ist folgende Darstellung:

- Den Instanznamen als fett gesetzte und farblich hervorgehobene Überschrift verwenden.
- Phasen darunter einrücken und die zugehörigen Steps eine Ebene tiefer anzeigen.
- Mengen rechtsbündig ausrichten. Bei Materialangaben Zwischensummen von Einzelbeiträgen unterscheiden.
- Technische IDs und lange ausgeschriebene Hierarchiepfade in der regulären Ansicht vermeiden.

Als Prüffall eignen sich zwei unterschiedlich benannte Instanzen mit identischen Phasen- und Step-Namen. Nutzer sollen in jeder der vier Ansichten direkt erkennen können, zu welcher Instanz ein Eintrag gehört. Die konkrete Gestaltung bleibt offen. Der Vorschlag ist noch nicht umgesetzt oder abgenommen.
