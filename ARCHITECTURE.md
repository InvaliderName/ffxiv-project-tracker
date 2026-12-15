# Architektur und Entscheidungen

## Implementiert in Phase 1

ProjectTracker bindet Dalamud API 15 an. Plugin steuert Lebenszyklus, Framework-Takt und Settings. Diagnostics zeigt Bestände und sucht über Lumina in der Clientsprache. AllaganTools kapselt sämtliche Aufrufe. ProjectTracker.Core enthält nur .NET-10-Code für Decoder, Snapshot, Cache und InventorySession. Die Konsolentests nutzen synthetische Slots. Es gibt keine Abhängigkeit von einer installierten InventoryTools-DLL.

### Öffentliche IPC

[InventoryTools 1.15.1.1](https://github.com/Critical-Impact/InventoryTools/blob/ad1ff01fede1848dfcd05b76a9ae13b0760d1222/InventoryTools/IPC/IPCService.cs) und [ToNumeric](https://github.com/Critical-Impact/CriticalCommonLib/blob/420f6880b16497a6d6356f6dbeda963364e4d5ef/Models/InventoryItem.cs) bilden die Referenz. Alle Kanäle haben das Präfix AllaganTools.

- IsInitialized und HasFunction maximal einmal pro Sekunde im Normalbetrieb prüfen. CurrentCharacter vor und nach dem Abruf mit IPlayerState.ContentId abgleichen.
- GetCharactersOwnedByActive(true) liefert die Owner. GetCharacterItems je eindeutiger ID aufrufen. Bei geänderter Owner-Menge den gesamten Abruf verwerfen.
- ItemAdded, ItemRemoved und RetainerChanged markieren einen Abruf nach 750 ms. Keine Bestandsänderung aus Event-Deltas ableiten. Mindestens zwei Sekunden zwischen automatischen erfolgreichen Vollabfragen, Sicherheitsabfrage nach 30 Sekunden, bei Fehlern fünf Sekunden Pause. Manueller Abruf über das Fenster.
- Numerische Datensätze ab 25 Feldern. Item 2, Menge 3, HQ-Bit in 6, sortierter Container 20, Kategorie 21, Slot 22 und Owner 23. Schlüssel aus Owner, Container und Slot. Gleiche Wiederholungen ignorieren, Konflikte ablehnen. 64-Bit-Summen. Kategorien 1, 2, 3, 4, 8 und 13. Markt, Ausrüstung, Housing und andere bekannte Kategorien auslassen.
- [FillSlots](https://github.com/Critical-Impact/CriticalCommonLib/blob/420f6880b16497a6d6356f6dbeda963364e4d5ef/Models/Inventory.cs) erzeugt leere Platzhalter ohne Owner. Sind Owner, Item und Menge gleichzeitig null, zählt die Zeile weder als Bestand noch als Nachweis einer Quelle. Für alle übrigen berücksichtigten Slots bleibt der exakte Owner-Abgleich Pflicht.
- Fehler, unbekannte Formate, leere Antworten, fehlende bisherige Quellen und widersprüchliche IDs verhindern eine neue Momentaufnahme. Fehlende Daten bleiben als Platzhalter sichtbar. Current gilt nach erfolgreichem Abruf und Speicherung, Cached bei Ausfall oder nach Neustart bis zur nächsten erfolgreichen Abfrage. Keine eigene Altersbewertung der Allagan-Tools-Daten.

### Anzeige der Lagerorte

In Phase 1 bleiben Owner-IDs für die Diagnose erhalten. Die Namensauflösung entfällt. Für die spätere Materialübersicht zählen Bedarf, verfügbarer Bestand und Fehlmenge. Detaillierte Lagerorte mit Namen zeigt Allagan Tools.

### Speicherung und Auslieferung

Ein InternalName ProjectTracker. Dalamud speichert Settings Version 1 mit SelectedItem. Im selben Plugin-Konfigurationsbereich stehen inventory-{ContentId}.json mit Schema 1, Charakter-ID, UTC-Abrufzeit, Quellen (Owner, Kategorie) und aggregierten Zeilen (Quelle, Item-ID, NQ, HQ). Temporäre Datei im selben Ordner, atomarer Austausch mit .bak. Bei fehlender oder beschädigter Hauptdatei wird eine gültige Sicherung desselben Charakters als Cached geladen. Beschädigte Dateien werden vor Wiederherstellung separat aufbewahrt. Ein Charakterwechsel entfernt sofort die alte Ansicht. Die Diagnose aggregiert nie über mehrere eingeloggte Charaktere hinweg.

Ein Versionswert in Directory.Build.props, ein Paket und ein öffentliches repo.json aus dem aktuellen Release. ZIP-Links enthalten den konkreten Tag. GitHub Actions prüft Build und Paket, nach dem freigegebenen Ersttest erfordern alle Veröffentlichungen einen manuellen Start auf main mit exakt passender Versionsnummer. Keine Konfigurationsdateien im ZIP.

## Beschlossen für spätere Phasen, noch nicht implementiert

### Presets und Fortschritt

Built-in und Custom verwenden dasselbe Modell mit stabilen IDs, separaten Schema- und Inhaltsversionen. Projekte speichern Name, individuelle Auswahl der Instanzen, referenzierte Vorlagenversion mit unveränderlicher Strukturkopie, Quellen, Einstellungen, Zustand und manuellen Fortschritt getrennt von den Vorlagen. Bedarf kann je Instanz unterschiedlich sein.

Pro Instanz, Phase, konkreter Item-ID und Qualitätsregel (HQ, NQ, beliebig) bestimmt allein die Phase den Gesamtbedarf. Steps sind optional, dürfen ohne Items existieren und verteilen diesen Bedarf. Beispiel 90 Cobalt Ingot mit drei Steps zu je 30 ergibt insgesamt 90. Eine geringere Verteilung ist gültig. Mehr als 90 verhindert das Speichern.

Offene Phase = Gesamtbedarf minus Zuordnungen abgeschlossener Steps. Geschlossene Phase = null Rest und alle Steps geschlossen. Nur bei vorhandenen, vollständig erledigten Steps mit vollständiger Abdeckung ist ein automatischer Phasenabschluss möglich. Unverteilter Rest bleibt sonst offen. Phasen und Steps jederzeit wieder öffnen und korrigieren können. Inventarbewegungen ändern niemals Fortschritt. Bei der Bestandszuweisung exklusive Qualitätsanforderungen zuerst bedienen und denselben Bestand innerhalb der Berechnung nur einmal verwenden.

### Editor und Suche

Add Phase, Add Item, Add Step, Add Item to Step, Bearbeiten, Löschen und Sortieren. Phase Items durchsucht vorhandene Anforderungen, All Items den gesamten Itemkatalog. Neue Step-Items bei fehlender Phasenanforderung einmalig mit gleicher Menge ergänzen. Eine bestehende Menge nie automatisch erhöhen. Beim Löschen von Steps oder Step-Items den Phasenbedarf beibehalten.

Groß-/Kleinschreibung ignorieren. Normale Suche und Wildcards wie Book of *, * Ingot, Lump of * Wood und *Kukuru*. Mehrfachauswahl mit gemeinsamer oder individueller Menge, gesammelt hinzufügen, optional ein Step je Item. Ausschließlich konkrete IDs und Mengen speichern.

Entwurf vom gespeicherten Stand trennen. Ungültige Zwischenstände zulassen. Beim Speichern alle Fehler mit Phase, Item, Qualität und Mengen gesammelt melden, Entwurf erhalten und letzten gültigen Stand unangetastet lassen.

Eine zentrale Berechnung liefert Validierung, Tooltips und Live-Farben je Item sowie aggregiert für eingeklappte Phasen. Standard = unverteilt, gelb = teilweise, grün = vollständig, rot = überschritten. Nur rot sperrt wegen Verteilung. Phasen-Tooltip zeigt Soll, verteilt, Rest oder Überschuss und Mengen je Step. Projekt-Tooltip zeigt Summe und Mengen je Phase.

### Versionen, Projektzustand und Reset

Beschreibungen dürfen automatisch aktualisiert werden. Materialänderungen anbieten, zusätzliche Phasen und Steps vorab zeigen, entfernte Strukturen kontrolliert migrieren. Stabile IDs für Fortschritt nutzen, vor relevanten Migrationen sichern.

Mehrere Active-Projekte möglich. Active und Inactive manuell bearbeitbar. Archived bewahrt abgeschlossene oder eingestellte Projekte. Zustände später für Filter und Bedarf verwenden. Reset nur über geschützte Aktion mit ausdrücklicher Bestätigung und vorheriger Sicherung. Gesamten Fortschritt zurücksetzen, Bedarf neu berechnen. Definition, Name, Preset samt Version, Instanzen, Quellen, Einstellungen und Aktivstatus erhalten. Repeatable und Start Next Cycle sind Optionen.

### Mögliche Erweiterungen

Materialverbrauch, Mindestbestand, Beobachtung, manuelle Aufgaben und Inhaltszähler getrennt betrachten. Inhalte zunächst manuell zählen, automatische Erkennung erst später untersuchen. Falls verfügbar nur passenden aktiven Projekten anrechnen, mehreren gleichzeitig erlauben und manuelle Korrektur bewahren. Keine vorbereitenden Gameplay-Hooks oder Listener in Phase 1.
