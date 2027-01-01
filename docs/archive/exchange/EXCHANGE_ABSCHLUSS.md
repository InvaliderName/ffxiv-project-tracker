# Abschluss · Vorlagenaustausch 0.3.9.0 und 0.3.9.1

Die Library exportiert gespeicherte eigene Vorlagen sowie künftig vorhandene eingebaute Einträge über denselben Befehl. Der eingebaute Katalog bleibt leer. Die Kopierbestätigung folgt auf den Vergleich mit der Zwischenablage. Import direkt unter Vorlagen → Eigene mit DE/EN-Rückmeldungen. Kein neuer Editor oder Wechsel des Arbeitsbereichs.

[Format 1 und Grenzen](../../../ARCHITECTURE.md) · [Entwicklungsstand](EXCHANGE_PROGRESS.md) · [Nutzerabnahme EX-01, HF-01 und HF-02](EXCHANGE_TESTPLAN.md)

- Vollständige Definition inklusive Beschreibungen, Materialaufteilung, Manual-Steps, Custom Tasks, automatischen Zielen, Rollen, Gruppen und individuellen Anforderungen. Freitexte sind lesbar und können persönliche Angaben enthalten.
- Nur lokale neue Identitäten. Bestehende Projekte, Bindungen und Versionsreihen bleiben unangetastet. Unbekannte Typen, Katalogeinträge, ungültige Verweise und beschädigte Eingaben werden abgewiesen. Keine Migration und keine neuen Abhängigkeiten.
- 646 bestehende und 48 neue Prüfungen bestanden. Synthetischer Großtest mit zehn synchronisierten Instanzen, 80 Phasen und 560 Steps, erneutem Speichern, Export und unabhängigem Projekt. Negativfälle einschließlich Entpacklimit und Prüfung unveränderter Dateien. Lokale Kompilierung, ZIP und Manifest erfolgreich.
- [0.3.9.0 veröffentlicht](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.9.0) am 01.01.2027. [Releaseprüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53153260491) mit 694 bestandenen Prüfungen, null Warnungen und null Fehlern. Zusätzlich lokal 24 isolierte ImGui-Trennertests erfolgreich. Öffentliches [Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json) und [ZIP](https://github.com/InvaliderName/ffxiv-project-tracker/releases/download/v0.3.9.0/latest.zip) identisch mit den Release-Artefakten laut SHA-256. Paket `633C890052F1362129A86A2701DA7A212FE9DEC3D026667D3E12BAC07B04F343`. EX-01 am 01.01.2027 nutzerseitig vollständig bestanden (6/6). Keine Ingame-Tests durch Work.

## Separate UI-Befunde aus 0.3.9.0

- UI-01 · Nach Export oder fehlerhaftem Import blieb die Rückmeldung bis „Dismiss“ sichtbar.
- UI-02 · Bei mehreren geöffneten Fenstern erschien dieselbe Rückmeldung in jedem Fenster.

Die fachliche Abnahme von Import und Export ist abgeschlossen.

## 0.3.9.1 · Korrektur der Benachrichtigungen

UI-01 entstand durch das dauerhaft gesetzte Feld `notice` ohne Ablaufzeit. UI-02 entstand, weil jedes ungesperrte Tracker-Fenster dieses Feld im gemeinsamen Zeichenpfad ausgab. Nur der Vorlagenaustausch übergibt das Ergebnis jetzt einmal pro Aktion an Dalamud. Erfolgs- und Fehlertypen bleiben unterscheidbar. Zehn Sekunden Laufzeit ohne Hover-Verlängerung, vorzeitiges Schließen möglich. Austauschformat 1, Validierung, Speicherung und andere Fensterhinweise unverändert.

Lokal 694 bestehende Prüfungen bestanden. `tests/ExchangeNotifications.ps1` prüft zusätzlich am kompilierten Plugin 11 Ergebnisse in je zwei Sprachen auf Inhalt, Typ, Dauer und Schließbarkeit sowie im Quellcode beide Auslösestellen. Erfolgreich mit API 15.0.5.0. ZIP und Manifest lokal validiert.

[0.3.9.1 veröffentlicht](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.9.1) am 01.01.2027. [Releaseprüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53156794634) mit 694 bestandenen Prüfungen, null Warnungen und null Fehlern. Öffentliches [Manifest](https://github.com/InvaliderName/ffxiv-project-tracker/releases/latest/download/repo.json) und [ZIP](https://github.com/InvaliderName/ffxiv-project-tracker/releases/download/v0.3.9.1/latest.zip) stimmen per SHA-256 mit den geprüften Artefakten überein. ZIP-Prüfsumme `32729F3272BB76D80DE8673B4BFF7824A18B22CC6274CB6662427176ED139DA7`.

## Abschließende Nutzerabnahme · 01.01.2027

Nach EX-01 mit sechs bestandenen fachlichen Schritten hat der Nutzer auch HF-01 und HF-02 ingame ohne Abweichungen bestanden. Bei mehreren geöffneten Pluginfenstern erschienen Exportbestätigung und Importfehler jeweils einmal und verschwanden nach ungefähr zehn Sekunden automatisch.

**Project Tracker 0.3.9.1 ist technisch geprüft und im vereinbarten Umfang vollständig nutzerseitig abgenommen.** Die aktive Feature-Entwicklung pausiert auf unbestimmte Zeit. Alle weiteren Vorhaben bleiben in der [Roadmap](../../../ROADMAP.md) erhalten.
