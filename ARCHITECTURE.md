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

## Implementiert in Phase 2

### Struktur und Entwürfe

ProjectTracker.Core enthält die Domänenlogik ohne Dalamud-Abhängigkeit. Presets.cs definiert das einheitliche Modell für manuelle und spätere eingebaute Vorlagen. Nur manuelle Entwürfe werden aktuell gespeichert. Stabile GUIDs kennzeichnen Preset, optionale Instanzen, Phasen und Steps. Listenpositionen definieren die Reihenfolge. Material ist eine eigene Zeile mit Item-ID, positiver Int32-Menge, Quality (Any, NqOnly, HqOnly), optionalen Beschaffungsinformationen und Notizen. Phasen und Steps dürfen leere Materiallisten besitzen. Weitere Anforderungstypen können unabhängig von diesen Listen ergänzt werden.

Ein Preset enthält mindestens eine Phase. PresetStore.Load liefert einen unabhängigen editierbaren Stand. Save erzeugt bei Erfolg einen neuen Stand mit erhöhter Inhaltsversion und UTC-Zeitstempeln. Den zurückgegebenen Stand für Folgeänderungen verwenden. Alte Entwürfe werden bei Versionskonflikt abgelehnt. Duplicate setzt Version und Zeiten zurück und vergibt neue IDs einschließlich Instanzverweisen. Delete verschiebt den Versionsverlauf nach deleted. Projekte enthalten ihre eigene Strukturkopie. Der Kern unterstützt freie Modellbearbeitung, die Testansicht nur einen Ausschnitt.

Validation.Errors sammelt Namen-, Mengen-, ID-, Referenz- und Qualitätsfehler einschließlich doppelter Materialschlüssel und Überverteilung. Bei Verwendung in Dalamud prüft der übergebene Itemkatalog auch die Existenz der Item-ID. Phase.Assign fügt einen fehlenden Phasenschlüssel beim ersten Zuweisen ein. Weitere Zuordnungen oder Löschungen ändern das Soll nicht. PhaseDistribution.Calculate liefert je Schlüssel alle Step-Anteile, Soll, verteilt, offen, Überschuss und Status. Für die gesamte Phase gilt zuerst Overallocated, dann bei keiner Verteilung Unallocated (auch ohne Material), bei vollständiger Deckung FullyAllocated, sonst PartiallyAllocated. Die Berechnung funktioniert bereits im Entwurf.

### Fortschritt und Geltungsbereich

Ein Project ist an genau eine Character-ID gebunden. Definition.Id und Definition.Version bilden die Referenz innerhalb der unabhängigen Strukturkopie. Selected enthält die gewählten Instanz-IDs in Prioritätsreihenfolge. Ohne vordefinierte Instanzen gibt es eine Standardinstanz (Guid.Empty). Eine normale Phase gilt je Auswahl, Target beschränkt sie auf eine bestimmte Variante. Once erzeugt eine gemeinsame Phase (Instanz null) für das ganze Projekt. Einmalige und wiederholte Materialien werden über getrennte Phasen modelliert. Der gemeinsame Anteil ist separat abrufbar und wird nur in der Projektsumme einbezogen.

PhaseKey verbindet Instanz und Phase. Progress speichert Abschlussflag und erledigte Step-IDs. Ein manueller Phasenabschluss markiert alle Steps. Ein geöffneter Step öffnet die Phase und erhält erledigte Geschwister. Das explizite Wiederöffnen einer Phase behält alle Steps und reaktiviert nur den unverteilten Rest. Damit kann eine offene Phase null Rest haben. Erst ein neuer Step-Abschluss kann sie bei vollständiger Verteilung wieder automatisch schließen. Phasen ohne Steps werden nur manuell erledigt. Bei reinen Aufgaben genügt der letzte Step. Inventardaten verändern keinen Fortschritt.

### Berechnung und Quellen

Balance.Calculate verarbeitet immer ein ganzes Projekt. Pro Phase und Schlüssel entsteht eine Zeile mit ursprünglichem Bedarf, erledigter Menge, Rest, angerechnetem NQ/HQ und Fehlmenge. Geschlossene Phasen haben Rest null. Offene Phasen ziehen nur erledigte Step-Anteile ab. Die Berechnung verwendet Int64-Summen. Ein Pool je Item enthält die erfassten und zugelassenen Bestände. Exklusive Anforderungen werden zuerst bedient, danach Any aus NQ vor HQ. Innerhalb der Gruppen entscheiden Phasenreihenfolge und dann Auswahlreihenfolge. Jede Zuteilung verkleinert den Pool. ByPhase, ByInstance und Total summieren dieselben Zeilen. Credited ist auf den Rest gedeckelt. Keine Reservierung über Projektgrenzen hinweg.

Sources umfasst standardmäßig alle persönlichen Kategorien einschließlich Kristallen. Company ist opt-in. Auch Kristalle eines als FC erkannten Owners bleiben ohne Freigabe außen vor. ExcludedOwners sperrt im Kern einzelne numerische Owner über alle Quellen hinweg. Die Testansicht schaltet Kategorien. Nur bekannte Lager fließen ein. Gemischte Auswahlen summieren die erfassten Quellen, die Diagnose zeigt die Abdeckung. Ohne passenden Snapshot oder bei ausschließlich nicht erfassten ausgewählten Quellen bleiben Anrechnung und Fehlmenge null im Sinne von nullable (Anzeige —). Bei bewusst leerer Quellenauswahl und gültigem Bestand wird nichts angerechnet. Current und Cached unterscheiden sich ausschließlich durch die Kennzeichnung.

### Dateien und Schutz vor Datenverlust

Im Plugin-Konfigurationsbereich liegen unabhängig von den unveränderten Phase-1-Dateien:

- presets/{PresetId}.json mit allen Inhaltsversionen, charakterübergreifend
- projects/{ContentId}/{ProjectId}.json mit Strukturkopie, Name, Auswahl, Fortschritt, Status, Revision, UTC-Zeiten und Quellen pro Charakter

Beide verwenden eine JSON-Hülle mit Schema 1, SHA-256 über die JSON-Nutzdaten und Data. Die Prüfsumme erkennt Beschädigungen. Das Preset-Schema ist separat versioniert. Vor dem Austausch wird die temporäre Datei im selben Ordner geschrieben, auf den Datenträger gespült, zurückgelesen und validiert. Der letzte Stand bleibt als .bak. Versions- und Revisionsprüfungen verhindern das Speichern veralteter Entwürfe im vorgesehenen Einzelprozessbetrieb. Unbekannte Formate und beschädigte Datensätze werden abgewiesen. Es gibt keinen automatischen Rollback von Projekten. Zur manuellen Wiederherstellung Plugin deaktivieren, beschädigte Datei separat sichern, passende .bak desselben Datensatzes unter ursprünglichem JSON-Namen kopieren und Plugin laden. Bei Presets bleibt die gesamte Historie in der Datei. Produktive Daten nie in Git oder Tests übernehmen.

Active und Inactive bleiben bearbeitbar. Mehrere Projekte können aktiv sein. Archived sperrt Änderungen bis zur Wahl von Active oder Inactive. Ein Reset setzt ausschließlich den gespeicherten Fortschritt zurück, erhöht die Revision und aktualisiert den Änderungszeitpunkt. Die Testansicht verlangt eine zweite Bestätigung. Reset und Upgrade erstellen vor dem Austausch zusätzlich eine individuelle, geprüfte .reset.*.bak bzw. .migration.*.bak. Bei Sicherungsfehler wird nicht ersetzt. Aufbewahrung erfolgt lokal ohne automatische Löschung.

### Versionsübernahme

Preview vergleicht Texte und Hinweise, Mengen je Qualität, Reihenfolge, Instanzen, Phasen und Steps über IDs. Auch rein beschreibende Änderungen werden in dieser Version bewusst nur nach Auswahl übernommen. Keine automatische Kopplung an das Original. Upgrade prüft dieselbe Zielversion mit derselben Auswahl erneut und sichert vor dem Schreiben. Neue Steps sind offen. Entfernte Referenzen entfallen. Unveränderte PhaseKey- und Step-IDs behalten ihren Fortschritt. Bei Änderungen an Material oder Geltungsbereich sowie beim Hinzufügen oder Entfernen von Steps öffnet sich die betroffene Phase. Erledigte Steps behalten ihre Kennzeichnung auch bei neuer Zuordnungsmenge. Deshalb vorab die Änderungen prüfen. Entfällt eine gewählte Instanz, verlangt die Kernfunktion eine explizite neue Auswahl. Die Testansicht bietet keine Neuzuordnung von Instanzen an.

## Verbindliche Konzeptregeln und spätere Erweiterungen

### Presets und Fortschritt

Built-in und Custom verwenden dasselbe Modell mit stabilen IDs, separaten Schema- und Inhaltsversionen. Projekte speichern Name, individuelle Auswahl der Instanzen, referenzierte Vorlagenversion mit unveränderlicher Strukturkopie, Quellen, Einstellungen, Zustand und manuellen Fortschritt getrennt von den Vorlagen. Bedarf kann je Instanz unterschiedlich sein.

Pro Instanz, Phase, konkreter Item-ID und Qualitätsregel (HQ, NQ, beliebig) bestimmt allein die Phase den Gesamtbedarf. Steps sind optional, dürfen ohne Items existieren und verteilen diesen Bedarf. Beispiel 90 Cobalt Ingot mit drei Steps zu je 30 ergibt insgesamt 90. Eine geringere Verteilung ist gültig. Mehr als 90 verhindert das Speichern.

Offene Phase = Gesamtbedarf minus Zuordnungen abgeschlossener Steps. Geschlossene Phase = null Rest und alle Steps geschlossen. Nur bei vorhandenen, vollständig erledigten Steps mit vollständiger Abdeckung ist ein automatischer Phasenabschluss möglich. Unverteilter Rest bleibt sonst offen. Phasen und Steps jederzeit wieder öffnen und korrigieren können. Inventarbewegungen ändern niemals Fortschritt. Bei der Bestandszuweisung exklusive Qualitätsanforderungen zuerst bedienen und denselben Bestand innerhalb der Berechnung nur einmal verwenden.

### Einzelnes Projekt bearbeiten (für Phase 3 geplant)

Änderungen an Name, Phasen, Steps und Mengen eines Projekts sollen nur für dieses Projekt gelten. Das ursprüngliche Preset und weitere Projekte bleiben unverändert. Die referenzierte Vorlagenversion bleibt als Vergleichsbasis erhalten. Bei späteren Preset-Updates müssen lokale Anpassungen erkennbar bleiben. Konflikte dürfen erst nach einer ausdrücklichen Entscheidung aufgelöst werden. Die technische Umsetzung ist noch offen.

### Vollständiger Editor und Suche (Phase 3)

Add Phase, Add Item, Add Step, Add Item to Step, Bearbeiten, Löschen und Sortieren. Phase Items durchsucht vorhandene Anforderungen, All Items den gesamten Itemkatalog. Neue Step-Items bei fehlender Phasenanforderung einmalig mit gleicher Menge ergänzen. Eine bestehende Menge nie automatisch erhöhen. Beim Löschen von Steps oder Step-Items den Phasenbedarf beibehalten.

Groß-/Kleinschreibung ignorieren. Normale Suche und Wildcards wie Book of *, * Ingot, Lump of * Wood und *Kukuru*. Mehrfachauswahl mit gemeinsamer oder individueller Menge, gesammelt hinzufügen, optional ein Step je Item. Ausschließlich konkrete IDs und Mengen speichern.

Entwurf vom gespeicherten Stand trennen. Ungültige Zwischenstände zulassen. Beim Speichern alle Fehler mit Phase, Item, Qualität und Mengen gesammelt melden, Entwurf erhalten und letzten gültigen Stand unangetastet lassen.

Eine zentrale Berechnung liefert Validierung, Tooltips und Live-Farben je Item sowie aggregiert für eingeklappte Phasen. Standard = unverteilt, gelb = teilweise, grün = vollständig, rot = überschritten. Nur rot sperrt wegen Verteilung. Phasen-Tooltip zeigt Soll, verteilt, Rest oder Überschuss und Mengen je Step. Projekt-Tooltip zeigt Summe und Mengen je Phase.

### Versionen, Projektzustand und Reset

Beschreibungen dürfen automatisch aktualisiert werden. Materialänderungen anbieten, zusätzliche Phasen und Steps vorab zeigen, entfernte Strukturen kontrolliert migrieren. Stabile IDs für Fortschritt nutzen, vor relevanten Migrationen sichern.

Mehrere Active-Projekte möglich. Active und Inactive manuell bearbeitbar. Archived bewahrt abgeschlossene oder eingestellte Projekte. Zustände später für Filter und Bedarf verwenden. Reset nur über geschützte Aktion mit ausdrücklicher Bestätigung und vorheriger Sicherung. Gesamten Fortschritt zurücksetzen, Bedarf neu berechnen. Definition, Name, Preset samt Version, Instanzen, Quellen, Einstellungen und Aktivstatus erhalten. Repeatable und Start Next Cycle sind Optionen.

### Mögliche Erweiterungen

Materialverbrauch, Mindestbestand, Beobachtung, manuelle Aufgaben und Inhaltszähler getrennt betrachten. Inhalte zunächst manuell zählen, automatische Erkennung erst später untersuchen. Falls verfügbar nur passenden aktiven Projekten anrechnen, mehreren gleichzeitig erlauben und manuelle Korrektur bewahren. Keine vorbereitenden Gameplay-Hooks oder Listener in Phase 1 und 2.

## Recherche 2.5 – Vorschläge, noch nicht beschlossen

[Bericht und Entscheidungsfragen](PHASE_2_5_RECHERCHE.md) vom 16.12.2026. Der produktive Stand bleibt Schema 1 mit Allagan Tools. Die folgenden Punkte sind weder implementiert noch im Spiel geprüft.

- Verbrauch und gemeinsame HQ-/NQ-Zuteilung erhalten. Zusätzliche Ziele über stabile IDs und typisierte Werte ergänzen. Aktuelle Beobachtungen von dauerhaften Projektabschlüssen trennen.
- Bei gemischten Phasen alle Pflichtziele in die Abschlussprüfung aufnehmen. Manuelle Ausnahmen, Bindungen und lokale Abweichungen eigenständig speichern. Schema 1 vor jeder Konvertierung prüfen und sichern.
- Abdeckung und Herkunft je Datenquelle neben Current, Cached und unbekannt erfassen. Keine Bestände konkurrierender Anbieter addieren. Native Erfassung unabhängig vom Editor bewerten.
