# Phase 3.2 · Manueller Testplan

Nur nach Freigabe und Veröffentlichung von 0.3.2.0. Vor dem Update sichern. Durchführung gemeinsam, manuell oder mit freigegebenem Computer Use. Keine Spielautomatisierung, kein echtes Zodiac-Preset. Nach jedem Block anhalten, berichten und nächste Freigabe abwarten.

## Gemeinsame Voraussetzungen und Wiederherstellung

Block 1 benötigt eine freigegebene ältere Testdatei und den bisherigen Clientstand. Alle weiteren Fälle setzen erfolgreiches Update voraus. Bei fehlenden Voraussetzungen als blockiert erfassen. Je Fall frische Kopie mit Präfix P32 und ID verwenden. Automatik aus. Für Mengenfälle Phase falls erforderlich vorher auf 150 setzen, außer beim Test der automatischen Ergänzung. Ohne Angabe gilt S. Nach Prüfung Entwurf verwerfen oder Testkopie getrennt behalten, Sprache, Layout und Fenster zurückstellen. Keine Originale überschreiben. Bei Ladefehler abbrechen und Wiederherstellung aus Sicherung separat abstimmen.

- S als leeres Projekt mit PLD, WAR, DRG erstellen. In Project Settings alle drei der gleichen Instanzgruppe zuweisen, übernehmen. Dann in PLD Zodiac und darunter Weapon + Materia erstellen. Gleiche Phasen- und Stepgruppen prüfen und speichern. Für Waffen je eine unterschiedliche handelbare Waffe, zwei verschiedene Materia und Onyx verwenden. Für Qualitätswechsel einen HQ-fähigen Rohstoff wählen.
- L separat mit zehn leeren Jobinstanzen in einer Gruppe anlegen. Über die erste acht Phasen mit je sieben Steps anlegen. Gleiche lange Stepnamen in verschiedenen Phasen verwenden, innerhalb der Phase durchnummerieren. 80 Phasen, 560 Steps, 56 Stepgruppen prüfen. In der ersten Phase Onyx gemeinsam und pro Job unterschiedliche Waffen und Materia individuell anlegen. Nur ersten PLD-Step manuell abschließen.

## Block 1 · Update und Sicherheit

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 1.1 | Update | Vor dem Update Versionsstand, Testprojekt, Fortschritt, Vorlagenanzahl, Quellen und Cachezustand dokumentieren. Bei beendetem Client vollständige Sicherung prüfen. Nach Veröffentlichung regulär über Dalamud aktualisieren. | 0.3.2.0, gleicher Kanal und Datenbestand, keine Ladefehler. |
| 1.2 | Altbestand | Freigegebenes Alt-Testprojekt öffnen, gruppierte gemeinsame Zeile prüfen, ohne Speichern schließen, Plugin neu laden. | Kein Reset, identische Fortschritte und Zuordnungen, alte Zeile gemeinsam. |

## Block 2 · Struktur

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 2.1 | Text | Im Muster S Phase und Step samt Beschreibung ändern, PLD umbenennen und beschreiben. | Nur Phase und Step ändern sich überall. |
| 2.2 | Spätes Verbinden | WAR-Step lösen, anders benennen und erneut zuordnen. Danach PLD-Step umbenennen. | Beim Beitritt bleibt der Unterschied, erst die Änderung synchronisiert. |
| 2.3 | Struktur und Fortschritt | Zweiten Step hinzufügen, sortieren, speichern. Nur PLD ersten Step abschließen. Zweiten Step entfernen und erneut speichern. | Gleiche Struktur, Abschluss nur bei PLD. |

## Block 3 · Anforderungen

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 3.1 | Jobbedarf | S mit individuellen Waffen und Materia direkt im Picker anlegen, Mengen ändern, eine Materia löschen. | Jeweils nur eigener Step und eigener Phasenbedarf, gelöschte Zuweisung bleibt unverteilte Phasenmenge. |
| 3.2 | Gemeinsam | In S Onyx gemeinsam auf Phase 150 und Step 100 setzen. WAR-Step lokal lösen. PLD auf 90 ändern und Stepzeile löschen. | DRG folgt PLD, WAR behält 100. Phasen bleiben 150. |
| 3.3 | Kollision | WAR hat individuell 20 Onyx im Step. Bei PLD 30 gemeinsam anlegen. Erst abbrechen, dann mit Bestätigung wiederholen. | Abbruch ändert nichts, anschließend 30/20/30. |
| 3.4 | Wiederverbinden | 30 gemeinsam anlegen, PLD lösen und auf 40 erhöhen, erneut verbinden. Abbrechen und wiederholen. | Vergleich 30 und 40, Ersatz erst nach Bestätigung. Phasenlimits separat prüfen. |
| 3.5 | Qualität | Individuell NQ zuweisen, auf HQ wechseln, Bedarf prüfen und über Phase erhöhen. Danach korrigieren. | Alter Bedarf unver­teilt, HQ nur lokal, Überverteilung verhindert Speichern, Fehler nach Korrektur weg. |
| 3.6 | Goals | Reittier auf Phase und Joblevel auf Step testen. Gemeinsam anlegen, WAR lösen, Schwelle ändern, PLD ändern und löschen. | Lokale Ausnahme unverändert, andere folgen. |

## Block 4 · Matrix

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 4.1 | Nummern | Je Ebene vier Gruppen anlegen und belegen. G2 löschen, weitere erstellen, alle löschen und neu anlegen. | G1–G3, dann G4, Neustart bei G1. Inhalte und verbleibende Mitglieder intakt. |
| 4.2 | Wechsel | In S zwei Gruppen belegen, Mitglied wechseln, abbrechen und bestätigen. Manage Group und Indikatoren vergleichen. | Gleiche Nummern und korrekte Pfade, keine rückwirkende Angleichung. |
| 4.3 | Sortierung | In L ein Mitglied lösen, Struktur und Gruppensortierung wechseln. | Gruppen numerisch zusammen, freie separat, Editorreihenfolge unverändert. |
| 4.4 | Fläche | L bei 650, 1050 und 1450 px Breite prüfen. Bereiche einzeln schließen, scrollen, Gruppe hinzufügen, Gruppenseite wechseln. | Flexible Höhe, fixe Köpfe und Namen, stabile Spalten, Plus erreichbar, Pfade lesbar. |

## Block 5 · Fusion und Vorlagen

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 5.1 | Fusion | In S Phasen zunächst lösen, 120 bzw. 150 Onyx und lokale Waffen anlegen, wieder gruppieren. Fusion über Gruppenmenü mit beiden Lösungen prüfen. | Gemeinsame Werte wählbar, lokale Waffen bleiben, Abbruch unverändert. |
| 5.2 | Drei Wege | S als Vorlage sichern, verknüpft starten. Dieselbe Zeile lokal entkoppeln und in Vorlage Menge ändern. Vergleich abbrechen und lokale Variante übernehmen. | Konflikt verständlich, lokale Wahl bleibt beim Neuladen. |
| 5.3 | Kopien | S mit lokalen Zeilen als Instanz und als Projekt duplizieren, Testkopie zurücksetzen. | Lokale Zeilen bleiben, Reset betrifft nur Fortschritt der Kopie. |

## Block 6 · Darstellung und Bestand

| ID | Funktion | Schritte und Daten | Ziel und Soll |
|---|---|---|---|
| 6.1 | Layout | S in Hybrid, Hierarchie und Abschnitten jeweils im Projekt- und Vorlageneditor auf DE und EN prüfen. Mengen, Tooltip, Beschaffung und Scope bedienen. | Lesbare Symbole, eindeutige Texte, keine abgeschnittenen Aktionen. |
| 6.2 | Persistenz | L speichern und Client nach Freigabe neu starten. Gruppenmitglieder, individuelle Mengen, Fortschritt und Quellen mit vorherigem Stand abgleichen. | Keine Verluste oder Übertragung. |

Ist, Hinweise und Abweichungen je ID in PHASE_3_2_TESTSTATUS.md. Keine privaten Daten ins Repository.
