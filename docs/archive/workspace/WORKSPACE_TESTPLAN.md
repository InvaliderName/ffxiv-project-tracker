# Project Tracker 0.3.6.0 · Integrierte Bearbeitung und Bibliothek

Ein Nutzerablauf nach dem Update. Mit demselben Charakter und ohne offenen Entwurf über /ptracker starten. Ursprüngliche Fensteroptionen notieren, „Bibliothek offen lassen“ und automatisches Öffnen in separaten Fenstern zunächst ausschalten. Nur neue Testeinträge verwenden. Bei Namenskollisionen einen eigenen Zusatz verwenden. Jeder Abschnitt setzt den vorigen fort.

## WS-01 · Testdaten im Hauptfenster anlegen

1. Vorlagen → Eigene → + Vorlage. „WS Muster“ mit einer Instanz, einer Phase und einem Step anlegen und speichern. Die Bearbeitung erfolgt im selben Fenster. Die Vorlage ist anschließend auswählbar.
2. Aus der Vorlage ein Projekt „WS Eins“ erstellen. Bearbeiten, Beschreibung „Basis“ setzen, über das Strukturmenü ein Material hinzufügen und speichern. Der Picker soll vor dem Arbeitsbereich erscheinen und nach der Auswahl zur Bearbeitung zurückführen.
3. Über Projekte in der Bibliothek per Rechtsklick „WS Eins“ duplizieren. Original auswählen. Die Bibliothek schließt bei Auswahl, beide Einträge bleiben verfügbar.

## WS-02 · Wechsel mit Entwurf

1. „WS Eins“ bearbeiten und Beschreibung ändern. Projekte öffnen. Erst die Wahl der Kopie soll eine Rückfrage auslösen. Abbrechen und den geänderten Entwurf prüfen. Nochmals Kopie wählen und verwerfen. Jetzt erscheint die Kopie.
2. Kopie bearbeiten, Namen leeren, „WS Eins“ wählen und Speichern versuchen. Bei ungültigem Namen muss der Entwurf erhalten bleiben. Namen auf „WS Zwei“ korrigieren, bei Bedarf Ziel erneut wählen und speichern. Eventuelle Sicherungsfrage bestätigen.
3. „WS Eins“ muss weiterhin „Basis“ zeigen. „WS Zwei“ muss unter dem neuen Namen verfügbar sein. Keine doppelten Fenster oder nachträglichen Wechsel.

## WS-03 · Ordnung und Projektfenster behalten

1. In der Bibliothek „Bibliothek offen lassen“ aktivieren, + Ordner „WS Test“ anlegen. Beide Projekte hineinziehen, „WS Zwei“ über „WS Eins“ einsortieren. „WS Eins“ auswählen. Die Bibliothek bleibt offen.
2. „WS Eins“ über das Symbol im Kopf auslagern, dort bearbeiten und Beschreibung ändern. Denselben Eintrag erneut auswählen. Erwartet wird derselbe Entwurf im vorhandenen Projektfenster. Mit X schließen, erst abbrechen, dann erneut schließen und verwerfen.
3. In Einstellungen separate Projektfenster aktivieren. Jetzt auch Wiederherstellung einschalten. „WS Eins“ auswählen, ohne offenen Entwurf Plugin neu laden. Projektfenster, „Basis“, Ordnerreihenfolge und Optionen kontrollieren. Die Bibliothek bei Bedarf über /ptracker → Projekte öffnen.
4. Zum Schluss Testfenster schließen und ursprüngliche Optionen wiederherstellen. Nur „WS Test“ über Rechtsklick löschen. Beide Einträge müssen erhalten bleiben. Bei Bedarf beide Testprojekte und zuletzt „WS Muster“ entfernen.

| ID | Status Nutzerprüfung | Datum und Ist | Abweichungen und Hinweise |
|---|---|---|---|
| WS-01 | Bestanden | 28.12.2026 · Testdaten und integrierter Editor erfolgreich | Keine gemeldet |
| WS-02 | Bestanden mit Abweichung | 28.12.2026 · Entwurf erhalten, Name korrigiert und gespeichert | Bei leerem Namen erschien die Validierung bereits beim Zielwechsel. Abbruch möglich, kein Korrekturbedarf. |
| WS-03 | Abgeschlossen mit Auffälligkeit | 28.12.2026 · Library und Fenster abgenommen | An der Grenze von X und Einklappen wurde in beiden Richtungen gelegentlich der Nachbar hervorgehoben. Separater Untersuchungsbefund. |

0.3.6.0 nutzerseitig ingame geprüft und abgenommen. Historischer Ablauf ohne offene Nachtests.
