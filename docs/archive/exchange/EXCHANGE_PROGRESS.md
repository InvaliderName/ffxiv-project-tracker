# Vorlagenaustausch · 0.3.9.0 und 0.3.9.1

- 7384fea · Materialabnahme abgeschlossen und Reihenfolge aktualisiert. Entwicklungspause erst nach Nutzerabnahme des Austauschs.
- Kern · [Format 1](../../../ARCHITECTURE.md) und unabhängige Importe über PresetStore. Lokal 694 Prüfungen erfolgreich, darunter 48 neue Prüfungen mit synthetischer Großvorlage (10 Instanzen, 80 Phasen, 560 Steps), Mehrfachimport, Wiederladen, Fehlern und Dateivergleich. Keine produktiven Daten verwendet.
- b7966f9 · Kern auch im [SDK-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53152863690) erfolgreich.
- Integration · Library-Aktionen für eigene und zukünftige eingebaute Vorlagen, Katalogprüfung und DE/EN. Lokal 694 Prüfungen, Kompilierung und Paketprüfung 0.3.9.0 erfolgreich. [EX-01](EXCHANGE_TESTPLAN.md) vorbereitet.
- 0b70fe0 · [SDK-Prüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53153102013) erfolgreich. c8f0603 · Einmalige Auslösung für diesen geprüften Stand. [Veröffentlichung und öffentliche Downloads bestätigt](EXCHANGE_ABSCHLUSS.md). Standardauslöser wiederhergestellt.
- 01.01.2027 · EX-01 nutzerseitig bestanden (6/6). UI-01 und UI-02 separat für den Hotfix erfasst.

- fe18415 · EX-01 dokumentiert. 0.3.9.1 nutzt für UI-01 und UI-02 native Benachrichtigungen. Lokale Kompilierung, 694 Prüfungen, zusätzlicher Meldungstest und Paketprüfung erfolgreich.
- ff42721 · [SDK-Build](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/53156641630) bestanden. 65ed5dd · [0.3.9.1 veröffentlicht und öffentliche Downloads verifiziert](EXCHANGE_ABSCHLUSS.md). Einmaliger Auslöser wieder entfernt.
- 01.01.2027 · [HF-01 und HF-02](EXCHANGE_TESTPLAN.md) nutzerseitig ohne Abweichungen bestanden. 0.3.9.1 vollständig im vereinbarten Umfang abgenommen. Die aktive Feature-Entwicklung pausiert auf unbestimmte Zeit.
