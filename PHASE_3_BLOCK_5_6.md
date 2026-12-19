# Ingame-Abnahme 0.3.0.0 · 19.12.2026 · Blöcke 5 und 6

Nachtrag zur [Testmatrix](PHASE_3_TESTS.md). Stand einschließlich dieses Nachtrags 28 bestätigt, 4 teilweise geprüft, 0 ungeprüft.

| Fall | Ergebnis | Beobachtung |
| --- | --- | --- |
| 6–7 | Bestätigt | Zwischen Revision 9 und 11 wurde die neue Phase in beiden gruppierten Instanzen gespeichert. Die beiden Einträge haben unterschiedliche IDs und dieselbe nicht leere Gruppe. |
| 8 | Bestätigt | In Revision 11 ist der erste neue Schritt auf beiden Seiten vorhanden. Revision 12 enthält auch den zweiten Schritt auf beiden Seiten. Die jeweiligen Paare haben getrennte IDs und gemeinsame Gruppen und Verknüpfungen. |
| 9 | Bestätigt | In Revision 12 gehört die zweite Instanz einer anderen Gruppe an. Die neue Phase blieb in der ersten Instanz. Die gemeinsame Unterphase erhielt weiterhin beidseitig den neuen Schritt. |
| 10 | Bestätigt | In Revision 13 hat die zweite Unterphase keine Gruppe mehr. Der zusätzliche Schritt blieb lokal. Die beiden früheren Schritte behielten ihre Gruppenzuordnungen. |
| 11 | Bestätigt | Revision 14 liegt als Sicherung vor. Revision 15 enthält beide zuvor einseitigen Phasen in beiden Instanzen, den gewählten Bedarf ohne Addition und identische gespeicherte Abschlüsse. Ingame an einer Testkopie geprüft. Nach Abbruch schlug die erneut geöffnete Vorschau für die leere dritte Instanz dieselben vier Phasen vor. Nach Verwerfen des Entwurfs und erneutem Öffnen waren nur die ursprünglichen zwei Instanzen mit je vier Phasen vorhanden. |
| 13 | Teilweise | Der Screenshot nach dem Speicherversuch zeigt beide Überverteilungen gleichzeitig. Nach der Korrektur blieben die alten Meldungen bis zum nächsten Speicherversuch sichtbar. Itemnamen in Projekt- und Vorlageneditor nach Korrektur der Anzeige nachprüfen. |
| 17 und 25 | Teilweise | Unbekannten Bestand ohne Anbieter und ohne Cache von bekanntem Nullbestand unterscheiden. Nur in einer frischen Testumgebung prüfen. |
| 22 | Bestätigt | Bei gemischtem Fortschritt klappte „− Phases“ nur die erledigte Phase ein. Offene Phasen blieben ausgeklappt. |
| 26–28 | Bestätigt | Eigene Vorlage gespeichert, Projekt mit allen Anforderungen erzeugt. Die weiße Referenz wurde nach lokaler Abweichung gelb. |
| 29 | Bestätigt | Vergleich abgebrochen, erneut geöffnet und beide Entscheidungen an getrennten Testprojekten geprüft. Beide Schritte blieben erhalten, der Mengenwert folgte der Auswahl. Lokaler Abschluss erhalten, je eine Migrationssicherung vorhanden. Die Vorschau zeigt nach der Auswahl weiterhin eine Item-ID. |
| 30 | Bestätigt | Abbruch erhielt Schritt- und Phasenabschluss. Nach Bestätigung waren beide offen. Gegenüber der Reset-Sicherung änderten sich nur Fortschritt, Änderungszeit und Revision. Definition, Gruppen und Quellen blieben erhalten. Bei einer zweiten Kopie sank die Anzahl der Ausnahmen von eins auf null. Aktuelle erfüllte Ziele schlossen beide Phasen wieder automatisch ab. |
| 31 | Teilweise | Der Nutzer bestätigte einen vollständigen PC-Neustart vor den Blöcken 5 und 6. Bestehende Projekte waren anschließend verfügbar. Für die späteren Vorlagenupdates und Resets steht der Vergleich beim nächsten regulären Spielstart aus. |
| 32 | Bestätigt | Anzeige und Refresh geprüft. Export ohne erkennbare Klarnamen oder persönliche IDs. SHA-256 aller zum Exportzeitpunkt vorhandenen Projektdateien unverändert. Der Nutzer hat den kopierten Bericht eingefügt. Alle 86 Zeilen stimmen nach Vereinheitlichung der Zeilenenden mit dem Dateiexport überein. Das direkte Auslesen der Zwischenablage war zuvor erfolglos. |

## Nachweis und Restprüfungen

Die bisherigen Ingame-Aufnahmen und gespeicherten Revisionen belegen die Fälle 6–10, die Übernahme in Fall 11 und die Fehlermeldungen in Fall 13. Den Abbruch in Fall 11 und das Umsortieren aus dem Sammelablauf 5–10 haben wir zusätzlich im laufenden Spiel geprüft. Beim Verschieben des dritten Schritts an die erste Position wechselte die Reihenfolge in beiden gruppierten Phasen von 1–2–3 auf 3–1–2. Der Testentwurf wurde verworfen.

Teilweise bestätigt bleiben 13, 17, 25 und 31. Die formale Abnahme steht aus.

## Anschlussprüfung

Nach dem Spielneustart die beiden Varianten aus [Block 5](PHASE_3_PROGRESS.md) mit ihren unterschiedlichen Mengen und Schrittabschlüssen vergleichen. Die zurückgesetzte Materialkopie muss ohne Abschlüsse und mit unveränderten Gruppen und Quellen laden. Bei aktuellen erfüllten Zielen muss die Automatikkopie wieder vollständig abgeschlossen sein und ohne Ausnahme bleiben.
