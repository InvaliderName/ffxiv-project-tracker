# UI Refinement · Nutzerabnahme 0.3.4.0

Nur nutzerseitig ingame prüfen. Die Lab-Freigaben betreffen Entwürfe. Der Build belegt keine visuelle Abnahme. Für **jede ID** gilt zunächst Status **Nicht begonnen**, Ist, Fehler, UX und Restschritte offen. Erste ID UI-01, danach in Reihenfolge, fehlende Voraussetzungen als blockiert protokollieren. Unabhängige Fälle können weiterlaufen. Je Rückmeldung im Protokoll unten Datum, Version, ID, Testdaten, Ist, Status, getrennte Abweichungen, Rest und nächste ID fortschreiben und einzeln sichern.

## Vorbereitung und Rückstellung für alle Fälle

- Vor Update nur gesicherte Testdaten verwenden. Keine Arbeiten am echten Zodiac-Projekt oder dessen Vorlage. Falls bereits aktualisiert, fehlendes Vorherbild nicht nachträglich ersetzen. Testdaten aus Window Management dürfen bei passendem Aufbau wiederverwendet werden.
- **A** · Aktives Testprojekt ohne Vorlage, Automatik aus, mindestens zwei Instanzen, eine Phase mit zwei Steps, eine ohne Steps. Auf Phase 100 Onyx (Any), auf einem Step 30 davon. Ein Mount-Goal im anderen Step. Zwei vergleichbare Steps verschiedener Instanzen über Gruppenfeld → + Group und Beitritt in dieselbe Gruppe aufnehmen. Eine weitere Anforderung individuell anlegen. Ein erledigter und ein offener Step. Instanzname mit Klammerzusatz, langer Projektname und mindestens ein langer Materialname. Im Editor über … am Element die Aktionen aufrufen.
- **T/B** · Separate Testvorlage mit einer Instanz, einer Phase und einem Step mit Material speichern. Über Create Project ein verknüpftes Testprojekt erzeugen. Für Änderungen nur diese Testkopien verwenden.
- **G** · Separates großes Muster mit zehn Instanzen, je acht Phasen und insgesamt mehreren Hundert Steps. Vorhandenes freigegebenes Testmuster verwenden oder synthetisch aufbauen, z. B. eine Instanz mit acht Phasen zu je sieben Steps neunmal duplizieren. Lange Namen (>50 Zeichen), gleichnamige Phasen und stark unterschiedliche Aufklappzustände. Keine echte Nutzervorlage verwenden. Fehlt G, nur G-Fälle blockieren.
- Start nach UI-01 jeweils mit /ptracker, mittlerem Fenster (ca. 900 × 600), ohne offene Dialoge, Hybrid und ursprünglichen Einstellungen, sofern die Zeile nichts anderes nennt. Vorher Sprache, Skalierung, Fenster, Optionen und Testwerte notieren. Nach jeder ID Dialoge abbrechen, Testentwürfe bewusst verwerfen, geänderte Optionen, Fenster und Testzustände zurückstellen. Bei Datenabweichungen abbrechen und Befund sichern. Keine privaten Daten ins Repository.
- Referenzen für UI-03 bis UI-08 und UI-15 bis UI-16 sind ImGuiLab 0.1.1.0 (/ptui, nur zum Vergleich) und Project-Tracker-Mix.html. Bei fehlender Referenz Sichtvergleich separat offenlassen.

## Block 1 · Installation und Projektansicht

| ID | Voraussetzung und Ausgang | Bedienung | Soll und besondere Rückstellung |
|---|---|---|---|
| UI-01 | Vor Update 0.3.3.5, A, B, T, gesicherte Einstellungen | Namen, Ordner, Fortschritte, Quellen, Anforderungen, Gruppen, Fenster und Bestandszeit notieren. Über Dalamud aktualisieren, neu öffnen und vergleichen. | 0.3.4.0, gleicher Kanal und Datenbestand. Live-Bestandsänderungen vom Projektstand unterscheiden. |
| UI-02 | Vor Update Direktwahl eingestellt, sonst nur Sichtprüfung | Nach UI-01 Settings und Editor öffnen. Beide angebotenen Varianten wechseln und nach Neuladen prüfen. | Altwert startet als Sidebar. Nur Sidebar und Popover in Auswahl und Bedienung. Kein Verlust von Mitgliedschaften. Ohne Altwert Rückfall ungeprüft lassen. |
| UI-03 | A, G, mittlere und große Breite (ca. 1450 px) | Vier Haupttabs durchgehen, Projekttitel und Inventarstatus überfahren. Pop-out öffnen, Settings und Edit einzeln aufrufen. Mit Mix vergleichen. | Unterstrichene Auswahl, lesbarer Titel ohne Logo, vollständiger Name und Abrufinfo im Hover, kein Vorlagenknopf für A. Aktionen erreichbar. |
| UI-04 | G, Hybrid | Instanz 1 und 10 auswählen, Trenner ziehen, unter Mindestbreite der Seitenleiste verkleinern, zur letzten Instanz scrollen, letzte Phase öffnen. | Name, Zusatz, Phasenbruch, Balken und Auswahl klar erkennbar. Schmaler Streifen bedienbar, kein unerreichbarer Step. |
| UI-05 | G, Hierarchy | Minimalgröße, erste und letzte Instanz öffnen, lange Phase und Step ausklappen, Namen überfahren, Fenster vergrößern. | Ebenen unterscheidbar, Namen zugänglich, keine Gruppeninfos im Fortschritt. Keine doppelten Ordnungszahlen. |
| UI-06 | G, Sections, breit | Im Lab feste Spalten vergleichen. Nur erste Instanz weit öffnen, rechts bis zur letzten scrollen. Teststep abhaken und zurücksetzen. Fenster bis Minimum verkleinern. | 1/3/5 und 2/4/6 stapeln unabhängig, gemeinsames Scrollen. Kein Sprung durch Fortschritt. Unter 960 logischen Pixeln Inhalt eine Spalte in Reihenfolge, alle Phasen erreichbar. |
| UI-07 | A, alle drei Layouts | Binären Step und mehrteilige Phase prüfen, Step auf- und zuklappen, Namen überfahren, Fortschritt umschalten und rückgängig machen. | Offen/Erledigt für binären Abschluss, absolute Zahlen bei Teilfortschritt. Keine Mitgliedertooltips. Phasen und Projekt wie vor Update berechnet. |
| UI-08 | A, Materials, bekannte Bestandswerte | Material suchen, Menge, Richtung und Filter wechseln, zurücksetzen. Spaltenbreite ändern und langen Namen überfahren. | Name, Qualität, Fehlmenge, Anteil und Prozent konsistent mit Restbedarf. Voller Name zugänglich. Ohne Bestand keine erfundene Null. |
| UI-09 | A und B, zwei offene Pop-outs | Fenster unterschiedlich positionieren und skalieren, Hauptfenster schließen und erneut aufrufen, Projekte wieder öffnen. | Unabhängige Inhalte und Geometrien. Rückstellung nach WM-19, kein automatisches Wiederöffnen ohne aktivierte Voraussetzungen. |

## Block 2 · Bearbeitung und Vergleiche

| ID | Voraussetzung und Ausgang | Bedienung | Soll und besondere Rückstellung |
|---|---|---|---|
| UI-10 | A und T nacheinander, unverändert | Jeweils öffnen, X, erneut öffnen und Cancel. Dann Name über Edit ändern, X und Abbrechen im Schutzdialog. | Unverändert direkt schließen. Bei Änderung bleibt nach Abbrechen der genaue Entwurf erhalten. |
| UI-11 | A und T, Name geändert | Cancel im Editor, Verwerfen, erneut öffnen. Wieder ändern, X und Speichern, erneut öffnen. | Erst Original, dann neuer Name. Nur Testnamen wiederherstellen und speichern. Verknüpfungsstand von B vor UI-19 prüfen. |
| UI-12 | A und T, Edit geöffnet | Namen leeren, Cancel, Speichern wählen. Danach Namen korrigieren, X und Abbrechen. | Validierungsfehler sichtbar, Entwurf bearbeitbar, gespeicherter Stand unberührt. Keine automatische Verwerfung. |
| UI-13 | A und T, Beschreibung geändert, keine aktive Eingabe oder Gruppenansicht | Fokus im Editor, Escape drücken. Rückfrage abbrechen. + Instance öffnen, Text eingeben, Escape. | Editor bietet Schutz. Unterdialog bricht allein ab, Fokus zurück, Beschreibung bleibt. Kein zusätzliches Spielmenü. |
| UI-14 | A, Entwurf mit Änderung | Material über … bearbeiten, Qualität ändern, Escape. Wiederholen und bestätigen, danach Editor verwerfen. Dialoggröße und Scrollen prüfen. | WM-05/21 erhalten, Abbruch lässt vorherigen Entwurf bestehen. Bestätigung nur im Entwurf. Keine unnötige Scrollleiste. |
| UI-15 | A, Sidebar, Editor mindestens 1100 logische Pixel breit | Step-Gruppenfeld öffnen, G-Nummer und Namen suchen, Mitglieder öffnen. Breite am Trenner anpassen. Bei sehr schmalem Editor ist das Popover vorgesehen. Wieder verbreitern. Gruppierten Step einer anderen Gruppe zuweisen und Wechsel abbrechen. | Kompakte eindeutige Elternangaben, Suche und Abbruch wirksam. Ggf. vorher zweite Step-Gruppe an freiem Step im Entwurf anlegen. |
| UI-16 | A, Popover | Über … → Manage group öffnen, Mitglieder, freie Elemente und Suche prüfen. Unlink und erneut zuweisen. Gruppenlöschung aufrufen, abbrechen. | Ausschließlich Popover, keine Direktwahl. Verknüpfungen nach Verwerfen unverändert. |
| UI-17 | A, zwei gruppierte Steps | Gemeinsamen Step umbenennen, individuelles Item auf einem Step anlegen. Bei Kollegen prüfen. Menge ändern, … → Entfernen auf Testzeile. | Gemeinsamer Name folgt, individuelles Item bleibt lokal. Mengen, Verteilung und Validierung erreichbar. |
| UI-18 | A, Gruppe mit zwei Mitgliedern | Gruppenfeld → Mitglieder → Merge Structures, Mitglieder aufklappen, Vorschau vergrößern und abbrechen. | Pfade lesbar, individueller Umfang erhalten, Editor weiterhin offen. |
| UI-19 | B mit identischer T | Vorlagenlink prüfen. Dann in T eine Phase ergänzen und speichern. In B Link erneut anklicken, Vergleich öffnen, Größe ändern und abbrechen. | Erst neutral, danach gelb, keine Versionsnummer im Kopf. Änderung sichtbar, Projekt unverändert, Maße unabhängig von Merge. T nur als Testkopie weiterführen. |
| UI-20 | A und T, Step | + Item, alle Items suchen, weit scrollen, abbrechen und neu öffnen. Mehrfachauswahl mit Mengen, Set all testen. + Goal, Typ wechseln und suchen, abbrechen. | Picker startet oben, bleibt beim Scrollen stabil. Nur bestätigte Mengen im Entwurf, Goal unverändert, WM-07 und WM-23 erhalten. |
| UI-21 | A, Projekteditor | Project Settings, Quellen auf- und zuklappen. Eine Quelle ändern, Apply to draft, Editor abbrechen und verwerfen. Anschließend eine Phase ergänzen und über X → Save speichern. Falls Sicherungsfrage erscheint, zunächst abbrechen und wiederholen. | Quellen im gespeicherten Projekt unverändert. Bei Abbruch bleibt Entwurf, bei Erfolg neue Phase vorhanden. Anschließend nur diese Testphase entfernen und speichern. |

## Block 3 · Einstellungen, Fenster und Last

| ID | Voraussetzung und Ausgang | Bedienung | Soll und besondere Rückstellung |
|---|---|---|---|
| UI-22 | Settings, mittleres und kleines Fenster | Separate Navigation aus, einschalten, eigene Fenster einschalten, Wiederherstellung einschalten, A öffnen. Plugin mit gespeichertem Zustand neu laden. Optionen einzeln zurücknehmen. | Abhängige Zeilen sichtbar, Erklärung passend, nur bei beiden Voraussetzungen Wiederherstellung bedienbar. Mit allen drei Optionen öffnet A erneut. |
| UI-23 | Settings, A | Alle drei Dichten und Balkenstile vergleichen. Icons in Teilbereichen deaktivieren, übergeordnet aus/an. Projekt, Materialien, Editor prüfen. | Aktivmarkierung eindeutig, deaktivierte Werte bleiben erhalten, keine abgeschnittenen Aktionen. |
| UI-24 | Diagnostics, Bestandsquelle vorhanden | Aktualisieren, Inventarsuche aufklappen, mit Item-ID oder Namen suchen, zuklappen, Bericht scrollen. | Treffer und Mengen lesbar, Bericht erreichbar. Bei Current und soweit vorhanden bei Cached Abrufinfo im Projekt vergleichen. Fehlende Zustände getrennt offenlassen. |
| UI-25 | DE und EN Client, jeweils A und T | In beiden Sprachen nach Clientstart zwischen allen Tabs und Editoren wechseln, Sternsuche und Schließdialog prüfen. Skalierung in Dalamud ändern, erneut minimales und großes Fenster prüfen. | Übersetzte Hilfen, unveränderte Eigennamen, bedienbare Felder und Dialoge. Sprache und Skalierung zurücksetzen. |
| UI-26 | G, alle drei Layouts, ca. 1450 × 900 und Minimum | Je Layout Fortschritt und Editor öffnen, alle Ebenen erweitern, durchscrollen, suchen und wieder einklappen. Dauer, auffällige FPS-Einbrüche und Eingabeverzögerungen getrennt notieren. | Erste und letzte Elemente erreichbar. Keine Hänger oder springende Spalten beim Abhaken. Keine gemessene Leistung ohne Lauf behaupten. |
| UI-27 | A, gesicherte unabhängige Fenstermaße | Erst Projekteditor, dann Vorlageneditor T in anderer Größe öffnen, anschließend beide erneut einzeln aufrufen. Unterdialoge per X und Escape schließen, danach außerhalb des Plugins Spielfokus prüfen. | Eigene Geometrie, Fokus zum aufrufenden Editor, keine globale Tastensperre. WM-02/03/16/19/21 erhalten. |
| UI-28 | A mit bestätigtem ursprünglichem Material- und Fortschrittsstand | Nur Beschreibung ändern und speichern, ggf. bestehende Nachfrage bestätigen. Projekt neu laden und mit Ausgangswerten vergleichen. | Mengen, Steps, individuelle Anforderungen, Gruppen und Fortschritte unverändert. Testbeschreibung zurückstellen. |

## Laufendes Nutzerprotokoll

Status je ID bis zum ersten Eintrag wie oben. Bei Teilprüfung die offenen Teilbedingungen nennen. Mögliche weitere Werte sind Bestanden, Teilweise geprüft, Fehlgeschlagen und Blockiert.

| Datum, Version, ID | Nutzerseitig geprüft, Daten und Ist | Status | Fehler und Reproduktion | UX | Rest, Rückstellung und nächste ID |
|---|---|---|---|---|---|
