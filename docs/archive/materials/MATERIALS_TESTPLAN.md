# Project Tracker 0.3.8.0 · Manuelle Nutzerabnahme

**Nutzerseitig abgeschlossen · Rückmeldung vom 01.01.2027.** Der Ablauf bleibt als historischer Nachweis erhalten. Die vier UI-Befunde werden ausschließlich im [Hotfix-Testplan](MATERIALS_HOTFIX_TESTPLAN.md) nachgeprüft.

## M-01 · Bedarf einmal vorbereiten und Teilabschluss prüfen

1. Wenn vorhanden, das zurückgesetzte Testprojekt aus [Test 037](../tasks/FUNCTIONS_TESTPLAN.md) verwenden. Sonst über /ptracker → Bibliothek → Projekte → + Projekt zwei Instanzen A und B mit je einer Phase „Herstellung“ und in A einem Step „Läufe“ anlegen. Alles offen lassen. Im Projekteditor bei synchronisierten Elementen **Individuell** wählen.
2. Unter „Herstellung“ in A 60 und in B 30 desselben Materials (X, beliebige Qualität) verwenden. Vorhandene Mengen beibehalten. In A am Step über … → + Material → Phasenmaterial 30 von X zuweisen. Ein zweites Material Y mit Menge 2 nur diesem Step über „Alle Gegenstände“ hinzufügen. Im Phasenbedarf muss Y genau einmal mit Menge 2 stehen. Unter Projekteinstellungen → Allgemein · Inventarquellen den manuellen Bestand wählen, übernehmen und speichern.
3. Materialien → Zurücksetzen für die Filter. Bei X über Bearbeiten (schmal ggf. …) NQ 35 und HQ 5, bei Y 2 und 0 setzen. X zeigt **40 (0) / 90 · 44 %**, 50 fehlen. Y ist vollständig gelb. Step und Phase bleiben offen.
4. Im Fortschritt nur „Läufe“ abschließen, ggf. offene Testaufgaben bestätigen. Jetzt zeigt X **70 (30) / 90 · 78 %** und 20 fehlend. Y bleibt sichtbar, vollständig grün mit **2 (2) / 2 · 100 %**.
5. Balken X überfahren, Fenster kurz schmal ziehen. Der Tooltip zeigt dieselben Summen. In A sind 30 am Step abgeschlossen und 30 unverteilte Einheiten durch Bestand gedeckt. B hat 10 von 30 zugeteilt. Die Kurzform bleibt im Balken, die vollständigen Zahlen stehen im Tooltip.

## M-02 · Filtern und Quellen am selben Stand wechseln

1. Nach Gesamtbedarf auf- und absteigend sortieren. X und Y wechseln die Reihenfolge. Filter Fehlmenge > 0, Gesamtbedarf = 90, Deckung = 70 und Deckung % = 78 kombinieren. Nur X bleibt. Filter zurücksetzen.
2. Bei X „Als unbekannt markieren“. Erwartet sind **? (30) / 90 · ? %**, 30 grün, Rest grau, Fehlmenge unbekannt. 0/0 speichern. Jetzt sind 60 rot. Wieder 35/5 speichern.
3. Quelle auf **Automatisch · Allagan Tools** wechseln, übernehmen und speichern. Die 30 erledigten Einheiten bleiben. Nur der automatische Bestand zählt. Ohne verlässliche Quelle ist der Rest grau. Y bleibt unabhängig davon grün. Falls keine aktuellen oder zwischengespeicherten Werte verfügbar sind, die Prüfung der tatsächlichen automatischen Zuteilung als ungeprüft melden.
4. Zurück auf manuell wechseln und speichern. X zeigt wieder 70 einschließlich 30 erledigter Einheiten. „Läufe“ wieder öffnen. X zeigt 40 von 90, Y wieder vollständig gelb. Keine manuelle Menge wurde abgebucht. Testprojekt zur weiteren Verwendung behalten oder nur den zusätzlich angelegten Teststand entfernen.

| ID | Nutzerprüfung | Datum und Ist | Fehler oder UX-Hinweise |
|---|---|---|---|
| M-01 | Fachlich bestanden | 01.01.2027 · Fortschritt, Mengen und Herkunft nutzerseitig bestätigt. | UI-01 bis UI-04 separat erfasst. |
| M-02 | Fachlich bestanden mit Einschränkung | 01.01.2027 · Filter, Quellenwechsel, unbekannter manueller Bestand und übrige Schritte bestätigt. | Bei automatischer Erfassung lag Current mit bekanntem Nullbestand vor. Rot war korrekt. Ein unbekannter automatischer Bestand wurde nicht separat bestätigt. |

Keine offenen fachlichen Nachtests. Die Einschränkung betrifft nur die erreichte Testkonstellation.
