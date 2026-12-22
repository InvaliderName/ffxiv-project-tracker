# ImGuiLab-Integration

## A · Analyse und Übernahme

Basis Tracker bbdd1fc und [Lab 6722894](https://github.com/InvaliderName/ImGuiLab/blob/6722894fdac20a295f17d033ff5dbf3b444f89aa/src/ProjectTrackerUiLab/Preview.cs). Die ältere Vorschau im Tracker ist kein Upstream. Lab.cs übernimmt Konstanten, Skalierung, V, Color, Ink, Box, Line, Text inklusive Fettdruck, Hit, Button, Child, Same, Gap und Label mit interner Sichtbarkeit. Keine Laufzeitabhängigkeit. Bei künftigen Updates diese zusammenhängende Quellregion gegen den dokumentierten Commit vergleichen und Änderungen zuerst im Lab testen.

| Lab | Tracker und Grenze |
|---|---|
| Body, Draw | Visuals.Switcher, ProjectHeader und DrawEditor erhalten Titel, aktive Tabs und Summen aus echten Daten. |
| InstanceList, Editor, Row | ProjectPanel.Hierarchy behält Baum, drei Layouts, Zustand, Fortschritt, Auswahl und Divider. Jobs, Relics und Steps durch Modellfelder ersetzen. |
| Badge, Panel, Entry | Matrix.LinkWorkspace, LinkPanel behalten Zuordnung, Rückfragen und Fusion. Kein Import von Index, assigned, undo oder simulierten Mitgliedern. |
| Lab ohne Entsprechung | Controls, Materials, GoalRow, Cards, ReportView, Dialoge, Settings und Diagnostics brauchen vorhandene Fachaktionen. Speicherung, Inventar und Berechnung bleiben beim Tracker. |

Lokale Kompilierung und 362 Checks für den isolierten Import. B folgt mit den gemeinsamen Renderern. Ingame-Vergleich und Zwischenfreigabe vor C bis E. Keine Abnahme.


## B · Gemeinsame Oberfläche · 0.3.3.2

A auf main in c396a68. Aus Lab wurden Titelkarte, Listeneintrag, Zeilen, Gruppenbadge und Gruppeneintrag in LabComponents übernommen und mit den vorhandenen Tracker-Aktionen verbunden. Tabs verwenden die Lab-Buttons. Hybrid zeigt Instanzkopf und Suche über dem Baum. Alle Layouts verwenden dieselben Zeilen. Die Trennlinie aus Lab dient der Gliederung. Instanznamen mit Klammerzusatz werden zweizeilig aufgeteilt. Ein passendes Nummernpräfix entfällt nur bei der Darstellung des Steps. Die Namen bleiben gespeichert wie eingegeben.

### Lokale Gegenüberstellung, kein Ingame-Nachweis

Native ImGui-Zeichenlisten mit Ersatzschrift, 1050 × 780, Englisch, Direktwahl, erste Phase offen, gleich aufgebaute synthetische Daten. Keine Nutzerdaten. Originale Lab-Navigation und Testleiste gehören zum Lab-Fenster. Der separate Tracker-Editor braucht Speichern, Abbrechen, Automatik und Strukturaktionen. Kompakte Menüs und Rechtsklick bündeln Aktionen. Verschiebbare Trennung, echte Anforderungen, Zuordnung und Fortschrittsfelder benötigen eigenen Platz. Im Spiel Typografie, Auswahl, Hover, Abstand und Bedienbarkeit gesondert vergleichen.

![Lab-Referenz](docs/design/reference.png)

![Tracker-Editor](docs/design/editDirect.png)

### Technische Prüfung

Lokal mit .NET 10 und Dalamud API 15 kompiliert. 366 Checks inklusive vier neuer Prüfungen für Titelaufteilung und Nummern, Paketprüfung bestanden. Keine Modell-, Speicher- oder Berechnungsänderung. Temporärer Render-Test mit 10 Instanzen, 80 Phasen, 530 Steps, drei Layouts, Projekt und Editor, drei Gruppenmodi und 650/1050/1450 px ergab 54 Kombinationen ohne Ausnahme. Beide Teiler im simulierten Eingabetest gezogen, Speicherung und Rücksetzen geprüft. Keine Aussage zu allen Interaktionen.

Orientierungswerte für CPU-Zeit je Frame über fünf Frames nach drei Aufwärmframes bei 1050 px mit vollständig geöffnetem Testpreset und Seitenleiste. Hybrid 1,47 ms, Hierarchy 4,90 ms, Sections 6,11 ms. Hierarchy mit Popover in einer Stichprobe bis 13 ms. Ohne Spiel, Inventar und GPU. Die kurze Stichprobe erlaubt keine belastbare Performanceabnahme.

Stand vor Testveröffentlichung. [Ingame-Block 1](UI_LAB_TESTPLAN.md) und gestalterische Zwischenfreigabe offen. C bis E einschließlich Detailintegration der Anforderungen, weiterer Dialoge und Abschlussbericht folgen erst nach Freigabe.
