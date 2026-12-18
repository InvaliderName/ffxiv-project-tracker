# Phase 3 – Gruppensynchronisierung

Ergänzung zu [Ingame-Abnahme](PHASE_3_TESTS.md) vom 18.12.2026. Dieser Nachtrag aktualisiert die dort noch offenen Prüfungen der Fälle 6–8.

- [x] 6. Eine neu angelegte Phase erscheint in beiden gruppierten Instanzen.
- [x] 7. Die neuen Phasen bilden nach dem Speichern eine gemeinsame Gruppe.
- [x] 8. Ein neu angelegter Step erscheint in beiden Phasen. Die Steps teilen sich eine Gruppe und besitzen eigenständige IDs.

Manuell im Spiel geprüft und mit dem gespeicherten Zustand abgeglichen. Der Abschluss des einzigen Steps einer materialfreien Phase schließt diese nur in der betreffenden Instanz ab. In der anderen Instanz bleiben Phase und Step offen.

Gruppenwechsel und Aufhebung der Gruppierung stehen noch aus.
