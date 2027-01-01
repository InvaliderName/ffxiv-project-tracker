# Finale UI-Integration

## A · Bestandsaufnahme

Ausgang main f5cd842 (0.3.4.0), Lab a8fd5aceaf77c23800db191c3be20b4c4b2395c3 (0.2.0.1). Freigegeben ist die native Probe einschließlich Inline-Notizen und Materialanteilen. Doppelter Produktname und Logos entfallen. Kein HTML-Zyklus. Nur Darstellung und Bedienung im Tracker, kein Datenzugriff auf Nutzerprojekte, keine neue Abhängigkeit oder Library Navigation.

[Matrix](UI_INTEGRATION_MATRIX.md) mit 229 Einträgen aus Plugin, Windows, ProjectPanel, Controls, Matrix, Dialogen und Einstellungen. Canvas, Board, Mix und Dialogs liefern Darstellung und Maße. Sample und die Demoaktionen bleiben im Lab. Im Tracker bestehen zusätzliche Datenzustände, Verwaltungsaktionen, Fensterregeln und Fehlerpfade. Alle manuellen Prüfungen offen. Baseline lokal per Roslyn gegen Dalamud, 419 Checks bestanden. Keine Ingame-Tests durch Work.

Checkpoint A ist der Commit mit dieser Inventur. Weiter mit B Zielzuordnung, C Renderer und echte Aktionen, D Rückverfolgung und Testmatrix, E Build und Veröffentlichung. Ziel 0.3.5.0. Nur der Nutzer nimmt im Spiel ab.

## B · Integrationsplan

Inventur 941018b. Matrix vollständig zugeordnet. Dokumentationsprüfung auf eindeutige IDs und Zielorte, keine Laufzeitänderung seit A.

1. Canvas in den Tracker übernehmen und je Widget am ImGui-Cursor verankern. Board mit echten Instanzen, Namen, Beschreibungen, Auswahl, Aufklappzuständen und Fortschritt verbinden. Layout und Fenster bleiben im vorhandenen Host.
2. Mix-Kopf und Tabs ohne Markenwiederholung übernehmen. Bestehende Navigation, Menüs, Bestandsabruf und Vorlagenvergleich an die gemeinsamen Bedienelemente anschließen.
3. Requirements aus Balance.Portions speisen. Phasen enthalten freie Mengen. Gesamtsoll im Editor separat zugänglich halten. Gruppen nur im Editor. Dialogs und Materialliste an echte Filter, Auswahl und Speicherdialoge anbinden.
4. Zugriffspfade anhand der Matrix nachverfolgen. Testen, manuelle Fälle dokumentieren, erst danach Version und Veröffentlichung.

Keine offenen Gestaltungsentscheidungen. Nächster Schritt C mit lokaler Prüfung vor jedem Codecheckpoint.

## C1 · Hauptansicht

Plan a1fa6f8. Canvas als lokales Koordinatensystem, Mix-Tabs, Kopf mit Sky, Rail, Heading, DrawRow, Requirements und Badge übertragen. Echte Markierung, Hold, Goal-Menü, Verteilungsanteile, Status, Bestandsabruf und Vorlagenabgleich angeschlossen. Keine Demo-Daten. Fenster und Splitter bleiben im Host. Lokaler API-Build und 419 Checks erfolgreich, Sichtprüfung offen. Nächster Schritt C2 für Materialtabelle, Editor, Einstellungen und Dialoge.

## C2 · Produktive Ergänzungen

C1 92d922e. Alle 229 Einträge an Bedienelemente angebunden. Lab-Ansichtsauswahl bündelt die Aufklappaktionen neben der Suche. Ziele aktualisieren bleibt direkt erreichbar. Die Bearbeitung des gesamten Phasenbedarfs ist explizit aufklappbar, auch bei vollständiger Verteilung. Normalansicht nutzt ausschließlich Balance.Portions. Materialtabelle behält Größenänderung, Filter und Herkunftstooltip. Echte Optionen ersetzen Demo-Schalter. Gruppenliste mit einzeiligen Einträgen und voller Aktionstiefe. Gemeinsame Farben, Rahmen, Checkboxen und Primäraktionen für Picker und Dialoge unter dem bestehenden Fensterhost. Stand lokal 419 Checks und API-Build erfolgreich. Keine Änderung der Persistenz. Weiter mit D, Abgleich, Grenzwerte und Nutzerprüfplan.

## D · Regression

C2 4be012f, GitHub-Build 52183186465 grün. 229 Funktionen in 17 Prüfgruppen zugeordnet. 427 Checks lokal, davon 419 fortgeführt. Geänderte UI-Sollwerte folgen den Lab-Maßen für Titel, Zeilen, Seitenbreite und Spaltenwechsel 880 statt 960. Acht neue Checks für Notizraum, Texte und Materialprojektion inklusive 120/20/100. Unveränderte Domänen-, Datei- und Fensterlogik. Konkrete Mausziele, Fokus, Skalierung und Last bleiben [Nutzerprüfungen](UI_INTEGRATION_TESTPLAN.md). Keine Ingame-Läufe. Weiter mit E, Version, Build und Paketprüfung.

## E · Kandidat 0.3.5.0

D de705bc. Alle 229 Einträge implementierungsseitig geprüft. Lokaler Release-Vorabcheck mit Roslyn, API 15, 427 Checks und build/Package.ps1 erfolgreich. Zwei Tracker-Assemblies und Innenmanifest, Repo-Eintrag, Versionsgleichheit, Installations- und Update-URL geprüft. Keine neue Abhängigkeit und keine Datenmigration. Vor dem Veröffentlichen den vollständigen GitHub-SDK-Build dieses Kandidaten prüfen. Anschließend vorhandenen Publish-Job einmal für den geprüften Stand auslösen, beide öffentlichen Dateien vergleichen und Auslöser wieder zurücksetzen. Offene Prüfpunkte in [KNOWN_ISSUES-0.3.9.1.md](../history/KNOWN_ISSUES-0.3.9.1.md), keine bekannten technischen Blocker.

## E · Technisch veröffentlicht, Nutzerabnahme offen

[Version 0.3.5.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.0) vom 27.12.2026. Kandidat 48225dc im [SDK-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52183764538) grün. Release 6c6e742 im [Veröffentlichungslauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52183913669) mit 427 erfolgreichen Checks, 0 Warnungen und 0 Fehlern. Paket und API-15-Manifest validiert. Der Publish-Job lud das öffentliche [Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json) und das [Installationspaket](https://github.com/InvaliderName/ffxiv-project-tracker/releases/download/v0.3.5.0/latest.zip) erneut und bestätigte beide SHA-256-Vergleiche. ZIP-SHA-256 `4336160A5EEE370CA7E00EF14B7F1EE69CC407C7166C921E6E8046992E204910`.

Einmaliger Auslöser mit diesem Dokumentationscheckpoint zurückgenommen. Kein separater Kanal, keine Lab-Installation erforderlich. 229 von 229 Inventareinträgen angebunden. Die [Nutzerabnahme](UI_INTEGRATION_TESTPLAN.md) ist für alle 17 Gruppen offen. Nächster Schritt ist ausschließlich die nutzerseitige Prüfung mit Rückmeldung zu Version, Fall und tatsächlichem Ergebnis. Keine Folgeentwicklung begonnen.

## 0.3.5.1 · Kopf und Zeilenfortschritt

Ausgang 9a0afc3. Kopfaktionen folgen der aktuellen ImGui-Rahmenhöhe statt festen 29 Einheiten. Mehr Innenabstand für Text, kleineres Auslagern-Symbol bei kompakter Dichte und links ausgerichteter Inventarstatus mit Punkt. Die alte gemeinsame Grenze von 80 Einheiten unterhalb 661 ließ kaum Balkenbreite übrig. RowMeter reserviert eine gemeinsame Zahlenspalte und nutzt den verbleibenden Platz für den Balken. Keine Änderung der Berechnungen oder gespeicherten Daten. Lokal 431 Checks einschließlich vier neuer Breitenfälle sowie API-Build und Paketprüfung erfolgreich. Nächster Schritt SDK-Build und Veröffentlichung, danach Nutzerprüfung UI-05a und UI-07a.

[0.3.5.1 veröffentlicht](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.1). Kandidat 823aec5, Release 30b90c3. [GitHub-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52185072180) mit 431 erfolgreichen Checks, 0 Warnungen und 0 Fehlern. Paket und Manifest validiert, öffentliche Downloads per SHA-256 bestätigt. ZIP `9F6376CEE5567FFF9D7B824A18419F8F5AA4301C8797D7B4BCD790695EB0579D`. Einmaliger Auslöser zurückgesetzt. Nutzerabnahme offen.

## UI-INT-01 · 28.12.2026

Gestaltung auf 0.3.5.1 nutzerseitig freigegeben. Ausgang ceb9437. Lab.Title erzeugt über Canvas.End ein Dummy über die volle Karte. DrawEditor schaltete details beim Drücken über IsItemClicked und beim Loslassen über den eingebetteten ImGui.Button ein zweites Mal um. Der Zustand selbst blieb zwischen Frames erhalten. Die gemeinsame Korrektur grenzt die Klickfläche vor den Inline-Aktionen ab und lässt beide Zugänge die Felder ausschließlich öffnen. Keine Änderungen an Entwurfsdaten, Speicherpfad, Fokusregeln oder Zeichnung. Instanzen, Phasen, Steps und Ordner verwenden Ask. Weitere gleichartige Doppelauslöser wurden nicht gefunden.

0.3.5.2 lokal mit API-Build, 435 Checks einschließlich vier neuen Zustandsprüfungen und Paket-/Manifestprüfung erfolgreich. F108 und F109 aktualisiert. Anschließend SDK-Prüfung, Veröffentlichung und nutzerseitiger Nachtest UI-INT-01.

[Release 0.3.5.2](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.2) · Korrektur 816fa88, Veröffentlichung 22473bb. [GitHub-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52190382024) erfolgreich mit 435 Checks, 0 Fehlern und 0 Warnungen. Paket und Manifest validiert, öffentliche Dateien per SHA-256 abgeglichen. ZIP `D6D7F3675AB8395E60B490A0DB24E965A79D8DE48E118A6851191461D478BD0B`. Einmaliger Auslöser zurückgesetzt. UI-INT-01 bleibt bis zum nutzerseitigen Nachtest offen.

## 28.12.2026 · Abschluss vor Hotfix

Ausgang f1c154f. [Alle bisherigen UI-Prüfgruppen und Ergänzungen](UI_INTEGRATION_TESTPLAN.md) im kombinierten Ablauf nutzerseitig abgeschlossen. Frühere offene Statusangaben sind historisch. Keine Wiederholung. Gestaltung freigegeben. [AGENTS.md](../../../AGENTS.md) dauerhaft auf abhängige Abläufe mit wiederverwendbaren Daten umgestellt. Erst nach diesem Dokumentationscheckpoint folgen Materialsuche, Dialogfokus und Escape. Nur die beiden gezielten Hotfix-Abläufe werden zur Prüfung vorgelegt.

## Hotfix · Materialsuche

Abnahme vor Änderungen abgeschlossen in 7bd8aab und 057b38d. Filters.Apply behandelte Sterne über Contains wörtlich. Jetzt wird Search.Match wie im Picker für Materialnamen verwendet. Mengenfilter, Spalten und Sortierung bleiben unverändert. Lokaler API-Build mit 442 bestandenen Checks inklusive sieben neuen Suchprüfungen. Nächster Schritt ist der gemeinsame Dialogpfad für Reihenfolge und Escape. Nur die beiden Hotfix-Abläufe werden neu geplant.

## 0.3.5.3 · Dialogfokus und Escape

Suchcheckpoint ecce0e1. Bisher wurde das Fokusgesuch vor dem Fensteraufbau einmal konsumiert. Deaktivierte Inhalte und NoBringToFrontOnFocus verhindern keinen Fokuswechsel zum Elternfenster. Es fehlten Rückleitung und Prüfung beim tatsächlichen Zeichnen. Der genaue Auslöser des ursprünglichen Fokuswechsels im Client ist nicht aufgezeichnet. Bei Fokusverlust scheitert KeyPressed am Fensterkontext. Die lokal geprüfte Dalamud-API 15.0.5.0 berücksichtigt für die Spielmenüunterdrückung fokussierte Fenster mit RespectCloseHotkey und ohne Pinning oder Durchklicken.

Windows verwendet für verwaltete Fenster BringToFront und prüft beim angeforderten Aufbau den tatsächlichen Fokus vor der Dialogeingabe. WindowFlow leitet den Fokus nur beim Übergang zum blockierten Besitzer an das oberste Dialogfenster zurück. Spiel und fremde Fenster lösen keine Rückholung aus. Derselbe Pfad gilt für Picker, Gruppendialoge, Vergleiche, Bestätigungen und Rückkehr zum Editor. Escape und Cancel nutzen weiterhin die bestehende Abbruchlogik. Keine Änderung an Eingabe-Hooks, Gestaltung, Daten oder Berechnungen.

Lokal 466 Checks erfolgreich (435 bisher, sieben Suchfälle, 24 Fokus- und Rückgabefälle). API-Build und Paket-/Manifestprüfung erfolgreich. Offen bleibt ausschließlich [HF-01 und HF-02](UI_INTEGRATION_HOTFIX_TESTPLAN.md). Keine Ingame-Prüfung durch Work.

[Release 0.3.5.3](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.3) · Kandidat 93462df, Veröffentlichung 94bd828. [GitHub-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52201189795) mit 466 erfolgreichen Checks, 0 Fehlern und 0 Warnungen. Paket und API-15-Manifest gültig. Beide öffentlichen Downloads stimmen per SHA-256 mit den Release-Artefakten überein. ZIP `1C292780CE030523462374ED8F0DC3084EC7C7315456A06745C4572542FDA094`. Einmaliger Auslöser zurückgesetzt.

## Nutzerabnahme am 28.12.2026

[HF-01 und HF-02](UI_INTEGRATION_HOTFIX_TESTPLAN.md) bestanden. Materialsuche bestätigt, Fokus und Escape gemeinsam geprüft. Gestaltung und Funktion der UI-Integration einschließlich Hotfix abgenommen. Keine Wiederholungen vorgesehen.

## 0.3.5.4 · Detailanpassungen nach Abnahme df82490

Gemeinsamer Editor ohne zweiten Edit-Schalter oder Sichtbarkeitszustand. Eingaben bleiben an Draft.Name und Draft.Data.Description gebunden. Validierung, Speichern und Entwurfsschutz unverändert. Projekt und Vorlage nutzen dieselbe einzeilige Beschriftung mit Ellipse und umbrochenem Tooltip. Nach Titel samt Status und Strukturangaben bleiben 16 logische Pixel Abstand. Unter 48 Pixeln Restbreite ist der Beschreibungstext nur per Tooltip verfügbar. Keine zusätzliche Höhe oder Änderung an Datenformaten.

Lokal 468 Checks erfolgreich. Die vier Prüfungen des entfallenen Schalters wurden durch vier Platzprüfungen und zwei Prüfungen zu geänderter und wiederhergestellter Beschreibung ersetzt. Lokaler API-Build, Paket und Manifest erfolgreich. Nächster Schritt SDK-Build und Veröffentlichung, danach ausschließlich [D-01](UI_INTEGRATION_DETAILS_TESTPLAN.md) durch den Nutzer.

[Release 0.3.5.4](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.4) vom 28.12.2026 · Kandidat 4be3415, Veröffentlichung 288d9f6. [Release-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52205853678) mit 468 erfolgreichen Checks, 0 Warnungen und 0 Fehlern. Paket und Manifest validiert. Öffentliches repo.json und latest.zip per SHA-256 gegen die veröffentlichten Artefakte geprüft. ZIP `5743FE74CC8025D047902E59DD406516012A8B8423492FB3D3AE995C1D2F4413`. Einmaliger Auslöser zurückgesetzt. Keine Ingame-Tests durch Work.

28.12.2026 · [D-01](UI_INTEGRATION_DETAILS_TESTPLAN.md) nutzerseitig bestanden mit Wunsch nach automatischem Zeilenumbruch im Kopf. Sporadischer Fokusverlust bei mehreren Fenstern gemeldet, darunter „Create Project“. Die Ursache bleibt offen.

## 0.3.5.5 · Beschreibungen im Kopf

Projekt und Vorlage teilen die vorhandene Restbreite und Kopfhöhe. Bis zu drei Zeilen mit 16 logischen Pixeln Zeilenabstand, Wortgrenzen und Rückfall auf vollständige Unicode-Textelemente. Der Renderer merkt sich die letzte Aufteilung je lebendem Text abhängig von Breite und Schriftmaßen. Kein Schreiben in Nutzerdaten. Tooltip und Priorität der Bedienelemente unverändert.

Lokal 477 Checks erfolgreich, darunter neun neue Umbruchprüfungen. API-Build, Paket und Manifest erfolgreich. Fokus nur untersucht, Ergebnis in [KNOWN_ISSUES](../history/KNOWN_ISSUES-0.3.9.1.md). Nach SDK-Prüfung und Veröffentlichung nur [D-02](UI_INTEGRATION_DETAILS_TESTPLAN.md#d-02) durch den Nutzer.

[Release 0.3.5.5](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.5.5) am 28.12.2026 · Kandidat 1c3d2de, Veröffentlichung daf4cc4. [GitHub-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52207498890) mit 477 bestandenen Checks, 0 Fehlern und 0 Warnungen. Paket und Manifest validiert. Öffentliche Downloads von repo.json und latest.zip per SHA-256 bestätigt. ZIP `447B5D7F766EDBCFED5FC5157AA7FED469FB4E8864ADF88E567A23BCCCB0B3DE`. Einmaliger Auslöser zurückgesetzt. Keine Ingame-Tests durch Work.

28.12.2026 · Nutzer bestätigt 0.3.5.5 einschließlich D-02. UI-Integration vollständig abgenommen. Keine offenen Testabläufe. Sporadischer Fokusverlust separat ungeklärt.
