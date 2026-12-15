# Prüfstand und bekannte Einschränkungen

## Lokal geprüft (erster Stand)

Windows, Dalamud 15.0.4.3, Referenz Allagan Tools 1.15.1.1. Roslyn-Kompilierung gegen lokale .NET-10- und Dalamud-Assemblies. 28 synthetische Kernprüfungen bestanden. Paketinhalt, Assembly-Versionen und JSON lokal geprüft. Dies ist kein SDK-/Actions-Lauf und kein Nachweis des Verhaltens im Spiel.

## GitHub Actions

[Build 5](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49479338343) für 0.1.0.1 bestanden. 42 Prüfungen, keine Compilerwarnungen oder Fehler. ZIP und Manifest nach Veröffentlichung per Hashvergleich bestätigt.

[Build 3](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/49476606521) unter Windows mit .NET SDK 10.0.405, Dalamud.NET.Sdk 15.0.0 und Dalamud 15.0.4.3. 36 synthetische Prüfungen bestanden, Build ohne Compilerwarnungen und Fehler. Paket und Manifest validiert. Keine Aussage über die tatsächliche IPC im Spiel.

## Offen


- Öffentliche Downloads von repo.json und latest.zip per SHA-256 im Release-Job bestätigt. Custom Repository für die installierte Version bestätigt. Datenerhalt über ein Update noch offen. Lokales .NET SDK fehlt.
- Owner erscheinen als IDs. Nur erfasste Quellen des aktiven Charakters werden summiert. Eine noch nie erfasste Quelle fehlt in der Liste. Verfügbarkeit und Entnahmerechte in der FC sind nicht geprüft.
- Leerantworten oder dauerhaft entfernte bisherige Lager können den Cache auf Cached halten. Echte Owner-Wechsel und leere Lager im Spiel prüfen. Keine automatische Löschung. Dateien vorher sichern.
- Numerisches IPC-Format ohne explizite Versionskennung. Nach Allagan-Tools-Updates erneut mit bekannten Beständen vergleichen. Gleichzeitige Umlagerungen können bis zur Folgeabfrage sichtbar sein.
- Last beim ersten Aufbau der lokalen Itemliste und bei vielen Ownern im Spiel prüfen. Bei defekter Hauptdatei und ebenfalls ungültiger Sicherung ist ein neuer erfolgreicher Abruf nötig.

## Ingame-Abnahme – teilweise bestätigt

Am 15.12.2026 bestätigte Dalamud das Update auf 0.1.0.1. Erster erfolgreicher Abruf nach dem Slotfehler in 0.1.0.0. Itemauswahl und Mengen der Anzeige stimmen mit den lokalen Dateien überein. Inventar, beide Saddlebags, Retainer, FC-Truhe und Kristalle erscheinen als Quellen. Bei einer Kristallsorte stimmen alle positiven Einzelmengen und die Summe mit Allagan Tools überein. Für die Saddlebags fehlt der Mengenvergleich. Alle nicht ausdrücklich bestätigten Prüfungen bleiben offen.

| Test | Erwartung |
|---|---|
| Start mit Allagan Tools | Bestätigt für 0.1.0.1 – verbunden und Current |
| Start ohne Anbieter und ohne Cache | Platzhalter statt Null und verständliche Meldung |
| Deaktivieren im Betrieb | Bestätigt – Wechsel auf Cached, Bestand erhalten, Itemwechsel im Cache möglich |
| Plugin oder Spiel ohne Anbieter neu starten | Bestätigt nach Spielneustart mit deaktiviertem Allagan Tools – Cached, Itemauswahl, Abrufzeit, Summe und Einzelmengen unverändert |
| Anbieter wieder aktivieren | Bestätigt – ohne manuellen Abruf von Cached auf Current gewechselt, neuer Zeitstempel bei unveränderten Einzelmengen und gleicher Summe |
| Neustart ohne Cache mit Anbieter | Erster gültiger Abruf erzeugt Bestand |
| Item erhalten, dann entfernen | Passende Zu- und Abnahme nach Aktualisierung |
| Stapel zum Retainer verschieben und zurück | Hinweg für Kristalle im Cache bestätigt. Abgang und Zugang gleich groß, Gesamtbestand unverändert. Automatische Aktualisierung vom Nutzer bestätigt. Rückweg offen. |
| Mehrmals aktualisieren, Stapel aufteilen | Keine doppelten Mengen |
| HQ und NQ vergleichen | Bestätigt nach Qualitätsreduktion und Umverteilung. Beide Teilmengen und Summe stimmen über drei Quellen hinweg. |
| Beide Saddlebags separat öffnen | Richtige Zuordnung, Premium nur sofern verfügbar |
| FC-Truhe öffnen | Bestätigt – die im Spielprotokoll belegte HQ-Einlagerung erscheint einmal beim FC-Owner und einmal in der Gesamtsumme. |
| Charakter wechseln und zurück | Ingame mangels Zweitcharakter nicht durchführbar. Charaktertrennung nur automatisiert geprüft. |
| Aktualisieren anklicken | Neuer Zeitstempel bei Erfolg, alter Stand bei Fehler |
| Plugin aktualisieren | Versionswechsel bestätigt. Offen bleibt, ob Itemauswahl und Cache erhalten bleiben und nur eine Installation aktiv ist |

Ohne Cache mit einem bisher ungenutzten Charakter testen. Vor dem Update ausgewähltes Item und Mengen notieren. Für den Cache-Test nach dem Update Allagan Tools zunächst deaktiviert lassen.
