# Project Tracker 0.3.6.1 · Navigation und Titelleiste

**Abgeschlossen am 28.12.2026.** Beide Abläufe wurden vom Nutzer ingame mit 0.3.6.1 geprüft und bestanden. Die folgenden Schritte dokumentieren die durchgeführte Abnahme. Keine Nachtests offen.

Ein Nutzerablauf nach dem Update. WS-01 bis WS-03 bleiben abgeschlossen. Mit /ptracker starten, ohne laufende Bearbeitung. Ein vorhandenes, nicht archiviertes Testprojekt und eine eigene Testvorlage genügen. Für die Rückkehr ins Hauptfenster ein noch nicht ausgelagertes Projekt nehmen. „Projekte immer in eigenen Fenstern öffnen“ bei Bedarf vorübergehend ausschalten und den alten Wert merken.

## HF-01 · Kontext und Entwurf behalten

1. Bibliothek → Projekte → Testprojekt. Im Arbeitsbereich eine Instanz wählen. Über Einstellungen → Arbeitsbereich und dann Diagnose → Arbeitsbereich zurückkehren. Dasselbe Projekt und dieselbe Instanz müssen ohne Neuauswahl erscheinen.
2. In Einstellungen die Bibliothek öffnen. Ohne Auswahl muss Einstellungen aktiv bleiben. Unter Vorlagen → Eigene eine Vorlage auswählen. Der Arbeitsbereich zeigt die Vorlage. Die Bibliothek bleibt nur bei aktivierter Offenhalteoption offen.
3. Vorlage bearbeiten und der Beschreibung vorübergehend „Test“ hinzufügen. Bibliothek öffnen. Der Vorlagenbereich muss wieder erscheinen, ohne Rückfrage oder Entwurfsverlust. Bibliothek schließen, Diagnose anklicken und die Rückfrage abbrechen. Die Änderung muss im Editor stehen. Erneut Diagnose wählen und verwerfen. Über Arbeitsbereich zur unveränderten Vorlage zurückkehren.
4. Über Bibliothek das Testprojekt öffnen und über das Symbol im Kopf auslagern. Im Hauptfenster Einstellungen öffnen und das Projekt erneut über die Bibliothek wählen. Das vorhandene Fenster erhält den Fokus. Keine zweite Kopie, Einstellungen bleiben aktiv.

## HF-02 · Trefferflächen am selben Projektfenster

Bei rechts benachbarten Buttons den Mauszeiger langsam in beiden Richtungen zwischen Pfeil und X bewegen. Jeweils knapp innerhalb der eigenen Hälfte prüfen. Der zum Mauszeiger passende Button soll hervorgehoben werden. Den Pfeil zum Einklappen und erneut zum Aufklappen anklicken. Zum Schluss das Fenster mit X schließen. Die Nachbaraktion darf nicht ausgelöst werden. Bei Abweichung Fenster, UI-Skalierung und Richtung notieren.

Ursprüngliche Fensteroption wiederherstellen und bei Bedarf das Projekt erneut auswählen. Keine gespeicherten Testdaten ändern oder löschen.

| ID | Status Nutzerprüfung | Datum und Ist | Abweichungen und Hinweise |
|---|---|---|---|
| HF-01 | Bestanden | 28.12.2026 · Navigation und Entwurfsschutz bestätigt. Die Rückfrage verhinderte den direkten Wechsel zur Diagnose bei ungespeicherten Änderungen. | Erwartetes Schutzverhalten. |
| HF-02 | Bestanden | 28.12.2026 · Schließen und Einklappen reagierten entsprechend der sichtbaren Mausposition. | Auffälligkeit aus WS-03 behoben. |
