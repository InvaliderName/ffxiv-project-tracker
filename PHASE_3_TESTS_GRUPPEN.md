# Phase 3 – Gruppensynchronisierung

Ergänzung zu [Ingame-Abnahme](PHASE_3_TESTS.md) vom 18.12.2026. Dieser Nachtrag aktualisiert die dort noch offenen Prüfungen der Fälle 6–8.

- [x] 6. Eine neu angelegte Phase erscheint in beiden gruppierten Instanzen.
- [x] 7. Die neuen Phasen bilden nach dem Speichern eine gemeinsame Gruppe.
- [x] 8. Ein neu angelegter Step erscheint in beiden Phasen. Die Steps teilen sich eine Gruppe und besitzen eigenständige IDs.

Manuell im Spiel geprüft und mit dem gespeicherten Zustand abgeglichen. Der Abschluss des einzigen Steps einer materialfreien Phase schließt diese nur in der betreffenden Instanz ab. In der anderen Instanz bleiben Phase und Step offen.

## Fall 9 – Gruppenwechsel im Entwurf

Nach dem Wechsel einer Instanz in eine andere Gruppe erscheint eine neue Phase nur in der bearbeiteten Instanz. Ein neuer Step in den weiterhin gekoppelten Phasen erscheint in beiden Instanzen. Vor dem Speichern ist die bisherige Instanzgruppe in der Projektdatei erhalten.

Offen bleiben die Kontrolle nach dem Speichern, der Fortschritt der zuvor abgeschlossenen Phase mit zusätzlichem Step und Fall 10 zur Aufhebung einer Gruppierung.

## Fall 9 – Vorschau vor der Bestätigung

Der Dialog bietet eine Sicherung an und kündigt die Wiederöffnung einer abgeschlossenen Phase ohne Verlust erledigter Steps an. Die Zuordnung zur betroffenen Phase wurde lokal geprüft. Sicherung und Ergebnis nach Bestätigung sind noch offen.

Offene UI-Nachbesserung für die Vorschau. Instanz und Phase mit Namen anzeigen, technische Schlüssel und boolesche Werte durch verständliche Folgen ersetzen. Gleichnamige Ergänzungen je Instanz unterscheiden und Änderungen an Gruppen und Automatik getrennt benennen. Die derzeitige Sammelmeldung lässt die tatsächliche Änderung offen.
