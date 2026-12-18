# Phase 3 – Gruppensynchronisierung

Ergänzung zu [Ingame-Abnahme](PHASE_3_TESTS.md) vom 18.12.2026. Dieser Nachtrag aktualisiert die dort noch offenen Prüfungen der Fälle 6–8.

- [x] 6. Eine neu angelegte Phase erscheint in beiden gruppierten Instanzen.
- [x] 7. Die neuen Phasen bilden nach dem Speichern eine gemeinsame Gruppe.
- [x] 8. Ein neu angelegter Step erscheint in beiden Phasen. Die Steps teilen sich eine Gruppe und besitzen eigenständige IDs.

Manuell im Spiel geprüft und mit dem gespeicherten Zustand abgeglichen. Der Abschluss des einzigen Steps einer materialfreien Phase schließt diese nur in der betreffenden Instanz ab. In der anderen Instanz bleiben Phase und Step offen.

## Fall 9 – Gruppenwechsel im Entwurf

Nach dem Wechsel einer Instanz in eine andere Gruppe erscheint eine neue Phase nur in der bearbeiteten Instanz. Ein neuer Step in den weiterhin gekoppelten Phasen erscheint in beiden Instanzen. Vor dem Speichern ist die bisherige Instanzgruppe in der Projektdatei erhalten.

Offen bleiben die Kontrolle nach dem Speichern, der Fortschritt der zuvor abgeschlossenen Phase mit zusätzlichem Step und Fall 10 zur Aufhebung einer Gruppierung.
