# Nutzerabnahme · Vorlagenaustausch

## 0.3.9.1 · Benachrichtigungen abgeschlossen

Am 01.01.2027 nutzerseitig ingame mit mehreren gleichzeitig geöffneten Pluginfenstern geprüft. Beide Prüfungen bestanden, keine Abweichungen.

- **HF-01 · Exportbestätigung · bestanden** — Nach dem Export einer Vorlage erschien die Bestätigung genau einmal und verschwand nach ungefähr zehn Sekunden automatisch.
- **HF-02 · Importfehler · bestanden** — Beim Import eines ungültigen Strings erschien die Fehlermeldung genau einmal und verschwand nach ungefähr zehn Sekunden automatisch.

Damit sind UI-01 und UI-02 behoben und bestätigt. Es stehen keine weiteren Prüfungen aus.

## 0.3.9.0 · Abgeschlossen

**EX-01 · Vorlagenaustausch · bestanden, nutzerseitig ingame geprüft am 01.01.2027.** Ein vorhandenes komplexes Testpreset genügt. Die Zwischenablage wird ersetzt. Keine Änderungen am Original erforderlich.

1. **Bestanden** · Unter Bibliothek → Vorlagen → Eigene das gespeicherte Testpreset rechts anklicken und „In Zwischenablage exportieren“ wählen. Kopierbestätigung prüfen.
2. **Bestanden** · Direkt „Aus Zwischenablage importieren“ anklicken. Eine neue eigene Vorlage mit Namenszusatz erscheint ohne Ordner. Das Original bleibt erhalten.
3. **Bestanden** · Kopie öffnen und Reihenfolge, Beschreibung, Materialverteilung und Qualität sowie vorhandene Aufgaben, Zielmengen, automatische Abschlüsse, Gruppen und individuelle Ausnahmen mit dem Original vergleichen.
4. **Bestanden** · Über Rechtsklick auf die Kopie „Projekt erstellen“ wählen. Als Testprojekt speichern und prüfen, dass die übernommene Struktur ohne fremde Fortschritte oder Bestände nutzbar ist.
5. **Bestanden** · Nur die importierte Vorlage umbenennen und eine Notiz ändern. Speichern und prüfen, dass Name und Notiz im Original unverändert sind.
6. **Bestanden** · Den ungültigen Text `ProjectTrackerPreset:1:!!!` kopieren und den Import wiederholen. Verständliche Fehlermeldung, kein zusätzlicher Eintrag und keine Änderung bestehender Daten. Optional zuerst das Testprojekt und dann die importierte Kopie löschen.

Alle sechs fachlichen Schritte in 0.3.9.0 bestanden. Keine Wiederholung vorgesehen. Unabhängig davon blieben die Meldungen bis zum Schließen stehen (UI-01) und erschienen in mehreren Fenstern (UI-02).
