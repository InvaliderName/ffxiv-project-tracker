# Project Tracker UI Lab · 0.1.0.0

Eigenständige native Designprobe ohne Abhängigkeit zum Tracker. Keine Erweiterung der Phase 3.2. Die eigene Assembly und das lokale Pluginmanifest erlauben paralleles Laden. Keine zweite Installation des produktiven Trackers. Keine Nutzerdaten oder HTML-Dateien im Paket.

## Lokal prüfen

Mit Dalamud API 15 und .NET 10 im Repository:

```powershell
dotnet build src/ProjectTrackerUiLab -c Release -o artifacts/UiLab
./build/UiLab.ps1
```

ProjectTrackerUiLab.dll und ProjectTrackerUiLab.json zusammen in einem eigenen Ordner belassen. Über den Dev-Plugin-Pfad in Dalamud laden und mit /ptui öffnen. Zum Entfernen das Lab entladen und nur diesen Pfad entfernen.

## Designvergleich

Ausgangspunkt ist die genehmigte HTML-Designsprache mit dem Seitenleistenentwurf. Die Daten sind statische Beispiele. Neuladen verwirft alle Änderungen. Die Gruppennamen sind Beispiele, keine produktive Synchronisierung. Unter Projects sind Fortschrittswerte illustrativ.

| Fall | Prüfung | Erwartung | Ingame |
|---|---|---|---|
| L1 | Neben dem Tracker laden, /ptui und /ptracker getrennt öffnen | Zwei unabhängige Fenster | Offen |
| L2 | Presets bei 700, 1050 und 1170 logischen Pixeln vergleichen | Namensauswahl bzw. schmalere Instanzkarten, lesbare Badges, eigenständig scrollende Listen | Offen |
| L3 | Gruppenfeld anklicken, filtern, Mitglied wechseln, lösen, rückgängig machen | Nur flüchtige Ansicht ändert sich | Offen |
| L4 | Projects, Settings und Diagnostics aufrufen, Sprache wechseln, Lab entladen | Navigation und ursprünglicher Tracker bleiben verwendbar | Offen |

Lokales Prüfergebnis · Assembly und Paket validiert. Temporäre native ImGui-Probe mit Testschrift und simulierten Fensterbreiten 700, 1050, 1170, 1450. Je vier Tabs gerendert. Keine Prüfung im Spiel. Die Schrift und HUD-Skalierung des Nutzers können abweichen.

Die Instanzliste verwendet nur Namen und Untertitel. Je nach Inhaltsbreite sind 164 oder 125 logische Pixel reserviert. Bis einschließlich 890 übernimmt die Auswahl im Editor die Navigation. Auch die Mitgliederliste kommt ohne Jobkürzel aus.
