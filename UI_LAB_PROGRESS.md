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
