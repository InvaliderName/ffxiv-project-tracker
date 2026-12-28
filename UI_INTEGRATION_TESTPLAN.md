# UI-Integration 0.3.5.0 bis 0.3.5.2 · abgeschlossen

Am 28.12.2026 nutzerseitig geprüft und als kombinierte Abnahme abgeschlossen. Gestaltung freigegeben. Die Zuordnung beschreibt die Abdeckung durch Arbeitsabläufe. Aus ihr lässt sich kein Einzelbeleg für alle 229 Matrixeinträge oder Sonderbedingungen ableiten. Keine Restaufgaben aus diesem Plan.

Arbeitsablauf | Historische Zuordnung | Ergebnis
---|---|---
Grundfunktionen | UI-01 | Bestanden
1 · Projekt- und Presetverwaltung | UI-02 bis UI-04, UI-10, UI-11, UI-INT-01 | Bestanden
2 · Materialien und Fortschritt | UI-07 bis UI-09, UI-12 | Abgeschlossen. Materialsuche findet passende Treffer für `* of Fending` nicht.
3 · Synchronisierung und Vorlagen | UI-13, UI-14 | Abgeschlossen. Unterdialog kann hinter dem Editor bleiben und erhält den Fokus nicht zuverlässig.
4 · Oberfläche | UI-05, UI-05a, UI-06, UI-07a, Dialogbedienung aus UI-10/12/17 | Abgeschlossen. Escape öffnet bei fehlendem Unterdialogfokus das FFXIV-Systemmenü.
5 · Einstellungen und Fenster | UI-15 bis UI-17 | Bestanden

Die drei Befunde sind im [Hotfix](UI_INTEGRATION_HOTFIX_TESTPLAN.md) nutzerseitig bestätigt und abgeschlossen. Ursprüngliche Schritte und damalige Ergebnisse folgen ausschließlich als historische Referenz. Automatisierte Ergebnisse siehe [Fortschritt](UI_INTEGRATION_PROGRESS.md).

## Vorbereitung

Vor dem Update wenn möglich UI-17 vorbereiten. In Dalamud über den vorhandenen Kanal aktualisieren. Nur eigens angelegte Testdaten verwenden. Keine echten Projekte oder Vorlagen als Testobjekte. Je Test mit unverändertem Ausgangsstand und ohne offenen Dialog beginnen. Bei temporären Änderungen abbrechen, gespeicherte Änderungen nur an zusätzlichen Kopien. Zwischen Blöcken Ergebnisse sichern.

- V unter Vorlagen über + Vorlage als „UI Probe“ anlegen. Über Punkte an der Instanz eine Phase „Metall“ mit langer Beschreibung, einen Step „Zuschnitt“ mit Notiz, einen ohne Notiz und eine leere zweite Phase ergänzen. In Metall per + Item 120 Silver Ingots beliebiger Qualität hinzufügen. Dem Zuschnitt über Phasenitems 100 davon geben. Anderes Item HQ, ein nicht freigeschaltetes Reittier und ein Jobziel über die jeweiligen Menüs an einem weiteren Step ergänzen. Speichern.
- P aus V erzeugen, aktiv und offen, Automatik aus. Für Vollverteilung auf einer Kopie Stepmenge auf 120 ändern. Bestandswerte vor dem Vergleich notieren. Für unbekannte Werte nur tatsächlich fehlende Daten benutzen.
- G separat anlegen. Zwei Instanzen mit gleichnamigen Phasen, Bedarf desselben Items 120 bzw. 150 und unterschiedlichen Steps mit insgesamt 150. Im Editor über Frei bzw. G-Nummer eine gemeinsame Phasengruppe und eine zweite Testgruppe anlegen. Für individuelle Ausnahmen vor dem erneuten Teilen gleiche Itemqualität auf anderer Seite individuell halten.
- L als eigenes Großprojekt über Instanzduplikate mit je acht Phasen und sieben Steps auf zehn Instanzen erweitern. Sehr lange Namen und Notizen verwenden. Alternativ vorhandene synthetische Teststruktur. Vergleich mit ImGuiLab a8fd5ac bei gleicher Fenstergröße, Skalierung und Aufklappung, ohne Änderungen an produktiven Daten.

### UI-01 · Start und Sprache (F001–F008)

- Ausgangslage und Abhängigkeiten – Angemeldet, Lab zum Vergleich optional
- Durchführung – /ptracker und Pluginmenü verwenden. Alle vier Tabs öffnen. DE und EN bei verfügbarem Client vergleichen, vorhandenen Hinweis schließen.
- Soll – Nur nativer Fenstertitel trägt den Produktnamen. Aktiver Tab unterstrichen, Texte lokalisiert, Spielnamen und Freitexte unverändert.
- Rückkehr – Sprache zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-02 · Navigation (F009–F019)

- Ausgangslage und Abhängigkeiten – Leere Testumgebung oder freie Testnamen
- Durchführung – Je Liste zwei Ordner anlegen, umbenennen und nach oben und unten schieben. Leeres Projekt und eines aus V anlegen. Einträge per Rechtsklick einsortieren, wählen und lösen. Belegten Testordner entfernen, Projekt im Pop-out erneut wählen.
- Soll – Einträge bleiben erreichbar, bestehendes Fenster erhält Fokus.
- Rückkehr – Testordner entfernen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-03 · Projektaktionen (F020–F027)

- Ausgangslage und Abhängigkeiten – Kopie von P mit einem Haken
- Durchführung – Rechtsklick auf Titel und Eintrag. Umbenennen, duplizieren, als Vorlage sichern. Inaktiv, archiviert und wieder aktiv setzen. Reset erst abbrechen, dann bestätigen. Testkopie löschen.
- Soll – Archiv schützt Bearbeitung. Reset betrifft die Kopie. Original bleibt gleich.
- Rückkehr – Zusatzvorlage entfernen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-04 · Vorlagen (F028–F037)

- Ausgangslage und Abhängigkeiten – V unter Eigene
- Durchführung – Built-in öffnen, zurück. V wählen, Vorschau aufklappen. Duplizieren und Kopie speichern, umbenennen, bearbeiten, daraus Projekt erzeugen, Kopie löschen.
- Soll – Leerer Built-in-Bereich. Vorschau ohne Projektbuchungen. Projekt bleibt erhalten.
- Rückkehr – Nur Zusatzprojekt entfernen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-05 · Projektkopf (F038–F052)

- Ausgangslage und Abhängigkeiten – P verknüpft, zusätzlich leeres Projekt und Projekt aus UI-04 vor Bereinigung
- Durchführung – Titel überfahren, Einstellungen und Bearbeiten öffnen und abbrechen. Auslagern. Verknüpfung vor und nach Änderung an Testvorlage anklicken. Bestandsstatus überfahren und anklicken. Mit und ohne erreichbares Allagan Tools bei vorhandener Testumgebung vergleichen.
- Soll – Gesamtphasen, Status und Vorlagenfarbe passen. Vergleich nur mit vorhandener Vorlage, kein Link ohne Bindung. Verbindung und Abrufzeit nachvollziehbar. Cache nur bei vorhandenem Snapshot, ohne Daten unbekannt.
- Rückkehr – Pop-out schließen, Quellen zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-06 · Layouts (F053–F067)

- Ausgangslage und Abhängigkeiten – P und L, UI-15 für Layoutwechsel
- Durchführung – Alle drei Layouts bei Mindestgröße, ca. 1000 und 1500 logischen Pixeln vergleichen. Hybrid wechseln, Trenner ziehen und doppelklicken. Suche und Ansicht komplett öffnen und schließen, erledigte Steps und Phasen getrennt schließen, Ziele aktualisieren. Bis zum letzten Step scrollen.
- Soll – Lab-Abstände, markierte Instanz, schmaler Streifen und feste Sections-Spalten ab 880 Inhaltsbreite. Keine Sprünge bei Haken. Suche leeren stellt Baum wieder her. Keine Gruppen im Fortschritt.
- Rückkehr – Suche leeren, Layout zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-07 · Zeilen (F068–F079)

- Ausgangslage und Abhängigkeiten – P aktiv mit offenen Zielen, Notizen und leerer Phase
- Durchführung – Zu- und aufklappen, lange Namen und Notizen überfahren. Step mit unerfülltem Ziel anklicken, abbrechen und erneut bestätigen. Phase schließen und wieder öffnen. Bei vorhandener Sperre das Ausrufezeichen betätigen.
- Soll – Notiz auch geschlossen, Volltext nach kurzer Pause, keine Zusatzzeile. Checkbox separat vom Pfeil. Binärstatus und Teilstände stimmen. Freigabe nur bei Sperre.
- Rückkehr – Testfortschritt zurücksetzen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-08 · Anforderungen (F080–F091)

- Ausgangslage und Abhängigkeiten – P mit 120/100, Zielmesswerte verfügbar
- Durchführung – Phase und Step aufklappen. Mengen und Tooltip prüfen. Bei vollständig zugewiesener Variante kontrollieren. Auf Mount und Jobziel rechtsklicken und nacheinander bestätigen, offen halten, Definition verwenden.
- Soll – 20 oberhalb der Steps und 100 im Step. Bei 120 im Step entfällt freie Zeile. Qualität, Icon nach Einstellung und Quelle korrekt. Messwert bleibt von manueller Regel getrennt.
- Rückkehr – Definition wiederherstellen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-09 · Materialliste (F092–F107)

- Ausgangslage und Abhängigkeiten – P mit mehreren Items, bekannte und wenn verfügbar unbekannte Quelle
- Durchführung – Materialien öffnen, suchen, vier Kriterien in beide Richtungen sortieren. Im Filter Bedarf, Bestand und Fehlmenge einzeln und kombiniert mit 0 und X prüfen. Spalten verstellen, Balken überfahren, zurücksetzen.
- Soll – Bei offenem P 120 gesamt. Rest, Fehlmenge und Prozent passend. Unbekannt getrennt von Null. Hinweis mit Überschuss und Aufteilung. Zurücksetzen leert Filter und Suche.
- Rückkehr – Spalten zurücksetzen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-10 · Entwurfsschutz (F108–F124)

- Ausgangslage und Abhängigkeiten – P und V jeweils separat
- Durchführung – Edit, Metadaten und Automatik ändern. Bei P Quellen auf Entwurf anwenden. X, Abbrechen und Escape ohne aktives Eingabefeld testen. Jeweils weiterarbeiten, verwerfen und auf Kopie speichern. Mit Stepmenge 121 bei Soll 120 erneut speichern. Während Entwurf offen ist zweiten Editor anfordern, falls zugänglich.
- Soll – Ungültig bleibt im Entwurf. Kein stiller Verlust. Unverändert keine Nachfrage. Bei Struktur- oder Materialdifferenz im bestehenden Projekt Sicherungsfrage überprüfen. Versionskonflikt nur bei tatsächlich vorliegender abweichender Revision prüfen, keine Dateien manipulieren.
- Rückkehr – Ungültiges verwerfen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-11 · Struktur (F125–F139)

- Ausgangslage und Abhängigkeiten – P und V im Editor
- Durchführung – Instanz hinzufügen. Über Punkte und Rechtsklick Phase, Step anlegen, Namen und Notiz ändern. Duplizieren, hoch und runter, innerhalb Eltern ziehen, entfernen. Automatik vererben und manuelle Aufgabe schalten. Nach Step und Gruppe suchen.
- Soll – Aktionen treffen richtige Ebene, Notizen inline, Reihenfolge und Treffer korrekt. Keine doppelte Nummerierung.
- Rückkehr – Entwurf verwerfen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-12 · Picker (F140–F161)

- Ausgangslage und Abhängigkeiten – P im Editor
- Durchführung – Phase und Step über Punkte öffnen. Item über ID, Stern und Namen suchen. Phasenliste und alle Items, mehrere Mengen, alle setzen und je Item Step auf Phase testen. Scrollen und erneut öffnen. Phasenbedarf bearbeiten, Menge ändern, Qualität, Beschaffung und Notizen öffnen. Escape nach Änderung. Ziele suchen, hinzufügen, bearbeiten, Automatik und Entfernen prüfen.
- Soll – Frische Auswahl oben. Kein unnötiger Scrollbalken. Escape verwirft Unterdialog, Editor bleibt. Verteilung und Validierung sichtbar. Zieltyp und Stufe korrekt.
- Rückkehr – Entwurf verwerfen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-13 · Gruppen (F162–F181)

- Ausgangslage und Abhängigkeiten – G, beide Gruppenmodi nacheinander
- Durchführung – Badge und Gruppen öffnen. Gruppe erstellen, weitere Mitglieder zuweisen. Wechsel abbrechen und bestätigen. Nach Name, Pfad, Nummer suchen, freie Mitglieder und Mitglieder öffnen. Anforderungen individuell und gemeinsam anlegen, entkoppeln, erneut teilen, bei Konflikt nur kompatible übernehmen. Gruppe lösen und löschen. Sidebar ziehen und schließen.
- Soll – Badges nur im Editor. Schmaler Fallback als Popover. Individuelle Ausnahmen und Strukturen bleiben erhalten, keine Direktwahl.
- Rückkehr – Verwerfen, Modus zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-14 · Vergleich (F182–F195)

- Ausgangslage und Abhängigkeiten – G sowie zweite Kopie von V mit verknüpftem Projekt
- Durchführung – Zwei unterschiedliche Phasen gruppieren, Gruppe in Liste wählen, Merge öffnen, Mitglieder und beide Mengen prüfen, abbrechen, erneut auf Entwurf anwenden. Lokales Projekt und Vorlage am selben Namen unterschiedlich ändern. Vorlagenlink öffnen, lokale Änderungen, Basis und Fortschrittsfolgen prüfen, beide Konfliktoptionen wählen. Abbrechen, erneut auf Testkopie bestätigen. Bei gleicher Version mit lokaler Abweichung Ersetzung prüfen.
- Soll – Unterschiede verständlich. Überverteilung blockiert ungültige Auswahl. Abbruch unverändert. Sicherung vor produktiver Übernahme gemäß Vergleich.
- Rückkehr – Zusatzkopien löschen
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-15 · Einstellungen (F196–F209)

- Ausgangslage und Abhängigkeiten – Ausgangswerte festhalten
- Durchführung – Layout, Dichte, Linkmodus, Balkenstil und Merken umstellen. Separate Navigation aktivieren und öffnen, immer auslagern und Wiederherstellung schrittweise aktivieren. Icons global und einzeln schalten. Plugin neu laden.
- Soll – Abhängige Optionen deaktiviert und erklärt. Aktive Werte bleiben erhalten, Pop-outs gemäß Optionen. Schrift lesbar.
- Rückkehr – Ausgangswerte zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-16 · Diagnose (F210–F216)

- Ausgangslage und Abhängigkeiten – Testcharakter, optional Bestand
- Durchführung – Aktualisieren, kopieren und in privaten Texteditor einfügen. Datei nur bei freiem oder gesichertem diagnostics.txt schreiben. Inventar aufklappen, abrufen, Item suchen und wählen.
- Soll – Bericht, Dateimeldung und Quellen passen zum Status. Kein ungefragtes Teilen.
- Rückkehr – Testausgabe schließen, gesicherte Datei zurück
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

### UI-17 · Fenster und Update (F217–F229)

- Ausgangslage und Abhängigkeiten – Vor Update 0.3.4.0 Teststände, Ordner, Fortschritt, Quellen, Gruppen, individuelle Zeilen und Positionen festhalten, falls noch verfügbar
- Durchführung – Nach Update vergleichen. Zwei Pop-outs und unterschiedliche Dialoge verstellen, Eingabefokus, Enter im Namensdialog, Escape im Kind, Scrollen bei zwei Skalierungen und nach Neuladen prüfen. Bei zweitem Monitor extern öffnen und schließen. Bei verfügbarem Testcharakter wechseln. Fehlerhinweise nur bei real auftretendem Ladeproblem prüfen.
- Soll – Geometrie je Identität, Fokus zurück, keine verschluckten Eingaben im Spiel. Keine fremden Charakterdaten, unveränderte gespeicherte Stände. Bei Mausbegrenzung WM-26 berücksichtigen.
- Rückkehr – Fenster und Skalierung zurück, keine Monitorabschaltung
- Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle

## Nachtest 0.3.5.1 · nur betroffene Ansichten

Nutzerbefund 0.3.5.0 per Screenshot zu UI-05 und UI-07. Aktionsflächen wirken zu hoch, Balken bei 9/9 kurz und bei 12/12 ausgeblendet. Keine vollständige Abnahme daraus abgeleitet.

- UI-05a · Aktives verknüpftes Testprojekt P in Hybrid, kompakt, ca. 1070 Pixel Fensterbreite. Pop-out, Einstellungen und Bearbeiten mit Ziele aktualisieren vergleichen, einzeln öffnen und abbrechen. Bestandsstatus überfahren und anklicken. Auch schmal und mit anderer Dichte prüfen. Gleiche Höhe, seitlicher Innenabstand, Inventarstatus links am Fortschritt, Tooltip und Abruf erhalten. Fenster und Dichte zurückstellen. Im Block 4 abgeschlossen.
- UI-07a · Testprojekt mit zwei Phasen zu 9 und 12 Steps, idealerweise beide vollständig erledigt. Instanzleiste so ziehen, dass der Detailbereich ca. 570 logische Pixel breit ist. Breite und Layout wechseln, Material und numerisches Ziel aufklappen. Gleich lange Balken bei normalen Zählern, vollständige Werte und bei Platzmangel Zahlenvorrang erwarten. Breite und Layout zurückstellen. Im Block 4 abgeschlossen.

## UI-INT-01 · Nachtest 0.3.5.2 zu UI-10, F108 und F109

Nutzerseitig geprüft am 28.12.2026 auf 0.3.5.1. Gestaltung freigegeben. Projekteditor funktional fehlgeschlagen. Bei gedrückter linker Maustaste erschienen Name und Beschreibung, beim Loslassen verschwanden sie. Vorlageneditor nach Codeprüfung ebenfalls betroffen, dort keine gemeldete Reproduktion.

Voraussetzung ist ein vorhandenes bearbeitbares Testprojekt und eine eigene Testvorlage, jeweils mit Namen. Nur Testkopien verwenden. Originalwerte notieren. Ohne offenen Dialog beginnen.

1. Beide Editoren nacheinander breit mit Aktionen in der Titelkarte öffnen. Edit normal anklicken und loslassen. Name und Beschreibung müssen geöffnet bleiben. Ohne Änderungen abbrechen und mit länger gehaltenem Klick wiederholen.
2. Beide Felder ändern, Fokus wechseln, Titel und Edit erneut anklicken. Die Eingaben bleiben im Entwurf. Abbrechen wählen, in der Rückfrage weiterbearbeiten und anschließend über X ausdrücklich verwerfen. Nach erneutem Öffnen gelten die Originalwerte.
3. Über den Titel öffnen, einen gültigen Namen eingeben, speichern und erneut öffnen. Die gespeicherten Werte müssen vorhanden sein. Schmal mit Aktionen unter dem Titel erneut testen, sofern die Fenstergröße es erlaubt.
4. Über Punkte und Umbenennen einen Instanz-, Phasen- und Stepdialog öffnen und abbrechen. Die Namen bleiben unverändert. Geänderte Testnamen und Beschreibungen zurücksetzen und ursprüngliche Fenstergröße herstellen.

0.3.5.2 · Abgeschlossen im zugeordneten Arbeitsablauf, siehe Ergebnistabelle. Die Zustandsprüfungen im Build ersetzen keine Eingabeprüfung im Spiel.
