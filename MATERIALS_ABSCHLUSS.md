# 0.3.8.0 · Erweiterte Materialübersicht

[Entwicklung](MATERIALS_PROGRESS.md) · [Berechnungsregeln](ARCHITECTURE.md) · [Nutzerabnahme](MATERIALS_TESTPLAN.md)

- A · 01cf301. Gesamtbedarf, Abschlüsse und Zuteilung stammen aus Balance. Der Tooltip nutzt dieselben Anteile wie Progress. Bei unbekanntem Bestand bleiben abgeschlossene Anteile bekannt.
- B · ImGuiLab 0.2.2.0, Quellstand ac79beb. Native Materialdarstellung vom Nutzer freigegeben.
- C · c10a20a. Nur die Materialübersicht übernommen. Drei Spalten, Zahlen im Balken, gruppierte Herkunft und Seitenwechsel. Manuelle NQ/HQ-Eingabe und bestehende Qualitätspriorität bleiben erhalten. Die Filter berücksichtigen unbekannte Werte und unterscheiden Bestand von Deckung.
- D · 646 lokale Prüfungen bestanden, davon 586 aus 0.3.7.0 und 60 neue. Der große Test vergleicht 560 Step-Anteile und 80 unverteilte Anteile in zehn Instanzen mit Progress. Er bestätigt auch bei anderer Darstellungsreihenfolge die unveränderte Zuteilung. Lokaler API-Build sowie Paket- und Manifestprüfung erfolgreich.

Keine Datenmigration oder Änderung der gespeicherten Abschlüsse. Keine produktiven Daten als Testdaten. Die Prozentanzeige ist gerundet. Maßgeblich für die Beschaffung bleibt die exakte Fehlmenge. Bei wenig Platz zeigt der Balken eine Kurzform. Keine Ingame-Prüfung durch Work. M-01 und M-02 sind nutzerseitig offen.
