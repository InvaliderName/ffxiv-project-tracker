# Project Tracker 0.3.7.0 · Nutzerabnahme

**Abgeschlossen am 28.12.2026.** Der Nutzer hat alle vorgesehenen Schritte ingame erfolgreich durchgeführt. Keine Fehler oder Abweichungen gemeldet. Der folgende Ablauf dient der Dokumentation.

Ein Ablauf mit einer neuen Testvorlage und einem daraus erstellten Projekt. Keine echten Projektstände verwenden. Mit /ptracker starten. Für den Test ohne Anbieter den ursprünglichen Zustand von Allagan Tools notieren und das Plugin, falls aktiv, vor F-02 vorübergehend deaktivieren. Den vorhandenen Cache behalten. Bei fehlender Möglichkeit diesen Teil als ungeprüft melden.

## F-01 · Gemeinsame Definition, eigener Fortschritt

1. Bibliothek → Vorlagen → Eigene → + Vorlage. „Test 037“ nennen. Erste Instanz A nennen, B über + Instanz ergänzen. Am Gruppenfeld von A mit + Gruppe eine Gruppe erstellen. Bei B dieselbe Gruppe auswählen und zuweisen.
2. In A über … eine Phase „Herstellung“ und darin einen Step „Läufe“ anlegen. Über … → + Eigene Aufgabe an der Phase „Gespräch“ mit Ziel 1 und am Step „Durchläufe“ mit Beschreibung und Ziel 6 anlegen. Gemeinsam verwenden. Den Zähler über … → Bearbeiten auf 7 ändern. Beide Instanzen sollen dieselben Aufgaben zeigen.
3. Über … → + Item an der Phase in A **Individuell** wählen, ein beliebiges Material mit Qualität Any und Menge 60 hinzufügen. In B dasselbe Material individuell mit 30 hinzufügen. Keine Step-Zuweisung. Vorlage speichern und daraus ein Testprojekt erstellen. In dessen Projekteinstellungen „Manueller Bestand“ wählen, in den Entwurf übernehmen und Projekt speichern.
4. Im Fortschritt von A „Gespräch“ abhaken. „Durchläufe“ per + und − verändern, mit dem Haken abschließen und wieder öffnen. 3 eingeben und Enter drücken. Erwartet sind in A das erledigte Gespräch und 3/7, in B ein offenes Gespräch und 0/7. Eigene Aufgaben erscheinen nicht unter Materialien.

## F-02 · Bestand und Quellenwechsel am selben Projekt

1. Ohne Allagan Tools Materialien öffnen. Das Material zeigt unbekannten Bestand. Bearbeiten → NQ 0 und HQ 0 speichern. Jetzt fehlen 90. Anschließend NQ 35 und HQ 5 speichern. Erwartet sind 40/90 und 50 fehlend.
2. NQ 90 und HQ 0 speichern. Bei voller Deckung bleiben die Phasen offen und A behält 3/7. Wieder 35/5 eintragen.
3. Die Erfassung in den Projekteinstellungen auf Automatisch stellen, übernehmen und speichern. Ohne Anbieter gilt der vorhandene Cache oder unbekannt. Bei zuvor aktivem Allagan Tools dieses wieder aktivieren. Der automatische Stand darf keine manuellen Mengen hinzuaddieren. Wieder auf manuell stellen und speichern. Erwartet sind wieder 40/90 und 3/7.

## F-03 · Wiederladen und Reset zuletzt

1. Ohne offenen Entwurf Project Tracker neu laden und dasselbe Projekt wählen. Manueller Modus, NQ 35/HQ 5, Gespräch und getrennte Zähler müssen erhalten sein.
2. In der Bibliothek nur beim Testprojekt per Rechtsklick „Projekt zurücksetzen“ bestätigen. Gespräch und Zähler sind zurückgesetzt, der Bestand bleibt 40/90. Ursprünglichen Allagan-Tools-Zustand sicherstellen. Falls gewünscht erst jetzt Testprojekt und Testvorlage entfernen.

| ID | Status Nutzerprüfung | Datum und Ist | Abweichungen und Hinweise |
|---|---|---|---|
| F-01 | Bestanden | 28.12.2026 · Gemeinsame Aufgabendefinitionen und getrennter Fortschritt je Instanz bestätigt. | Keine Abweichung. |
| F-02 | Bestanden | 28.12.2026 · Unbekannter Bestand, Nullbestand, NQ/HQ, Deckung und Quellenwechsel ohne Vermischung bestätigt. | Keine Abweichung. |
| F-03 | Bestanden | 28.12.2026 · Daten nach dem Neuladen erhalten. Reset setzte die Aufgaben zurück und behielt den Bestand. | Keine Abweichung. |
