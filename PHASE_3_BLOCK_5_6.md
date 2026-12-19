# Ingame-Abnahme 0.3.0.0 · 19.12.2026 · Blöcke 5 und 6

Nachtrag zur [Testmatrix](PHASE_3_TESTS.md). Stand einschließlich dieses Nachtrags 29 bestätigt, 3 teilweise geprüft, 0 ungeprüft.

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
| 31 | Bestätigt | Nach vollständigem Spielneustart am 20.12.2026 stimmen beide Vorlagenvarianten und die zurückgesetzten Kopien mit den zuvor geprüften Projektständen überein. |
| 32 | Bestätigt | Anzeige und Refresh geprüft. Export ohne erkennbare Klarnamen oder persönliche IDs. SHA-256 aller zum Exportzeitpunkt vorhandenen Projektdateien unverändert. Der Nutzer hat den kopierten Bericht eingefügt. Alle 86 Zeilen stimmen nach Vereinheitlichung der Zeilenenden mit dem Dateiexport überein. Das direkte Auslesen der Zwischenablage war zuvor erfolglos. |

## Nachweis und Restprüfungen

Die bisherigen Ingame-Aufnahmen und gespeicherten Revisionen belegen die Fälle 6–10, die Übernahme in Fall 11 und die Fehlermeldungen in Fall 13. Den Abbruch in Fall 11 und das Umsortieren aus dem Sammelablauf 5–10 haben wir zusätzlich im laufenden Spiel geprüft. Beim Verschieben des dritten Schritts an die erste Position wechselte die Reihenfolge in beiden gruppierten Phasen von 1–2–3 auf 3–1–2. Der Testentwurf wurde verworfen.

Teilweise bestätigt bleiben 13, 17 und 25. Die formale Abnahme steht aus.

## Anschlussprüfung im Spiel · 20.12.2026

Nach dem Neustart waren alle acht Projekte sichtbar. Die aktualisierte Diagnose zeigte eine Vorlage, aktuelle Inventardaten und keine Lade- oder Anbieterwarnung.

- Beide Varianten aus [Block 5](PHASE_3_PROGRESS.md) blieben mit Version 2 verknüpft. Revision 4 hatte 120 Onyx Bedarf und 1/2 Schritte erledigt, Revision 2 hatte 150 Onyx Bedarf und 0/2 Schritte erledigt.
- Die Materialkopie behielt zwei Instanzen, acht offene Phasen, zehn Gruppen und sechs Quellen. Kein Schritt war abgeschlossen. Von 300 Onyx waren 14 aus dem Bestand angerechnet und 286 fehlten. Im Original blieben zusätzlich 100 aus Abschlüssen angerechnet, dort fehlten 186.
- Die Automatikkopie (Revision 5) zeigte 2/2 abgeschlossene Phasen und keine Ausnahme. Das Reittier und alle drei Jobstufenziele waren aktuell und automatisch erfüllt.

## Ergänzende Prüfungen im separaten Prozess · 19.12.2026

Alle 245 bestehenden Prüfungen bestanden. Zusätzlich wurden die folgenden Fälle mit ProjectTracker.Core in einem neuen .NET-Prozess geprüft. Die Projektdateien wurden nur gelesen. Für Inventardaten kam ein temporärer Testcache zum Einsatz.

| Fall | Ergebnis |
| --- | --- |
| 13 | Bei zweimal 150 zugewiesenen Einheiten und je 120 Bedarf lieferte die Validierung zwei Meldungen mit Item-ID. Bei je 150 Bedarf lieferte die erneute Prüfung keine Fehler. Die vorherige Meldungsliste blieb bestehen. Die Anzeige im gemeinsamen Editor nach einer Korrektur der Software erneut prüfen. |
| 17 und 25 | Ohne Anbieter und Cache blieben Menge und Fehlmenge aller fünf Positionen unbekannt. Nullfilter und kombinierter Positivfilter ergaben keine Treffer. Bei bekanntem Bestand nur eines projektfremden Items fand der Nullfilter alle fünf Positionen. Mit 12 von 100 ergab der kombinierte Filter einen Treffer mit 88 fehlenden Einheiten. Nach Trennung und erneutem Laden blieb der Bestand im Cache erhalten. Die Ingame-Anzeige ohne Cache bleibt separat offen. |
| 31 | Acht Projekte über den regulären Projektleser geladen. Beide Vorlagenvarianten auf Version 2 mit 120 bzw. 150 Bedarf und einem bzw. keinem Schrittabschluss. Materialkopie ohne Abschlüsse, acht Phasen, zehn Gruppen, sechs Quellen, Bedarf 300. Automatikkopie mit zwei geschlossenen Phasen und ohne Ausnahme. Der Vergleich im Spiel folgte am 20.12.2026. |

Die Zusatzprüfungen bestätigen die Kernlogik. Für Fall 31 zählt die anschließende Prüfung im Spiel.
