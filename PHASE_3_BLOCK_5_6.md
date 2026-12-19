# Ingame-Abnahme 0.3.0.0 · 19.12.2026 · Blöcke 5 und 6

Nachtrag zur [Testmatrix](PHASE_3_TESTS.md). Stand einschließlich dieses Nachtrags 22 bestätigt, 6 teilweise geprüft, 4 offen.

| Fall | Ergebnis | Beobachtung |
| --- | --- | --- |
| 22 | Bestätigt | Bei gemischtem Fortschritt klappte „− Phases“ nur die erledigte Phase ein. Offene Phasen blieben ausgeklappt. |
| 26–28 | Bestätigt | Eigene Vorlage gespeichert, Projekt mit allen Anforderungen erzeugt. Die weiße Referenz wurde nach lokaler Abweichung gelb. |
| 29 | Bestätigt | Vergleich abgebrochen, erneut geöffnet und beide Entscheidungen an getrennten Testprojekten geprüft. Beide Schritte blieben erhalten, der Mengenwert folgte der Auswahl. Lokaler Abschluss erhalten, je eine Migrationssicherung vorhanden. Die Vorschau zeigt nach der Auswahl weiterhin eine Item-ID. |
| 30 | Bestätigt | Abbruch erhielt Schritt- und Phasenabschluss. Nach Bestätigung waren beide offen. Gegenüber der Reset-Sicherung änderten sich nur Fortschritt, Änderungszeit und Revision. Definition, Gruppen und Quellen blieben erhalten. Bei einer zweiten Kopie sank die Anzahl der Ausnahmen von eins auf null. Aktuelle erfüllte Ziele schlossen beide Phasen wieder automatisch ab. |
| 31 | Teilweise | Der Nutzer bestätigte einen vollständigen PC-Neustart vor den Blöcken 5 und 6. Bestehende Projekte waren anschließend verfügbar. Für die späteren Vorlagenupdates und Resets steht der Vergleich beim nächsten regulären Spielstart aus. |
| 32 | Bestätigt | Anzeige und Refresh geprüft. Export ohne erkennbare Klarnamen oder persönliche IDs. SHA-256 aller zum Exportzeitpunkt vorhandenen Projektdateien unverändert. Der Nutzer hat den kopierten Bericht eingefügt. Alle 86 Zeilen stimmen nach Vereinheitlichung der Zeilenenden mit dem Dateiexport überein. Das direkte Auslesen der Zwischenablage war zuvor erfolglos. |

## Anschlussprüfung

Nach dem Spielneustart die beiden Varianten aus [Block 5](PHASE_3_PROGRESS.md) mit ihren unterschiedlichen Mengen und Schrittabschlüssen vergleichen. Die zurückgesetzte Materialkopie muss ohne Abschlüsse und mit unveränderten Gruppen und Quellen laden. Bei aktuellen erfüllten Zielen muss die Automatikkopie wieder vollständig abgeschlossen sein und ohne Ausnahme bleiben.
