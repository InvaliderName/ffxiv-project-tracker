# Technischer Abschluss · Vorlagenaustausch 0.3.9.0

Die Library exportiert gespeicherte eigene Vorlagen sowie künftig vorhandene eingebaute Einträge über denselben Befehl. Der eingebaute Katalog bleibt leer. Die Kopierbestätigung folgt auf den Vergleich mit der Zwischenablage. Import direkt unter Vorlagen → Eigene mit DE/EN-Rückmeldungen. Kein neuer Editor oder Wechsel des Arbeitsbereichs.

[Format 1 und Grenzen](ARCHITECTURE.md) · [Entwicklungsstand](EXCHANGE_PROGRESS.md) · [Nutzerprüfung EX-01](EXCHANGE_TESTPLAN.md)

- Vollständige Definition inklusive Beschreibungen, Materialaufteilung, Manual-Steps, Custom Tasks, automatischen Zielen, Rollen, Gruppen und individuellen Anforderungen. Freitexte sind lesbar und können persönliche Angaben enthalten.
- Nur lokale neue Identitäten. Bestehende Projekte, Bindungen und Versionsreihen bleiben unangetastet. Unbekannte Typen, Katalogeinträge, ungültige Verweise und beschädigte Eingaben werden abgewiesen. Keine Migration und keine neuen Abhängigkeiten.
- 646 bestehende und 48 neue Prüfungen bestanden. Synthetischer Großtest mit zehn synchronisierten Instanzen, 80 Phasen und 560 Steps, erneutem Speichern, Export und unabhängigem Projekt. Negativfälle einschließlich Entpacklimit und Prüfung unveränderter Dateien. Lokale Kompilierung, ZIP und Manifest erfolgreich.
- Veröffentlichung und SDK-Prüfung werden nachgetragen. Nutzerabnahme offen. Keine Ingame-Tests durch Work.
