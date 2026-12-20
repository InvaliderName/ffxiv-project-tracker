# Manueller Testplan · Project Tracker 0.3.1.1

## Sichere Durchführung

Voraussetzung für jeden Fall ist die Freigabe des jeweiligen Blocks und der Testdaten. Nur im isolierten Profil mit Dalamud API 15, genau einer geladenen Plugin-Version und freigegebenen Testkopien arbeiten. Für A01 zuerst 0.3.1.0, danach 0.3.1.1 über den bestehenden Dalamud-Kanal verwenden. Der direkte Sprung von 0.3.0.0 bleibt separat unbelegt. Keine parallele Installation oder produktive Datenänderung. Keine Automatisierung im Spiel. Die [Designreferenz](docs/design/Project-Tracker-Design.html) lokal daneben öffnen. Ingame-Skalierung und Sprache vor Beginn notieren.

Testdaten ohne Vorgänger selbst über Projekte → + Projekt → Leeres Projekt bzw. Vorlagen → Eigene → + Vorlage anlegen. Präfix PT31 und Fall-ID nutzen. Automatik aus, sofern nicht ausdrücklich geprüft. Nur den gewünschten Testbestand als Quelle aktivieren. Mengen vorher in der Diagnose ablesen. Ein Schritt wird über + Schritt unter seiner Phase erstellt. Für Zuweisungen zunächst Material an der Phase anlegen, dann über + Material im Schritt auswählen. Bei Bestätigungsvorschauen auch die Auswirkungen lesen.

Jede ID bezeichnet Funktion und Prüfziel. Die erste Zeile definiert Voraussetzungen, notwendige Daten, Abhängigkeit und Ausgangslage. Genannte IDs bezeichnen den benötigten Zustand. Ohne ID besteht nur die allgemeine Voraussetzung. Nach jedem Fall [Teststatus](PHASE_3_1_TESTSTATUS.md) ergänzen, committen und pushen. Soll und Ist getrennt halten. Bei Fehlern Reproduktion und letzten intakten Stand angeben. Keine Korrektur im laufenden Block. Bei fehlendem Profil oder Client als blockiert dokumentieren, niemals einen vorhandenen Cache löschen.

Wiederherstellung für jede ID: nicht benötigte Entwürfe abbrechen, lokale Testdaten für abhängige Fälle behalten, sonst Fenster, Filter und Optionen auf den dokumentierten Ausgangswert setzen. Keine gespeicherten Projekte entfernen. Vor einem Profilwechsel Teststand sichern. Nach jedem Block anhalten, Befunde melden und nächste Freigabe abwarten.

## Block 1 · Update, Diagnose und Fenster

### A01 · Update und Datenerhalt

- **Start** 0.3.0.0, freigegebene isolierte Testkopie mit Projekt, verknüpfter Vorlage, Gruppen, erledigtem Schritt und Cache.
- **Ablauf** Bei entladenem Plugin das ganze Konfigurationsverzeichnis sichern. Namen, Versionen, Fortschritt, Gruppenzuordnung, Fensteroptionen und Inventarmengen notieren. 0.3.1.1 im selben Testprofil statt 0.3.0.0 laden. /ptracker öffnen und Werte vergleichen.
- **Soll** Hybrid als Standard. Keine verschwundenen Daten, keine doppelten Einträge. Gleiche Quellen und Fortschritte.
- **Protokoll** [A01](PHASE_3_1_TESTSTATUS.md#a01)

### A02 · Inventar und Diagnose

- **Start** A01, Cache vorhanden, Anbieter zunächst aus.
- **Ablauf** Zwischengespeicherte Menge und Zeitpunkt prüfen. Allagan Tools im Testprofil aktivieren, Aktualisieren drücken. Ein Item in der Diagnose suchen. Bericht kopieren und exportieren, beide Inhalte ohne Zeilenenden vergleichen.
- **Soll** Cached wird Current. Menge entspricht den gewählten Quellen. Bericht stimmt ohne private Namen und IDs von Charakteren überein. Keine Projektänderung.
- **Protokoll** [A02](PHASE_3_1_TESTSTATUS.md#a02)

### A03 · Navigation und Fokus

- **Start** A01, Hauptfenster offen.
- **Ablauf** Haupttabs der Reihe nach öffnen. Testordner erstellen, Testprojekt verschieben. Separates Navigationsfenster einschalten. Projekt abkoppeln. Editor, Einstellungen, Item- und Zielauswahl einzeln öffnen und abbrechen. Danach Hauptfenster anklicken.
- **Soll** Reihenfolge Projekte, Vorlagen, Einstellungen, Diagnose. Fenster öffnen vorn. Fokus bleibt nach manuellem Wechsel beim gewählten Fenster. Ordner und Kontextaktionen erreichbar.
- **Protokoll** [A03](PHASE_3_1_TESTSTATUS.md#a03)

### A04 · Neustart

- **Start** A03, abgekoppeltes Fenster.
- **Ablauf** Einzelne Fenster immer öffnen und Wiederherstellung einschalten, Position ändern. Aufklappzustände merken, eine Phase schließen. Abschnitte wählen. Plugin neu laden, dann Spiel neu starten. Einstellungen und Fenster vergleichen.
- **Soll** Layout, Fensterposition, offene Fenster, gespeicherter Klappzustand und A01-Daten erhalten.
- **Protokoll** [A04](PHASE_3_1_TESTSTATUS.md#a04)

## Block 2 · Layouts und Editor

### B01 · Layoutvergleich

- **Start** A01, Projekt mit einer Instanz.
- **Ablauf** Alle Layouts bei 650, 1050 und 1450 px nacheinander wählen. Projekt und Editor vergleichen. Icons je Bereich und Verlauf an und aus schalten.
- **Soll** Sofortiger Wechsel, keine überflüssige Instanzliste. Bedienelemente erreichbar. Alle Statusfarben erkennbar. Werte unverändert.
- **Protokoll** [B01](PHASE_3_1_TESTSTATUS.md#b01)

### B02 · Dichte und lange Namen

- **Start** B01, Kopie mit einer Instanz.
- **Ablauf** Phasen mit und ohne Schritte und langem Namen anlegen. Instanz auf 20 Exemplare duplizieren. Alle Layouts schmal und breit prüfen. Zur letzten Instanz wechseln, Details öffnen, Namen per Hover lesen.
- **Soll** Hybrid wechselt zwischen Liste und Auswahl oben. Hierarchie bleibt kompakt. Karten passen Spaltenzahl an. Langtexte zugänglich.
- **Protokoll** [B02](PHASE_3_1_TESTSTATUS.md#b02)

### B03 · Fortschritt

- **Start** B02, mindestens zwei Schritte.
- **Ablauf** Einen Schritt und eine andere Phase manuell abschließen. Alle auf- und zuklappen. Nur erledigte Schritte, dann erledigte Phasen schließen. Einen Abschluss öffnen.
- **Soll** Passende Zähler und Zustände. Andere Instanzen behalten ihre individuellen Abschlüsse.
- **Protokoll** [B03](PHASE_3_1_TESTSTATUS.md#b03)

### B04 · Editor und Entwurf

- **Start** B03, Fortschritt notiert.
- **Ablauf** In jedem Layout Phase und Schritt anlegen, umbenennen, Beschreibung setzen, duplizieren, per Griff und Menü sortieren, Kopie löschen. Zuerst abbrechen, dann mit neuen Elementen wiederholen und speichern.
- **Soll** Abbruch behält Ausgangszustand. Speichern erhält kompatiblen Fortschritt. Bezeichnungen und Reihenfolge stimmen.
- **Protokoll** [B04](PHASE_3_1_TESTSTATUS.md#b04)

### B05 · Material und Spielziele

- **Start** B04, neue Testphase.
- **Ablauf** Per Wildcard zwei Treffer auswählen. Mengen einzeln ändern, HQ/NQ und Notiz bearbeiten. Über Phasenmaterial auf Schritte verteilen. Mount und Joblevel hinzufügen. Automatik vererben, Offenhalten und manuelle Ausnahme testen.
- **Soll** Gegenstände behalten Schreibweise. Regeln, Verteilungen und Ausnahmen bleiben nach erneutem Öffnen korrekt. Inventarverbrauch bleibt manuell.
- **Protokoll** [B05](PHASE_3_1_TESTSTATUS.md#b05)

### B06 · P3-13 Live-Validierung

- **Start** B04, separates Projekt und separate Vorlage.
- **Ablauf** Jeweils zwei unabhängige Phasen mit je 120 Onyx und Schritten zu 100 und 50 anlegen. Speichern versuchen. Erste Phase auf 150 erhöhen, zweite beobachten. Zweite korrigieren, erst danach speichern.
- **Soll** Zwei lesbare Meldungen Onyx (Any bzw. Beliebig). Speichern zuerst blockiert. Je Korrektur verschwindet nur der behobene Fehler ohne erneutes Speichern. Gültiger Stand speicherbar.
- **Protokoll** [B06](PHASE_3_1_TESTSTATUS.md#b06)

## Block 3 · Materialien und Bestandszustände

### C01 · Restbedarf

- **Start** A02, aktueller Bestand N größer 0.
- **Ablauf** Ein Testprojekt mit einem Material, Bedarf N+24, erstellen. Tab Materialien bei allen Layouts öffnen. Danach Bedarf auf N und N−1 setzen, dafür N größer 1 wählen.
- **Soll** N/(N+24) mit 24 fehlend. Bei N=16 genau 16/40 (24) und 40 %. Bei Erfüllung und Überschuss 100 %, keine negative Fehlmenge. Überschuss im Tooltip.
- **Protokoll** [C01](PHASE_3_1_TESTSTATUS.md#c01)

### C02 · Erledigte Mengen

- **Start** C01, Bestand N.
- **Ablauf** Bedarf N+124 setzen, 100 einem Schritt zuordnen und diesen abschließen. Danach restliche Anforderungen abschließen.
- **Soll** Zunächst Restbedarf N+24 und 24 fehlend. Erledigte Mengen nicht als Bestand addiert. Bei vollständigem Abschluss kein offener Bedarf.
- **Protokoll** [C02](PHASE_3_1_TESTSTATUS.md#c02)

### C03 · Werkzeugleiste

- **Start** A02, mindestens drei Materialien einschließlich bekanntem Nullbestand.
- **Ablauf** Teilnamen mit wechselnder Großschreibung suchen. Alle vier Sortierfelder in beide Richtungen prüfen. Bedarf, Bestand und Fehlmenge einzeln mit =0, >0, =X, <X, >X und danach kombiniert prüfen. Filter zurücksetzen.
- **Soll** Numerische Reihenfolge bzw. Namensreihenfolge stimmt. Bedingungen wirken gemeinsam. Suche und Filter zurückgesetzt.
- **Protokoll** [C03](PHASE_3_1_TESTSTATUS.md#c03)

### C04 · P3-17 unbekannte Anzeige

- **Start** Separates frisches Testprofil ohne Allagan Tools und ohne Cache.
- **Ablauf** Freies Projekt mit 40 Onyx anlegen. Projektindikator, Zeile, Mengen, Tooltip und Balken prüfen. Bestehenden Cache anderer Profile unberührt lassen.
- **Soll** Status unbekannt, Bedarf 40, keine Null für Bestand oder Fehlmenge und kein vorgetäuschter Prozentwert.
- **Protokoll** [C04](PHASE_3_1_TESTSTATUS.md#c04)

### C05 · P3-25 Nullfilter

- **Start** C04, C03 als Kontrollfall.
- **Ablauf** Ohne Anbieter Bestand =0, danach Fehlmenge =0 und >0 setzen. Zurücksetzen. Mit bekanntem Nullbestand aus C03 vergleichen.
- **Soll** Unbekannt erfüllt keinen Zahlenfilter. Bekanntes Null wird durch Bestand =0 gefunden. Ohne Filter ist die unbekannte Zeile sichtbar.
- **Protokoll** [C05](PHASE_3_1_TESTSTATUS.md#c05)

## Block 4 · Gruppen und Fusion

### D01 · Matrix und Zuordnung

- **Start** B02, Kopie, gleichnamige Phasen und Schritte in zwei Instanzen.
- **Ablauf** Inventarquellen prüfen, FC-Truhe umschalten und abbrechen. Erneut öffnen. Jeden Bereich separat klappen. Je Ebene zwei Gruppen erzeugen, zwei Elemente zuordnen und eines per erneutem Klick lösen.
- **Soll** Vier Abschnitte untereinander, Quellen nach Abbruch unverändert. Eindeutige Eltern. Nur gewählte Ebene verändert.
- **Protokoll** [D01](PHASE_3_1_TESTSTATUS.md#d01)

### D02 · Wechsel und Auflösung

- **Start** D01, erster Punkt in G1.
- **Ablauf** G2 wählen, abbrechen, erneut wählen und bestätigen. G2 per Rechtsklick öffnen, Auflösung erst abbrechen, dann bestätigen. Übernehmen und speichern.
- **Soll** Abbruch behält G1. Bestätigung wechselt zu G2. Auflösung entfernt Zuordnung, Einträge bleiben.
- **Protokoll** [D02](PHASE_3_1_TESTSTATUS.md#d02)

### D03 · Große Matrix

- **Start** B02, 20 Instanzen mit Phasen und Schritten.
- **Ablauf** In jeder Ebene 30 Gruppen anlegen. Ersten und letzten Eintrag zuordnen. Bei 650 und 1050 px seitlich und vertikal scrollen, Abschnitte klappen und wieder öffnen.
- **Soll** Namensspalte und Gruppenüberschriften bleiben erkennbar. Plus erreichbar. Indikatoren stimmen nach Scrollen. Keine verdeckten Aktionen.
- **Protokoll** [D03](PHASE_3_1_TESTSTATUS.md#d03)

### D04 · Synchronisierungsgrenzen

- **Start** D02, zwei verschiedene Instanzen mit separatem Fortschritt.
- **Ablauf** Beide nachträglich gruppieren. Alte Phasen vergleichen. Neue Phase anlegen, speichern und nur in einer Instanz abschließen.
- **Soll** Bestehende Strukturen nicht rückwirkend ersetzt. Neue Phase entsprechend Gruppe vorhanden. Abschlüsse bleiben individuell.
- **Protokoll** [D04](PHASE_3_1_TESTSTATUS.md#d04)

### D05 · Fusionsvorschau

- **Start** A01, zwei unabhängige Instanzen Produktion und Produktion 2.
- **Ablauf** Beide mit Verarbeitung und Herstellung 100 Onyx erstellen. Bedarf 120 bzw. 150 setzen. Nur zweite hat Nachbearbeitung 50. Nur erste hat Verpackung, nur zweite Versand. Instanzen gruppieren. Fusion über Gruppenüberschrift öffnen und abbrechen.
- **Soll** Ergänzungen und Links unterscheidbar. Verpackung gehört zu Verpackung, Versand zu Versand. Offene Entscheidung mit 120 und 150. Abbruch verändert nichts.
- **Protokoll** [D05](PHASE_3_1_TESTSTATUS.md#d05)

### D06 · Fusionsfolgen

- **Start** D05, unveränderter Entwurf nach Übernahme der Gruppierung und Speichern, vor der Fusion.
- **Ablauf** Fusion erneut öffnen, 120 wählen und in Entwurf übernehmen. Speichern prüfen, Entwurf verwerfen. Versuch mit 150 wiederholen, nach Prüfung speichern.
- **Soll** Bei 120 sofort 30 zu viel, temporär bearbeitbar, Speichern blockiert. Bei 150 vollständig, beide Strukturen korrekt und Fortschritt getrennt.
- **Protokoll** [D06](PHASE_3_1_TESTSTATUS.md#d06)

## Block 5 · Vorlagen und Sprachen

### E01 · Drei-Wege-Vergleich

- **Start** A01, neue Vorlage V mit Onyx 100 und separatem manuellem Schritt.
- **Ablauf** Projekt aus V starten, unabhängigen Schritt abschließen. Lokal Onyx auf 120 ändern und Zusatzschritt ergänzen. Vorlage auf 150 ändern, andere Phase ergänzen, leere entfernen und Beschreibung sowie Namen ändern. Über abweichende Vorlage Vergleich öffnen.
- **Soll** Basis 100, lokal 120, Vorlage 150. Unterschiede lesbar, keine Rohdaten. Entscheidungen mit betroffenen Elementen erkennbar.
- **Protokoll** [E01](PHASE_3_1_TESTSTATUS.md#e01)

### E02 · Konfliktentscheidung

- **Start** E01, verknüpftes Projekt vor Update.
- **Ablauf** Projekt duplizieren. Vergleich abbrechen und Zustand prüfen. Original lokal behalten, Kopie Vorlagenmenge wählen. Änderungen lesen, jeweils mit Sicherung bestätigen und wieder öffnen.
- **Soll** 120 bzw. 150, lokale Ergänzung und kompatibler Abschluss im Original erhalten. Die Kopie beginnt gemäß bestehender Duplizierregel ohne Fortschritt. Ergänzungen, Entfernung und Beschreibung korrekt. Sicherungen vorhanden.
- **Protokoll** [E02](PHASE_3_1_TESTSTATUS.md#e02)

### E03 · Sprachen und Schreibweise

- **Start** A01, isolierte Clients DE, EN und FR oder JA.
- **Ablauf** Je Sprache mit identischen eigenen Namen öffnen. Navigation, Status, Filter, Einstellungen, Konflikte, Tooltips und B06 prüfen. Itemnamen mit Spiel vergleichen, Treffer über gemischte Schreibweise, ID und Sternmuster suchen. Job und Mount vergleichen.
- **Soll** DE und EN konsistent, bei FR/JA Bedienung Englisch. Spieldaten lokalisiert. Eigene Namen unverändert. Schreibweisenabweichungen mit konkretem Namen notieren.
- **Protokoll** [E03](PHASE_3_1_TESTSTATUS.md#e03)
