# Architektur und Entscheidungen

## Phase 3 · maßgeblich für 0.3.0.0

Die folgenden Entscheidungen ersetzen widersprechende Regeln der früheren Entwicklungsstände. Der aktive Datenpfad ist tracker-v3 im bestehenden Konfigurationsverzeichnis. Die alte Konfiguration und der IPC-Cache bleiben außerhalb dieses Unterordners.

### P3-A1 Instanzmodell und Synchronisierung

Schema 2 ordnet jede Phase genau einer Instanz über Target zu. Die Liste speichert die Reihenfolge je Eigentümer. Schema 1 bleibt für die bisherigen Regressionstests lesbar. Group steuert direkte Synchronisierung, Link die Zuordnung von Kindern. Structure erstellt isolierte Fusionsvorschauen. Bei überlappenden Gruppen ist vor der Fusion eine ausdrückliche Trennung erforderlich. Automatik gilt von der ersten aktivierten Ebene bis zum Ziel. Standalone trennt freie Projektdefinitionen von Vorlagen. Workspace.Prepare sichert und prüft die bisherigen Testdaten vor der Verwendung eines separaten Unterordners tracker-v3. Originale bleiben zusätzlich erhalten.

### P3-A Core und Regression

Unabhängige Instanzen, Gruppen, Fusionsvorschau und vererbbare Zielauswertung sind im Core umgesetzt. Mehrdeutige Zuordnungen erfordern eindeutige Namen. Die Vorschau arbeitet auf einer Kopie der aktuellen Definition samt Version. Die Übernahme erfolgt über den gesicherten Edit-Pfad.

### P3-B Navigation und Fenster

Projects, Presets, Settings und Diagnostics teilen die Fenstersteuerung. Ordner und gespeicherte Fensterlisten liegen pro Charakter in layout-ID.json, die Preset-Navigation in layout-0.json. ImGui speichert Position und Größe unter stabilen Fenstertiteln. Seit der Library setzt die Wiederherstellung nur den permanenten Fenstermodus und explizite Zustimmung voraus. Die Ansicht und Editoraktionen folgen in C und D.

### P3-C Projektansichten und Materialfilter

Progress und Materials nutzen eine gemeinsame Zuteilung. Direkter Rest erhält zuerst Kredit, anschließend offene Steps in Anzeigereihenfolge. Überschuss erscheint einmal bei Any oder der passenden exklusiven Qualität. Unbekannte Bestände erfüllen keinen numerischen Filter. Die Ansicht nutzt langlebige Dalamud-Texturreferenzen für Item-, Mount- und Jobicons und fällt auf Text zurück. Farbverlauf, Größen und Icon-Zuordnungen sind im Spiel zu prüfen.

### P3-D1 Gemeinsamer Editor

Projekt und Preset verwenden denselben Hierarchiebaum mit einem isolierten Entwurf. Die Suchauswahl speichert Item-IDs und Mengen. Filter mit Stern werden an den äußeren Grenzen verankert. Einstellungen, Gruppen und Fusion betreffen den Entwurf bis zum Speichern. Rechtsklick öffnet Verwaltungsaktionen. Die Positionsänderung nutzt Pfeilaktionen im Kontextmenü, um Gruppenzuordnungen kontrolliert zu verschieben.

### P3-D Editor und Verwaltung

Leere Projekte, Projekte aus Vorlagen, Save as Preset, lokale Entwürfe und Versionsvergleich sind verfügbar. Die Gruppeneinstellungen nutzen eine eigene Kopie bis Apply to draft. Ziehen am Doppelpunktgriff sortiert Geschwister, alternativ dient das Zeilenmenü. Die letzte Speicherung prüft alle Mengen und übernimmt Quellen und Definition zusammen. Bei einer fehlenden Vorlage bleibt die Projektkopie lesbar.

### P3-E1 Diagnose und Paketprüfung

Ein konsistenter Diagnosebericht mit Positivliste für technische Felder unterstützt Anzeige, Zwischenablage und Dateiexport. Geometrie separater Fenster liegt zusätzlich im Layout. Auch ein leerer Entwurf mit einer Instanz ist speicherbar. Die Testdaten bleiben als inaktive Originale und geprüfte Kopien erhalten.

### P3-E2 Stabile Zuordnung nach Umbenennung

Merge Structures bevorzugt bestehende Zuordnungen vor der Namenssuche. Zwei bereits gekoppelte Phasen mit später unterschiedlichen Namen behalten ihre IDs und ihre Zuordnung. Abweichende Anforderungen werden zur Auswahl vorgelegt.

## Historischer Stand 0.2.6.0

Phase 2.5 ist abgenommen. Die folgenden Entscheidungen ersetzen abweichende frühere Vorschläge. Allagan Tools bleibt optionaler Standard. Native Inventare, Providerwechsel und EXP-Erfassung entfallen. Kein Statistikprofil. Verbrauch und manuelle Aufgaben bleiben erhalten. Mindestbestand, Erwerb und Abschlusszähler bleiben geplant.

### Zustandsziele und historische Abschlüsse

Phase.Goals enthält Requirement mit stabiler Node-ID, Name, Beschreibung, optionaler Step-ID derselben Phase und GoalTarget. Kind und Row identifizieren Mount (boolesche Freischaltung) oder JobLevel (Level als decimal, ganzzahliges positives Minimum). Dezimalvergleich ohne Binärgleitkomma ist im Kern getestet. Die Phase bleibt alleiniger Besitzer. PhaseDistribution verteilt ausschließlich Verbrauch. Preset.Duplicate vergibt neue IDs und setzt Verweise um. Rolle ist eine optionale abstrakte Node-ID. Nur das Projekt hält Binding mit Owner, Objektschlüssel und Verwaisungsmerkmal. Fehlende oder verwaiste Bindung liefert unbekannt. Die beiden aktuellen Provider bedienen nur den Charakter, gebundene Testobjekte sind synthetisch.

Project.Evaluate verarbeitet nur Active. Ein Step mit mindestens einem Ziel, ohne Verbrauch und ohne Manual kann bei durchgängig erfüllten Zielen automatisch abschließen. Ein leerer Step bleibt eine manuelle Aufgabe. Die Phase benötigt alle Steps, vollständig verteilten und erledigten Verbrauch sowie sämtliche Ziele. Reine Materialphasen behalten SetProgress und die bisherige Zuteilung. Einzelne manuelle Abschlüsse bei Inactive sind möglich, automatische Buchungen gesperrt. Archived bleibt schreibgeschützt bis zur Statusänderung.

Progress speichert dauerhafte Abschlüsse je PhaseKey. Ein späterer Rückgang ändert keinen Abschluss. Messwert und Projektwertung bleiben getrennt. ExceptionRule speichert Confirmed oder Hold je PhaseKey und Node. Automatic entfernt die Regel. Nur ein aktueller positiver Nachweis oder eine manuelle Bestätigung erfüllt ein Ziel für die Automatik. Bewusster manueller Abschnittsabschluss trotz ungeklärter Ziele benötigt Bestätigung. Wiederöffnen eines Abschnitts mit Zustandszielen setzt eine Sperre am Abschnitt. Ein geöffneter Step öffnet seine Phase. Sperre lösen oder explizit abschließen, um wieder fortzufahren. Reset sichert und entfernt Done und Rules, erhält Basis, lokale Definition, Bindungen und Einstellungen. Eine neue gültige Messung kann sofort wieder abschließen.

### Datenfluss

GameGoals nutzt IPlayerState, IUnlockState und Lumina. Katalogsuche bei Eingabe, Messung nur referenzierter Ziele in aktiven und inaktiven Projekten, identische Query einmal je Durchlauf. Framework-Prüfung bei Charakterwechsel, Öffnen, Projektaktionen, manuell und sonst nach drei Sekunden. Login erfordert IsLoaded und passende ContentId. Logout verwirft Livewerte. Kein eigener Hook. Ein Fehler einer Abfrage lässt andere weiterlaufen. IsMountUnlocked prüft die Mount-Zeile. GetClassJobLevel verwendet die gewählte Klasse unabhängig von Sync. Bei geteiltem Index und abgeleitetem Job wird zusätzlich die gültige UnlockQuest geprüft. Fehlender eindeutiger Nachweis bleibt unbekannt. Kein Itemersatz und keine EXP.

Observations trennt den aktuellen Durchlauf vom letzten gültigen Wert. Reading enthält Query, Charakter, Zeitpunkt, Herkunft sowie Freischaltung oder Zahl und Zugang. Fehler gelten für den jeweiligen Durchlauf. observations-{ContentId}.json speichert zuletzt erfolgreiche Werte getrennt vom Inventar und schreibt bei Wertänderung. Der gespeicherte Zeitpunkt entspricht dem letzten persistierten Abruf. Cached darf allein keinen automatischen Abschluss auslösen. Die separate Cached-Berechnung von Balance bleibt unverändert.

### Lokale Änderungen und Speicher

Project.Draft kopiert die Definition. PreviewEdit und Edit verwenden Validation und Migration.Plan. Basis enthält ab der ersten lokalen Bearbeitung oder Übernahme die unveränderte Referenz. Ohne Basis gilt die ursprüngliche Definition. Bei gelöschter Vorlage bleibt Edit möglich. Merge vergleicht pro stabiler ID, MaterialKey und Eigenschaft. Ziele werden atomar verglichen, gemeinsame Reihenfolge und Ergänzungen zusammengeführt. Bei Löschen gegen Bearbeiten oder Entfernung einer gebundenen Rolle sind explizite Entscheidungen nötig. Ergibt die Kombination ungültige Zuordnungen oder Mengen, ist eine ausdrückliche Wahl der gesamten Struktur erforderlich. Die Übernahme prüft Revision und Vorschau erneut. Neue oder geänderte Ziele, Step-Zuordnungen und Bindungen öffnen betroffene Abschnitte und entfernen unpassende Ausnahmen. Unveränderte IDs behalten kompatiblen Fortschritt. Lokale Projektnamen werden nicht aus Vorlagen überschrieben.

Storage.Read akzeptiert Dateihülle 1 oder 2, prüft den SHA-256 der unveränderten Nutzdaten und lehnt unbekannte JSON-Felder und nicht unterstützte Typen ab. Die additive Preset-Struktur behält ihre interne Schema-Kennung 1, die versionierte äußere Hülle wechselt auf 2. Lesen allein migriert nichts. Erst bei einem Schreibvorgang wird eine temporäre Datei gespült, wieder gelesen, die Originaldatei vor Austausch separat gesichert und validiert (schema1, edit, migration oder reset). File.Replace mit zusätzlicher .bak. Keine künstliche Inhaltsversion. Alte Versionen können neue Hüllen nicht lesen. Für Rückkehr zur alten Version geprüfte Sicherung bei deaktiviertem Plugin verwenden. Keine automatische Rücksetzung.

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

Ein Versionswert in Directory.Build.props, ein Paket und ein öffentliches repo.json aus dem aktuellen Release. ZIP-Links enthalten den konkreten Tag. GitHub Actions prüft Build und Paket. Veröffentlichung auf main mit exakt passender Versionsnummer gemäß AGENTS.md. Keine Konfigurationsdateien im ZIP.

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

Für Phase 3 ist die individuelle Benennung von Instanzen vorgesehen. Das Preset gibt Namen vor. Beim Anlegen und späteren Bearbeiten eines Projekts kann der Nutzer jede Instanz lokal umbenennen. Die Änderung gilt nur für diese Projektkopie. Auswahl, Reihenfolge, Phasenzuordnung, Fortschritt und Materialbedarf bleiben über die stabile Instanz-ID erhalten. Bei Vorlagenupdates gelten die bestehenden Konfliktregeln auch für Namen. Die Testoberfläche von 0.2.6.0 zeigt Instanznamen bereits an, bietet aber kein Eingabefeld dafür.

### Presets und Fortschritt

Built-in und Custom verwenden dasselbe Modell mit stabilen IDs, separaten Schema- und Inhaltsversionen. Projekte speichern Name, individuelle Auswahl der Instanzen, referenzierte Vorlagenversion mit unveränderlicher Strukturkopie, Quellen, Einstellungen, Zustand und manuellen Fortschritt getrennt von den Vorlagen. Bedarf kann je Instanz unterschiedlich sein.

Pro Instanz, Phase, konkreter Item-ID und Qualitätsregel (HQ, NQ, beliebig) bestimmt allein die Phase den Gesamtbedarf. Steps sind optional, dürfen ohne Items existieren und verteilen diesen Bedarf. Beispiel 90 Cobalt Ingot mit drei Steps zu je 30 ergibt insgesamt 90. Eine geringere Verteilung ist gültig. Mehr als 90 verhindert das Speichern.

Offene Phase = Gesamtbedarf minus Zuordnungen abgeschlossener Steps. Geschlossene Phase = null Rest und alle Steps geschlossen. Nur bei vorhandenen, vollständig erledigten Steps mit vollständiger Abdeckung ist ein automatischer Phasenabschluss möglich. Unverteilter Rest bleibt sonst offen. Phasen und Steps jederzeit wieder öffnen und korrigieren können. Inventarbewegungen ändern niemals Fortschritt. Bei der Bestandszuweisung exklusive Qualitätsanforderungen zuerst bedienen und denselben Bestand innerhalb der Berechnung nur einmal verwenden.

### Einzelnes Projekt bearbeiten (Kern ab 2.6)

Änderungen an Name, Phasen, Steps und Mengen eines Projekts sollen nur für dieses Projekt gelten. Das ursprüngliche Preset und weitere Projekte bleiben unverändert. Die referenzierte Vorlagenversion bleibt als Vergleichsbasis erhalten. Bei späteren Preset-Updates müssen lokale Anpassungen erkennbar bleiben. Konflikte dürfen erst nach einer ausdrücklichen Entscheidung aufgelöst werden. Der Kern ist in 2.6 umgesetzt.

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

## Historischer Vorschlag 2.5 – maßgeblich sind die Entscheidungen oben

[Bericht und Entscheidungsfragen](docs/archive/foundation/PHASE_2_5_RECHERCHE.md) vom 16.12.2026. Stand vor Phase 2.6.

- Verbrauch und gemeinsame HQ-/NQ-Zuteilung erhalten. Zusätzliche Ziele über stabile IDs und typisierte Werte ergänzen. Aktuelle Beobachtungen von dauerhaften Projektabschlüssen trennen.
- Bei gemischten Phasen alle Pflichtziele in die Abschlussprüfung aufnehmen. Manuelle Ausnahmen, Bindungen und lokale Abweichungen eigenständig speichern. Schema 1 vor jeder Konvertierung prüfen und sichern.
- Abdeckung und Herkunft je Datenquelle neben Current, Cached und unbekannt erfassen. Keine Bestände konkurrierender Anbieter addieren. Native Erfassung unabhängig vom Editor bewerten.

## 3.1 · Native Darstellung

[Der HTML-Entwurf](docs/archive/design/Project-Tracker-Design.html) ist eine reine Referenz. Theme kapselt ImGui-Farben und Größen im Draw-Aufruf per IDisposable. Presentation enthält UI-nahe, ohne Spiel testbare Entscheidungen. Keine neue Datenmigration.

ViewMode liegt in der Dalamud-Konfiguration. Der gemeinsame Hierarchy-Renderer ordnet RenderInstance über Auswahl, linearen Baum oder Tabellenzellen an. Nur Auswahl und Aufklappzustand betreffen die Darstellung. Die Karten einer Zeile teilen die Höhe des längsten Inhalts.

Die Matrix ruft Structure.Join und Preview auf. Tabellen frieren Kopf und Namensspalte ein, ab 49 Gruppen blättern sie in 48er-Blöcken. Kurze und lange Ebenen erhalten begrenzte Tabellenhöhen, daher können äußeres Fenster und Tabelle getrennt scrollen. Conflict.Fields liefert nur im Speicher die drei typisierten Werte aus dem bestehenden Pick-Aufruf. So kann die Ansicht Namen, Mengen und Ziele ohne Parsing von JSON zeigen. Die Eigenschaft wird nicht serialisiert. Keine Änderung der Entscheidungen. Live-Fehler und Save verwenden Validation.Errors. Die Ansicht übersetzt die erzeugten Fehlertexte, was bei künftigen Textänderungen Regressionstests erfordert.

IDataManager.Language bestimmt die Sprache. Words bündelt Beschriftungen, Presentation formatiert Validierungs- und Mengenangaben. Item.Name statt der grammatischen Singularform liefert den Suchindex. Für die Anzeige wird Dalamud ItemUtil.GetItemName ohne HQ-Symbol verwendet, bei leerem Ergebnis Item.Name. Keine künstliche Großschreibung. Mount.Singular und ClassJob.Name liefern die verfügbaren lokalisierten Texte. Die Rohdaten können sprachabhängig klein beginnen. Tasten und Fenster verwenden die vorhandenen ImGui-IDs. Fokusanforderungen werden beim nächsten Begin einmalig verbraucht.

Settings erbt die öffentliche View-Eigenschaft aus AppearanceSettings. Fehlt das Feld, gilt Hybrid. Tests prüfen das fehlende Feld und die drei Roundtrips mit System.Text.Json. Der tatsächliche Dalamud-Neustart ist separat abzunehmen.

## Darstellung 0.3.1.1

Visuals.cs bündelt native ImGui-Zeichenoperationen für Kopf, Status, Beschriftung und Fortschritt. Presentation.MeterSpace trennt verfügbare Breite für Namen, Balken und Wert unabhängig vom Fortschrittsmodell. Theme kapselt die skalierten Abstände.

## 3.2 · Struktur

Structure.EditText nutzt Peers der eigenen Ebene. Group ist die Mitgliedschaft, Link ordnet Geschwister über Eltern hinweg zu. Die Namenssuche dient nur der initialen Zuordnung. Fortschritt bleibt an stabilen Schlüsseln.

IScopedRequirement.Individual ist optional und bei false im JSON ausgelassen. Alte Definitionen und Umschläge bleiben unverändert, keine Umschreibung beim Laden. Bestehende Sicherungen vor Edit und Upgrade gelten weiter. RequirementPlan prüft vor dem Schreiben, bindet Goals über Link und behält lokale IDs. Individuelle Stepzeilen ergänzen nur die eigene Phase. Fusion übernimmt gemeinsame Inhalte, explizite Kopien auch lokale Inhalte. Bei gleichzeitig abweichender Reichweite und geänderten Inhalten entscheidet der Drei-Wege-Vergleich zeilenweise.

MatrixModel erzeugt Ansichtszeilen in Instanzreihenfolge und teilt die Höhe auf offene Tabellen auf. Die Spaltenbreite hängt nur von der Schrift ab, die Namensbreite zusätzlich vom Fenster. Sitzungsreihenfolge nach Gruppen-ID, dichte Nummerierung je Ebene. Leere Gruppen sind nur bis Dialogende vorhanden. Nach Neustart bestimmt die erste Begegnung in Strukturreihenfolge die Nummern. Keine Speicherung der Sortierung oder Nummern.

Bei Fusionen sind nur Originalknoten Konfliktquellen. Ein für individuelle Stepzuweisungen notwendiger Phasenbedarf bleibt beim Austausch gemeinsamer Listen erhalten. Für Goals gilt die fachliche Identität aus Typ, Ziel und Rolle auch bei anderer Schwelle.

UI Lab · ProjectTrackerUiLab hat ein eigenes lokales Pluginmanifest, keine Projektverweise und keine Persistenz. Der Prototyp nutzt nur CommandManager und UiBuilder. Die Produktions-DLL bleibt unverändert.

## 3.3 · Editor und Gruppen

AppearanceSettings.Links ist eine additive lokale Anzeigeoption mit Standard Sidebar. Keine Änderung der Projektschemata. MatrixModel liefert stabile Gruppenreihenfolge und Pfade für die gefilterte Liste. Auswahl per Knoten-ID im aktuellen Entwurf. LinkPicker.Connect ruft nach Bestätigung Structure.Join auf. Gruppen ohne Mitglieder verschwinden aus der Liste. Fusion schreibt in den Entwurf, Save nutzt die bestehenden Prüfungen und Sicherungen.

InstanceWidth und GroupWidth sind unabhängige Anzeigeoptionen in Textzeilen. Null wählt die adaptive Breite. Beim Verkleinern begrenzt PaneWidth nur die Darstellung. Beim Loslassen speichert der Tracker die Einstellung. Keine Änderung der Projektdaten.


## Lab-Komponenten

Lab.cs und LabComponents.cs enthalten übernommene Zeichen- und Interaktionsfunktionen. ProjectPanel und Editor liefern echte Baumdaten und Aktionen, Matrix liefert Gruppen. Presentation trennt Anzeigetexte von gespeicherten Namen. Quellstand und Pflege siehe [Integrationsprotokoll](docs/archive/ui/UI_LAB_PROGRESS.md).


0.3.3.3 · AppearanceSettings.Density ist eine additive Darstellungsoption mit Standard Compact. LayoutMetrics steuert Lab-Zeichnung und Trefferflächen in logischen Einheiten sowie die Theme-Abstände. Die Kopfkarte reserviert anhand gemessener Textbreiten Platz für Aktionen. Keine Migration von Fach- oder Inventardaten.


WindowPolicy trennt stabile Identitäten, Layoutgrenzen und Fokusereignisse von der ImGui-Ausgabe. Siehe [Fensterinventar](docs/archive/ui/WINDOW_MANAGEMENT.md).


Windows.cs bindet WindowPolicy an ImGui an. Layout.Geometry bleibt pro Charakter im vorhandenen Format mit atomarem Austausch und .bak. PTnav, ProjectTracker und PT plus Projekt-GUID bleiben stabil. Die mehrdeutigen ImGui-Schlüssel PTeditor und PTdialog werden nicht vererbt oder gelöscht. Die Arbeitstypen PT.ProjectEditor, PT.PresetEditor, PT.Materials, PT.Goals, PT.Merge und PT.Compare haben eigene Einträge. Kompakte Fenster verwenden AlwaysAutoResize und NoSavedSettings. WindowFlow trägt Dialogkörper und Aufrufer durch verschachtelte Rückfragen.

Ab 0.3.3.5 zeichnet ein wiederverwendeter Dalamud-WindowSystem-Host nur den jeweils aktiven WindowFlow-Dialog. Stabile ImGui-Schlüssel, Größenpolitik und Rückkehr zum Aufrufer bleiben beim Tracker. Beim gleichzeitigen Schließen über ImGui und Host gilt die Referenz des gerenderten Dialogs. Projektbaum und Editor erhalten skalierte Untergrenzen im scrollbaren Elternfenster. Messwerte und der initiale Scrollreset pro Materialauswahl sind flüchtig.

## UI Refinement · Entwürfe und Gruppen

DraftStamp vergleicht beim Schließversuch Name, serialisierte Definition mit stabilen IDs und sortierte Inventarmengen (Quellen und ausgeschlossene Besitzer) mit dem Stand beim Öffnen. Keine Kopie pro Frame oder zusätzliche Persistenz. Der Editor verwendet für den aktiven Zustand den Dalamud-Fensterhost mit Fokusprüfung. Bei untergeordneten Dialogen bleibt der Editor gesperrt. Rückfrage und erneuter Aufruf von SaveDraft erfolgen jeweils im nächsten Editorframe, damit Escape nicht zweimal und die Backup-Abfrage im richtigen Fenster verarbeitet wird. Die Datei- und Backupwege bleiben unverändert.

LinkMode 0/1 bleiben Popover/Sidebar. Der Setter behandelt jeden anderen Zahlenwert als Sidebar. Keine Änderung von Gruppenzuordnungen. MatrixRow übergibt den tatsächlichen Instanznamen separat zum Suchpfad, damit Trennzeichen in Benutzernamen erhalten bleiben.

## UI Refinement · Übernahme aus ImGuiLab a308297

Band, SelectLine und Option aus Refinement.cs werden über LabComponents mit den vorhandenen Settings verbunden. Die Dichte verwendet die explizite Lab-Reihenfolge. Deaktivierte Optionen behalten ihren Wert, lange Labels umbrechen. Fold nutzt Hit und Row für Inventarquellen, Diagnose, Mitglieder im Vergleich und lokale Änderungen. Picker behalten Scrollzustand und Trefferlogik.

Sections nutzt wie im Lab eine Tabellenzeile und rendert pro Spalte mit Schrittweite Spaltenzahl. Die nächste Instanz wartet damit nur auf die vorherige derselben Spalte. Presentation.SectionColumns entscheidet anhand der skalierten Inhaltsbreite. Änderungen an Fortschritt oder Höhe beeinflussen die Spaltenwahl nicht. Keine unabhängigen Scrollcontainer pro Spalte.

## Native Oberfläche 0.3.5.0

Quelle [ImGuiLab a8fd5ac](https://github.com/InvaliderName/ImGuiLab/tree/a8fd5aceaf77c23800db191c3be20b4c4b2395c3). Canvas ist ein Wert pro Zeichenbereich mit Cursorursprung und Skalierung. Mix liefert Palette, Tab und Titelhintergrund. Board liefert Rail, Heading, Zeile, Notizraum, Haken, Pfeile, Anforderungen und Balken. Dialogs liefert Badge, Mitgliederzeilen und Optionsauswahl. Der Tracker hält Fensteridentität, Fokus, Dialog-Stack, Größen, Scrollen und Projektaktionen. Reale Daten kommen aus Structure, Progress und Balance. Kein Lab-Verweis zur Laufzeit. Darstellungszustände zu Suche und Bedarf werden beim Charakterwechsel verworfen.

Die früheren eigenständigen Row-, InstanceItem-, Badge- und Bar-Zeichnungen sind ersetzt. Größenabhängige Sections verwenden die vorhandene ImGui-Tabelle mit zwei unabhängigen Spalten im gemeinsamen Scrollbereich. Die Materialtabelle bleibt für veränderbare Spalten und fixierte Überschriften erhalten. Produktive Dialoge nutzen den gemeinsamen Stil und die vorhandene Eingabe- und Abbruchlogik. Geschäftslogik, Datenformate und Sicherungen bleiben unverändert.

## Integrated Edit Mode · Entwicklungsstand nach 0.3.5.5

EditWorkspace.Owner weist dem einzigen Draft Main oder das konkrete Projekt zu. Der Renderer läuft mit eigener Widget-ID im gleichen Fenster. Die bisherige Editorregistrierung entfällt. Alte Geometrieschlüssel bleiben ungenutzt. Nur der aktive Arbeitsbereich verwendet beim Bearbeiten den Dalamud-Host zur Escape-Behandlung, ein Unterdialog hat Vorrang. DraftExit gibt eine wartende Aktion erst bei Abschluss frei. SaveDraft erhält sie auch über die Sicherungsabfrage. Abbruch und Validierungsfehler beenden diesen Wechsel. Nach dem Dialog läuft die Aktion mit aktuellem Datenstand. Instanz und gültige Aufklappzustände werden übertragen. Scrollbereiche der strukturell unterschiedlichen Ansichten bleiben unabhängig.

### Library · ImGuiLab ee84ef9

Library.cs übernimmt DrawLibrary und PaintTree mit dem vorhandenen Canvas. Native Größe, Abstand und Auswahl kommen aus dem Lab. Die Identität PTnav übernimmt vorhandene Geometrie, auch wenn Separate entfällt. KeepLibraryOpen ist standardmäßig aus. Always, Restore und Remember behalten ihre Namen und Werte. Die Auswahl eines ausgelagerten Projekts verwendet dessen bisherige ID. Der Wechsel wird erst nach der Entwurfsentscheidung wirksam.

In layout-0.json (Vorlagen) bzw. dem Charakterlayout bleiben Folders und InFolder maßgeblich. EntryOrder und Collapsed sind optionale Layoutfelder mit leeren Standardwerten. Vor der ersten Umsortierung gilt die bisherige alphabetische Reihenfolge. Unbekannte Eintrags-IDs bleiben beim Umsortieren erhalten. Die Speicherung verwendet den bisherigen geprüften Austausch mit .bak. Keine Änderungen an Projekten oder Vorlagen durch das Verschieben. Wegen strikter JSON-Prüfung sollten ältere Versionen keine neu geschriebenen Layouts laden.

### Titelleiste · WS-03

Windows.cs ruft Begin direkt oder über [Dalamud 15.0.5.0 WindowHost](https://github.com/goatcorp/Dalamud/blob/15.0.5.0/Dalamud/Interface/Windowing/WindowHost.cs) auf. Beide verwenden die native ImGui-Titelleiste. Die Submodule führen über gc-cimgui ecd32e5 zu gc-imgui 33d28f5 (1.88). [Anordnung](https://github.com/goatcorp/gc-imgui/blob/33d28f5aa3a8e81aac1fd5843c6476c6175856c0/imgui.cpp) und [Trefferflächen](https://github.com/goatcorp/gc-imgui/blob/33d28f5aa3a8e81aac1fd5843c6476c6175856c0/imgui_widgets.cpp) sind verschieden. Rechts liegen die Symbolzentren eine Schriftgröße auseinander. Die normalen Rechtecke sind je eine Schriftgröße plus zweimal FramePadding.X breit. Bei 9 × Skalierung ergibt das 18 × Skalierung Überschneidung. Einklappen wird zuerst verarbeitet. Der Hover-Kreis ist kleiner als die bisherige Trefferfläche. Extrem beschnittene Fenster können eine verkleinerte X-Fläche besitzen.

Für benachbarte native Buttons setzt Windows.cs nur während der Fensterhülle das horizontale FramePadding auf null. Damit grenzen die normalen Rechtecke direkt aneinander. Der native Titel und die Symbole rücken an den Rand. Vertikale Abstände und der Inhalt behalten ihre bisherigen Werte. Kein eigener Hit-Test, keine Änderung an ImGui oder Dalamud. Lokaler API-Build mit 518 erfolgreichen Prüfungen. Der Nutzer bestätigte die Mausinteraktion am 28.12.2026 in [HF-02](docs/archive/workspace/WORKSPACE_HOTFIX_TESTPLAN.md).

### Hauptnavigation 0.3.6.1

MainNavigation hält die aktuelle Ansicht getrennt von Dokumentart und ID im Speicher. Die Bibliothek ist eine Aktion außerhalb der drei Ansichten. Ihr Bereich und ihre Markierungen sind unabhängig vom Arbeitsdokument. Visit wechselt erst über Leave und DraftExit die Seite. Weder das Öffnen der Bibliothek noch die Rückkehr über Arbeitsbereich lädt Dokumente neu. Ein ausgelagertes Projekt belegt keinen zweiten Platz im Hauptfenster. Bei leerem oder gelöschtem Dokument bleibt dort der Bibliotheksaufruf. Keine neuen gespeicherten Felder oder geänderten Fenster-IDs.

## 0.3.7.0 · Manuelle Aufgaben

GoalKind.CustomTask ergänzt die bestehenden Enum-Werte. Row 0 bedeutet kein Spieldatensatz. Minimum ist eine positive Ganzzahl bis Int32.MaxValue. Requirement besitzt Name, Beschreibung, ID und optionalen Step. PlanGoal verknüpft Aufgaben ausschließlich über Link. Individual schützt die lokale Definition. Bei Duplikaten entstehen neue IDs. Resolve liefert keine Abfrage. Ready prüft ausschließlich den Projektzähler. Der bisherige Schalter Step.Manual sperrt den automatischen Step-Abschluss unabhängig von Aufgaben und bleibt unverändert.

Progress.Tasks speichert positive Mengen je PhaseKey und Anforderungs-ID. Kein Feld bedeutet null Fortschritt. Der explizite Elternabschluss füllt betroffene Aufgaben nach bestehender Bestätigung. Wiederöffnen des Elternteils erhält Mengen. Reduktion der Aufgabe öffnet ihre abgeschlossenen Eltern. Migration übernimmt passende IDs, begrenzt beim Senken und öffnet beim Erhöhen. Reset und Projektkopie starten ohne Fortschritt. Kein Umschreiben beim Laden alter Daten. Speicherung über den bisherigen validierten Dateiaustausch und Sicherungen.

### Projektbezogener Bestand

InventoryOptions.ManualStock gehört zum Projektentwurf, fehlt standardmäßig und ist dann falsch. Project.Counts enthält je Item-ID ein optionales Paar nicht negativer Int32-Mengen. SetStock schreibt beide Qualitäten atomar nach Status- und Revisionsprüfung. Kein Eintrag bedeutet unbekannt, 0/0 ist ein bestätigter Bestand. Balance.Calculate ignoriert im manuellen Modus den Snapshot vor jeder Validierung und verwendet denselben exklusiven Qualitätspool wie im automatischen Modus. Erfassung oder Moduswechsel schreiben keinen Inventarcache. Die unabhängige Aktualisierung durch Allagan Tools bleibt bestehen.

Projektkopie übernimmt die vom Datenträger neu gelesenen Werte. Weder die Objekte noch spätere Änderungen werden geteilt. Reset und Vorlagenaktualisierung erhalten die Werte, auch für vorübergehend nicht benötigte Items. Ältere Clients können neu verwendete Felder wegen strikter JSON-Prüfung nicht lesen. Kein Downgrade mit neuen Dateien.

## 0.3.8.0 · Herkunft der Materialdeckung

Balance.Calculate bleibt die einzige Quelle der Zuteilung. Demand.Allocated zählt ausschließlich angerechnete Bestände, Covered addiert Completed, Shortfall zieht die Zuteilung vom Rest ab. CoveragePercent liefert den ungerundeten Prozentwert. Nur bei Rest null sind auch ohne Inventarnachweis null Zuteilung, null Fehlmenge und volle Deckung bekannt. Nq, Hq, Credited und Missing behalten ihre bisherige Semantik.

Balance.Origins erhält dasselbe Projekt im selben Zustand wie Calculate und einen MaterialKey einschließlich Qualität. Es zerlegt nur passende Phasen über dieselbe Divide-Funktion wie Portions. Der unverteilte Anteil (Guid.Empty) kommt zuerst, danach die Steps in ihrer Reihenfolge. Geschlossene Anteile beanspruchen keinen Bestand. PhaseKey unterscheidet Instanzen und Phasen auch bei identischen Namen. Keine persistierten Felder oder Migration.

Die Materialansicht adaptiert ausschließlich die Tabellenbeschriftung, CoverageBar und TraceTooltip aus ImGuiLab ac79beb. Coverage.Trace gruppiert Origins in stabiler Reihenfolge nach Instanz-ID. Auch bei älteren phasenweise geordneten Projekten ändert die Gruppierung keine Zuteilung. Nur der überfahrene Balken erzeugt den Nachweis, mit höchstens sechs Anteilen pro Seite. Die Projekt- und Materialkennung begrenzt den temporären Seitenzustand. Canvas und die vorhandene Verlaufseinstellung bleiben maßgeblich.

Filters.Apply kombiniert die Namenssuche und sechs numerische Bedingungen. Restbedarf und Bestand inklusive Überschuss bleiben getrennt von Gesamtbedarf und Deckung. Die Fehlmenge verwendet Shortfall. Der Prozentfilter vergleicht den auf ganze Prozent gerundeten Anzeigewert, die Sortierung den genauen Anteil. Unbekannte Werte erfüllen keine aktive numerische Bedingung für das betroffene Feld.

## Vorlagenaustausch · Format 1

`ProjectTrackerPreset:1:` + Standard-Base64 über 32 Bytes SHA-256 des komprimierten Inhalts, gefolgt von genau einem Brotli-Datenstrom mit UTF-8-JSON. Die Prüfsumme erkennt Übertragungsfehler und beweist keine Urheberschaft. Keine Verschlüsselung. Die Austauschversion ist unabhängig von Pluginversion und lokalem Schema. Inkompatible Änderungen erfordern eine neue Austauschversion und einen eigenen Leser. Version 1 verlangt alle gespeicherten Definitionsfelder einschließlich Individual, außer Version, Created und Modified. Keine unbekannten oder doppelten Felder.

PresetExchange prüft Größe (2 Mi Zeichen ASCII, entpackt 4 MiB), vollständigen Datenstrom, JSON-Tiefe bis 16, maximal 512 Instanzen und 512 Rollen, 2048 Phasen, je Liste bis 2048 Steps, Materialien oder Ziele und zusammen bis 20000 Einträge dieser drei Arten. Namen bis 1024, Beschreibungen bis 32768 UTF-16-Einheiten. Prüfung von Identitäten, Gruppentypen und Verweisen vor der Domänenprüfung über Validation.Errors. Preset.Duplicate ersetzt beim Export und erneut beim Import alle internen Identitäten samt Verweisen. Rollen bleiben Definitionen, persönliche Bindungen liegen ausschließlich im Projekt. Freitexte werden unverändert geteilt.

PresetStore.Import prüft Katalogziele über den Aufrufer, löst Namenskollisionen ohne Beachtung der Großschreibung mit (2), (3) usw. auf und nutzt Save mit Itemprüfung und atomarer Speicherung als lokale Version 1. Am Längenlimit wird nur bei Kollision das Namensende zugunsten des Zusatzes gekürzt. Keine Änderung des lokalen Formats oder Migration.

### Benachrichtigungen zum Vorlagenaustausch

Die Library übergibt das lokalisierte Aktionsergebnis einmal an Dalamuds INotificationManager (Success oder Error, InitialDuration 10 s, ExtensionDurationSinceLastInterest null Sekunden, UserDismissable aktiv). Die Fenster zeichnen dafür keine eigene Meldung. Das gemeinsame Feld notice bleibt für andere Vorgänge unverändert.
