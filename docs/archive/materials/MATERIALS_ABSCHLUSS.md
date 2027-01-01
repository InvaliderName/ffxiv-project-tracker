# 0.3.8.0 · Erweiterte Materialübersicht

[Entwicklung](MATERIALS_PROGRESS.md) · [Berechnungsregeln](../../../ARCHITECTURE.md) · [Nutzerabnahme](MATERIALS_TESTPLAN.md)

- A · 01cf301. Gesamtbedarf, Abschlüsse und Zuteilung stammen aus Balance. Der Tooltip nutzt dieselben Anteile wie Progress. Bei unbekanntem Bestand bleiben abgeschlossene Anteile bekannt.
- B · ImGuiLab 0.2.2.0, Quellstand ac79beb. Native Materialdarstellung vom Nutzer freigegeben.
- C · c10a20a. Nur die Materialübersicht übernommen. Drei Spalten, Zahlen im Balken, gruppierte Herkunft und Seitenwechsel. Manuelle NQ/HQ-Eingabe und bestehende Qualitätspriorität bleiben erhalten. Die Filter berücksichtigen unbekannte Werte und unterscheiden Bestand von Deckung.
- D · 646 lokale Prüfungen bestanden, davon 586 aus 0.3.7.0 und 60 neue. Der große Test vergleicht 560 Step-Anteile und 80 unverteilte Anteile in zehn Instanzen mit Progress. Er bestätigt auch bei anderer Darstellungsreihenfolge die unveränderte Zuteilung. Lokaler API-Build sowie Paket- und Manifestprüfung erfolgreich.

Keine Datenmigration oder Änderung der gespeicherten Abschlüsse. Keine produktiven Daten als Testdaten. Die Prozentanzeige ist gerundet. Maßgeblich für die Beschaffung bleibt die exakte Fehlmenge. Bei wenig Platz zeigt der Balken eine Kurzform. Keine Ingame-Prüfung durch Work.

## Veröffentlichung

[0.3.8.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.8.0) steht im bestehenden Dalamud-Kanal bereit. Quellstand e772172, Release 77d7a5d. [SDK-Build und Downloadprüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52359689296) mit 646 erfolgreichen Prüfungen, null Warnungen und null Fehlern. API-15-Manifest und ZIP validiert und beide öffentlichen Downloads per SHA-256 abgeglichen.

SHA-256 von latest.zip `01AF2BD67082B634C78BE842A93C2B3FD0A48E2BDE2DAA3B4A4BC4BD08445A47`.

## Nutzerabnahme 0.3.8.0 · 01.01.2027

[M-01 und M-02](MATERIALS_TESTPLAN.md) sind fachlich abgeschlossen. Der Nutzer bestätigte unbekannte manuelle Bestände. Bei der automatischen Quelle war der Bestand zum Prüfzeitpunkt mit Current und Menge null bekannt. Der offene Bedarf war daher korrekt als fehlend markiert. Unbekannter automatischer Bestand wurde in diesem Schritt nicht separat geprüft. Alle übrigen fachlichen Prüfschritte bestanden.

Vier UI-Befunde gehen in die [separate Nachprüfung](MATERIALS_HOTFIX_TESTPLAN.md) über.

- UI-01 · Beim Ziehen zwischen Progress und Missing wanderte ausschließlich die Grenze zwischen Material und Progress. Die angefasste Grenze blieb stehen.
- UI-02 · Die Überschrift Material stand links.
- UI-03 · Die Überschrift Missing stand rechts.
- UI-04 · Die Fehlmengen standen rechts.

## [Hotfix 0.3.8.1](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.8.1)

Die Größensperre von Missing leitete die Größenänderung auf Material um. Die Startbreite bleibt erhalten, die Sperre entfällt. Überschriften und Fehlmengen verwenden die Mitte der jeweils aktuellen Zellbreite. Keine Änderungen an der Berechnung oder gespeicherten Daten.

[Build und Veröffentlichung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53149101867) erfolgreich. 646 Prüfungen bestanden, 0 Fehler, 0 Warnungen. Installationspaket und Repository-Manifest öffentlich abgerufen und per SHA-256 bestätigt. ZIP-Prüfsumme `771EB98AA033C11C6062579F0C163C645E61B72D52F0245A767D06F59206A9DF`.

Separat 24 automatisierte Ziehbewegungen in ImGui 1.88 bestanden und Ausrichtungsparameter geprüft. [Details](MATERIALS_PROGRESS.md). Keine Ingame-Prüfung durch Work. Ausschließlich [HF-01 und HF-02](MATERIALS_HOTFIX_TESTPLAN.md) sind offen.

## Nutzerabnahme 0.3.8.1 · 01.01.2027

[HF-01 und HF-02](MATERIALS_HOTFIX_TESTPLAN.md) nutzerseitig bestanden. Alle sechs Schritte erfolgreich, keine Abweichungen. UI-01 bis UI-04 sind bestätigt behoben. Die Materialübersicht und Herkunftsnachweise sind im vereinbarten Umfang vollständig abgenommen. Die [historische Einschränkung zu M-02](MATERIALS_TESTPLAN.md) bleibt erhalten. Keine Nachtests offen.
