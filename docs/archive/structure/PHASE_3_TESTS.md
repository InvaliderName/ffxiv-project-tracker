# Ingame-Abnahme 0.3.0.0

Erststart am 17.12.2026 per Screenshot bestätigt. Vier Haupttabs und leerer Projektbereich sichtbar. Lesender SHA-256-Vergleich aller 24 Dateien im bisherigen Projektordner und 8 Dateien im Vorlagenordner mit der Sicherung ergab 32 Übereinstimmungen. Die bisherige Itemauswahl ist gespeichert und der letzte Inventarstand stammt aus der Zeit vor dem Erststart. Diagnostics in 0.3.0.0 bestätigt Cached. Onyx stimmt mit dem gespeicherten Stand überein. 3 NQ und 7 HQ beim Retainer sowie 2 HQ in der FC-Truhe ergeben 12 insgesamt.

**20.12.2026 · 29 bestätigt, 3 teilweise geprüft (13, 17, 25), 0 ungeprüft.** [Nachweise einschließlich Neustart](PHASE_3_BLOCK_5_6.md) · [Abschlussbericht](PHASE_3_ABSCHLUSS.md) Mit Testdaten arbeiten. Vor dem Update ausgewähltes Item und Cache-Zeit notieren. Nach dem Update die Sicherung, unveränderte Konfiguration und den leeren Projektbereich prüfen. Zum Vergleich zwei unterschiedliche Instanznamen wählen.

| Szenarien | Ablauf | Soll |
|---|---|---|
| 1–4 | Freies Projekt anlegen, Instanz mit 120 Einheiten und Step für 100 anlegen, abschließen, duplizieren, umbenennen und nur Kopie ändern | Kopie startet offen. Original bleibt erhalten. Ohne Vorlage fehlt die Referenz. |
| 5–10 | Zwei unterschiedliche Instanzen gruppieren. Phase und darin Step ergänzen, sortieren, Gruppe wechseln, dann lösen | Bestehende Inhalte bleiben. Neue Kinder sind jeweils gekoppelt. Nach dem Lösen sind Änderungen der gelösten Ebene lokal. |
| 11 | Strukturen mit je eigener Phase und gleicher Phase mit unterschiedlichen Mengen fusionieren. Erst abbrechen, dann Wert wählen und speichern | Abbruch ändert nichts. Vereinigung ohne Addition, kompatibler Fortschritt und Sicherung vorhanden. |
| 12–13 | Bedarf von 120 auf 90 reduzieren, ungültigen Entwurf speichern, anschließend auf 120 korrigieren | 10 zu viel, roter Hinweis, Fehler gesammelt, nach Korrektur 20 direkt und 100 im Step. |
| 14–16 | Auto oben aktivieren, bekanntes Mount und Jobziel in neuen Step setzen. Material und manuelle Aufgabe ergänzen. Ziel offen halten, freigeben, wieder öffnen | Vererbung sichtbar. Nur aktuelle unterstützte Ziele schließen automatisch. Verbrauch bleibt manuell. |
| 17 | Materials nach Missing sortieren. Name mit Amount > 0 und Missing > 0 kombinieren, Filter zurücksetzen | Teilbestände und Fehlmengen stimmen. Unbekannt zählt nicht als null. |
| 18–23 | Ordner anlegen, Einträge bewegen, Ordner löschen. Navigation wechseln, zwei Projekte abkoppeln, Fokus, Schließen und Wiederherstellung testen. Baum, Balken, Icons ändern | Ein Fenster je Projekt. Platzierung und optionale Zustände bleiben erhalten. Lange Namen und Tooltips auch bei kleiner Breite prüfen. |
| 24–25 | Quellen umschalten, FC-Truhe einbeziehen, Allagan Tools deaktivieren und aktivieren | Current und Cached unterscheidbar. Ohne Cache nur in einer unbenutzten Umgebung testen. Keine Produktivdateien löschen. |
| 26–29 | Als Vorlage speichern, neues Projekt erzeugen. Menge lokal und in Vorlage verschieden ändern. Unabhängige Steps ergänzen. Vergleich abbrechen und mit beiden Entscheidungen an zwei Kopien testen | Referenz gelb bei Differenz. Beide Steps bleiben. Nur gewählte Menge gilt. Sicherung vorhanden. |
| 30–31 | Reset abbrechen, bestätigen und neu laden. Spiel bei Gelegenheit neu starten | Definition, Gruppierung und Quellen erhalten. Fortschritt und Ausnahmen zurückgesetzt. Aktuelle Ziele können erneut schließen. |
| 32 | Bericht aktualisieren, kopieren und exportieren | Identischer Inhalt, keine Klarnamen oder persönlichen IDs, keine Fortschrittsänderung. |

## Einzelprotokoll

- [x] 1. Erstellung eines einfachen Projekts ohne Preset. Fall 1 bestätigt. Das gespeicherte aktive Projekt hat eine benannte Instanz, eine offene Phase ohne Steps und keine Vorlagenbindung. Persönliche Quellen sind aktiv, die FC-Truhe ist ausgeschlossen. Progress zeigt Current und 10 von 120 Onyx Any (8 %).
- [x] 2. Erstellung eines Projekts mit mehreren unabhängigen Instanzen.
- [x] 3. Duplizierung einer Instanz. Revision 7 enthält zwei ausgewählte Instanzen mit eigenen Step-IDs. Im Original bleibt ein Step abgeschlossen, die umbenannte Kopie startet offen. Progress rechnet die 12 Onyx nur im Original an. Aus 20 und 120 Restbedarf ergeben sich 140 insgesamt und 128 fehlende Onyx. Der Nutzer bestätigt in Materials für beide Instanzen zusammen 140 Required, 12 Amount und 128 Missing.
- [x] 4. Unterschiedliche Phasen und Steps innerhalb verschiedener Instanzen. Fall 4 bestätigt. Im Entwurf bleibt das Original gelb bei 100/120. Nur die Kopie zeigt mit zwei Steps zu 100 und 50 Onyx grün 150/150 (FullyAllocated). Vor dem Speichern enthält Revision 7 weiterhin zweimal 120 mit je einem Step. Progress und Revision 8 bestätigen nach dem Speichern im Original 120 mit einem abgeschlossenen Step zu 100 und in der Kopie 150 mit zwei offenen Steps zu 100 und 50.
- [x] 5. Nachträgliche Gruppierung ohne Strukturangleichung. Revision 9 bestätigt eine gemeinsame Gruppe für beide Instanzen. Bestehende Phasen und Steps bleiben ungruppiert. Die Bedarfe von 120 und 150 Onyx bleiben erhalten. Nur der Step im Original ist abgeschlossen.
- [x] 6. Synchronisiertes Hinzufügen einer Phase. Im Entwurf in beiden Instanzen sichtbar. In beiden Instanzen gespeichert.
- [x] 7. Automatische Gruppierung neu erstellter Phasen. Gruppensymbol bei beiden neuen Phasen sichtbar. Gemeinsame Gruppe und getrennte IDs nach dem Speichern bestätigt.
- [x] 8. Synchronisiertes Hinzufügen eines Steps.
- [x] 9. Verschieben zwischen Synchronisierungsgruppen.
- [x] 10. Aufheben einer Gruppierung.
- [x] 11. Optionale Strukturfusion.
- [x] 12. Materialzuordnung und Live-Validierung. Fall 12 bestätigt. Im ungespeicherten Entwurf zeigt der Editor für Onyx Any 100/120 und PartiallyAllocated in Gelb. 20 bleiben unverteilt. Die Projektdatei enthält weiterhin 120 und keinen Step. Bei 100/90 erscheint Overallocated in Rot. Der Speicherversuch meldet 10 Überschuss und lässt den Entwurf offen. Die Projektdatei bleibt bei Revision 2 mit Bedarf 120 ohne Step. Die Meldung nennt nur die Item-ID. Nach Korrektur auf 120 enthält Revision 3 einen Step mit 100 Onyx. Progress zeigt 12/20 direkt und 0/100 im Step. Die 12 vorhandenen Onyx zählen einmal. Nach manuellem Abschluss des Steps zeigt Progress 100 Onyx als erledigt. Die Phase bleibt bei „1 / 1 Open“, weil 20 Onyx direkt zur Phase gehören. 12/20 ergeben rechnerisch 8 fehlende Onyx. Revision 6 bestätigt genau den abgeschlossenen Step und die offene Phase.
- [ ] 13. Ungültiger Entwurf und Fehleranzeige beim Speichern. Teilweise bestätigt. Ablehnung, Erhalt des Entwurfs und Speichern nach Korrektur bestätigt. Zwei Fehler gleichzeitig sichtbar. Nach Korrektur blieben beide bis zum nächsten Speicherversuch stehen. Nach der Nachbesserung im Projekt- und Preset-Editor „Onyx (Any)“ als Itembezeichnung prüfen.
- [x] 14. Am 18.12.2026 ingame bestätigt. Projektweite Automatik wurde bis zu den neuen Zielen vererbt. Company Chocobo und Reaper 100/100 schlossen den Step automatisch ab.
- [x] 15. Manuelle Aufgabe und Verbrauch blieben trotz erfülltem Mount-Ziel und Onyx 1/1 offen. Nach manueller Bestätigung wechselte die Phase von 1/3 auf 3/3.
- [x] 16. Nach Freigabe des Steps blockierte das gesperrte Ziel weiterhin den Abschluss. „Use definition“ stellte die Automatik wieder her. Nach erneutem Öffnen blieb der Step auch nach „Refresh goals“ offen.
- [ ] 17. Materials zeigt für Onyx Any 120 Required, 10 Amount, 110 Missing und 8 %. Die Werte stimmen mit Progress überein. Nach Step-Abschluss bestätigt der Nutzer in Materials für Onyx Any 20 Required, 12 Amount und 8 Missing. Auch nach der Duplizierung stimmt die Summe mit Progress überein. Am 19.12.2026 in „Filtertest 17“ mit Current bestätigt. Missing sortiert in beiden Richtungen korrekt. Amount > 0, Missing > 0 und Name enthält „onyx“ reduzieren die fünf Zeilen auf vier, drei und schließlich zwei. Reset filters stellt alle fünf wieder her. Offen bleibt nur die Abgrenzung unbekannter Bestände von null in einer Umgebung ohne Cache (Fall 25).
- [x] 18. Wechsel zwischen integrierter und separater Navigation. Horizontale Projektleiste durch separates vertikales Fenster ersetzt. Nach Schließen über Open navigation wieder verfügbar. Rückwechsel mit allen vier Projekten bestätigt.
- [x] 19. Ordnerverwaltung. Zwei Testordner angelegt, Filtertest 17 verschoben, Ordner umbenannt und per Down umsortiert. Beide Ordner entfernt. Das Projekt bleibt mit fünf Materialien erhalten. Langer Ordnername in schmaler Navigation abgeschnitten, siehe [KNOWN_ISSUES-0.3.9.1.md](../history/KNOWN_ISSUES-0.3.9.1.md).
- [x] 20. Temporäre und permanente Projektfenster. Filtertest 17 und Materialtest gleichzeitig abgekoppelt. Erneute Auswahl holt das verdeckte Fenster nach vorn. Schließen lässt die Hauptansicht leer, erneute Auswahl öffnet das Projekt dort. Im permanenten Modus öffnet die Auswahl eigene Fenster ohne sichtbare Duplikate. Beide und die Navigation bleiben nach Schließen des Hauptfensters offen.
- [x] 21. Fensterwiederherstellung. Mit Restore project windows on startup Project Tracker über Dalamud deaktiviert und reaktiviert. Beide Projekte und die Navigation erschienen automatisch an ihren vorherigen Positionen. Das verkleinerte Fenster blieb klein. Kein Neustart des Spiels.
- [x] 22. Ein- und Ausklappverhalten. Alle Äste geschlossen, erste Instanz einzeln geöffnet und Zustand nach erneuter Auswahl bestätigt. ++ öffnet wieder alle. − Steps klappt Herstellung und Sichtprüfung ein, Nachbearbeitung bleibt offen. Mit Remember blieb nach Plugin-Reload Produktion geschlossen und Produktion 2 offen. − Phases klappte im Nachtest nur die erledigte Phase ein.
- [x] 23. Appearance- und Icon-Einstellungen. Gradient und Solid verglichen. Materials ohne Icons bei weiterhin sichtbaren Progress-Icons. Globales Abschalten entfernt die Icons in beiden Projektfenstern. Onyx-Tooltip im schmalen Fenster lesbar (Allocated 100 · Available 12). Nach Rückstellung wieder fünf Materialicons.
- [x] 24. Fall 24 bestätigt. Nach Aktivierung der FC-Truhe ist die zusätzliche Quelle im Projekt gespeichert. Bei 120 Onyx Any steigt Amount von 10 auf 12, Missing fällt von 110 auf 108. Der Bestand deckt 10 % des Bedarfs. Kein Fortschritt wurde gebucht.
- [ ] 25. Nach Aktivierung von Allagan Tools wechselte Diagnostics laut Nutzer ohne manuelle Aktualisierung von Cached zu Current. Der Cache enthält einen neueren Abruf mit unverändert 3 NQ und 9 HQ Onyx, davon 2 HQ in der FC-Truhe. Current im Projekt bestätigt. Am 19.12.2026 wechselte „Filtertest 17“ in Materials automatisch von Current (grün) zu Cached (gelb) und zurück. Alle fünf Bestände und Fehlmengen blieben gleich. Offen bleibt der Test ohne Anbieter und ohne Cache in einer unbenutzten Umgebung (auch Fall 17).
- [x] 26. Save as Preset.
- [x] 27. Projekterstellung aus einem Preset.
- [x] 28. Gelbe Preset-Referenz bei struktureller Abweichung.
- [x] 29. Preset-Synchronisierung und Konfliktauflösung.
- [x] 30. Reset Project.
- [x] 31. Persistenz nach Neustart.
- [x] 32. Diagnostics-Anzeige, Clipboard und Dateiexport.

## Fensterfokus · ergänzende Prüfung offen

Hauptfenster, beide Editoren, Einstellungen, Pop-outs und Dialoge jeweils bei überlappenden Fenstern öffnen und erneut aufrufen. Das angeforderte Fenster soll vorne liegen und direkt Eingaben annehmen. Danach zu einem anderen Fenster wechseln und prüfen, dass das vorige den Fokus nicht zurückholt. Beim Project Editor wurde ein Öffnen im Hintergrund gemeldet.
