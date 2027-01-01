# Nutzerabnahme · Vorlagenaustausch

## 0.3.9.1 · Nur Benachrichtigungen

Hauptfenster und Bibliothek gleichzeitig geöffnet lassen, gegebenenfalls auch ein ausgelagertes Projektfenster. Bei beiden Schritten zwischen den Fenstern wechseln und die Meldung von selbst auslaufen lassen.

- **HF-01 · Exportbestätigung · offen** — Unter Bibliothek → Vorlagen → Eigene eine vorhandene Vorlage per Rechtsklick in die Zwischenablage exportieren. Die Erfolgsmeldung erscheint genau einmal, wiederholt sich beim Fensterwechsel nicht und verschwindet nach etwa zehn Sekunden.
- **HF-02 · Importfehler · offen** — Danach `ProjectTrackerPreset:1:!!!` kopieren und „Aus Zwischenablage importieren“ wählen. Die Fehlermeldung erscheint genau einmal, wiederholt sich beim Fensterwechsel nicht und verschwindet nach etwa zehn Sekunden.

## 0.3.9.0 · Abgeschlossen

**EX-01 · Vorlagenaustausch · bestanden, nutzerseitig ingame geprüft am 01.01.2027.** Ein vorhandenes komplexes Testpreset genügt. Die Zwischenablage wird ersetzt. Keine Änderungen am Original erforderlich.

1. Unter Bibliothek → Vorlagen → Eigene das gespeicherte Testpreset rechts anklicken und „In Zwischenablage exportieren“ wählen. Kopierbestätigung prüfen.
2. Direkt „Aus Zwischenablage importieren“ anklicken. Eine neue eigene Vorlage mit Namenszusatz erscheint ohne Ordner. Das Original bleibt erhalten.
3. Kopie öffnen und Reihenfolge, Beschreibung, Materialverteilung und Qualität sowie vorhandene Aufgaben, Zielmengen, automatische Abschlüsse, Gruppen und individuelle Ausnahmen mit dem Original vergleichen.
4. Über Rechtsklick auf die Kopie „Projekt erstellen“ wählen. Als Testprojekt speichern und prüfen, dass die übernommene Struktur ohne fremde Fortschritte oder Bestände nutzbar ist.
5. Nur die importierte Vorlage umbenennen und eine Notiz ändern. Speichern und prüfen, dass Name und Notiz im Original unverändert sind.
6. Den ungültigen Text `ProjectTrackerPreset:1:!!!` kopieren und den Import wiederholen. Verständliche Fehlermeldung, kein zusätzlicher Eintrag und keine Änderung bestehender Daten. Optional zuerst das Testprojekt und dann die importierte Kopie löschen.

Alle sechs fachlichen Schritte in 0.3.9.0 bestanden. Keine Wiederholung vorgesehen. Unabhängig davon blieben die Meldungen bis zum Schließen stehen (UI-01) und erschienen in mehreren Fenstern (UI-02).
