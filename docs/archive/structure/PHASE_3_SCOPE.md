# Phase 3 – verbindlicher Funktionsumfang

# Teil B – Architektur und Core

## 4. Grundlegende Anforderungen

Der Project Tracker bleibt ein universelles, modulares und datengetriebenes Plugin.

Es darf keine projektspezifische Sonderlogik für Zodiac Relics, Submarines, Crafting, Gardening oder andere Anwendungsfälle entstehen.

Weiterhin gelten:

- Ausschließlich lesender Zugriff auf Spielinformationen.
- Keine Automatisierung von Spielaktionen.
- Keine Manipulation fremder Plugin-Daten.
- Allagan Tools bleibt die maßgebliche optionale Inventardatenquelle.
- Verwendung öffentlicher Schnittstellen.
- Keine unnötigen zusätzlichen Abhängigkeiten.
- Trennung zwischen Definition, Fortschritt, Datenbeschaffung, Berechnung und Darstellung.
- Keine getrennte DEV-/LIVE-Installation.
- Beibehaltung des bestehenden Release- und Distributionssystems.

Automatische Fortschrittserfassung bezeichnet ausschließlich die Auswertung lesend erfasster Informationen.

## 5. Umgang mit bisherigen Entwicklungsdaten

Sämtliche bisher vorhandenen Projekte und Presets wurden ausschließlich für Entwicklungs- und Debuggingzwecke erstellt.

Der Auftraggeber erteilt ausdrücklich die Freigabe, sämtliche bisherigen Testprojekte und Test-Presets zu entfernen.

Dies gilt unabhängig davon, ob ihre Entfernung für den Architekturumbau zwingend erforderlich ist.

Vorgaben:

- Vor der Entfernung ein Backup erstellen.
- Keine unnötigen Kompatibilitätsschichten für das bisherige Entwicklungsdatenmodell implementieren.
- Plugin-Konfiguration und Allagan-Tools-Inventarcache erhalten.
- Automatisierte Tests, Regressionstests und technische Dokumentation erhalten beziehungsweise an die neue Architektur anpassen.
- Die reguläre Preset-Versionierung und Preset-Migration weiterhin unterstützen.

Eine vollständige Migration der bisherigen Testprojekte in das neue Instanzmodell ist ausdrücklich nicht erforderlich.

Neue Testprojekte werden bei der späteren Ingame-Abnahme über die reguläre Benutzeroberfläche erstellt.

## 6. Neues Instanzmodell

Die bisherige gemeinsame Strukturdefinition mehrerer Instanzen wird durch unabhängige Instanzdefinitionen ersetzt.

Die grundlegende Hierarchie lautet:

```text
Project
 └─ Instance
     └─ Phase
         └─ Step
```

Requirements können auf Phasen- und Step-Ebene definiert werden.

Projekt und Instanz dienen als übergeordnete strukturelle Ebenen und besitzen keine eigenen direkten Requirements.

Jede Instanz besitzt ihre eigene vollständige Definition:

- Name.
- Phasen.
- Steps.
- Requirements.
- Materialmengen.
- Reihenfolgen.
- Automatisierungseinstellungen.

Instanzen dürfen vollständig unterschiedliche Strukturen besitzen.

Beispiel:

```text
Submarine Parts
 ├─ Whale
 │   ├─ Hull
 │   ├─ Stern
 │   └─ Bridge
 ├─ Unkiu
 │   ├─ Hull
 │   └─ Bow
 └─ Shark
     ├─ Hull
     └─ Bridge
```

Eine Änderung innerhalb der Whale-Instanz darf standardmäßig keine Auswirkungen auf Unkiu oder Shark haben.

### Instanzverwaltung

- Neue Instanzen werden leer erstellt.
- Bestehende Instanzen können dupliziert werden.
- Beim Duplizieren wird die Definition übernommen, nicht der Fortschritt.
- Duplizierte Instanzen sind standardmäßig unabhängig.
- Instanzen können individuell benannt, umbenannt, sortiert und gelöscht werden.
- Stabile interne IDs dürfen sich durch Umbenennung oder Umsortierung nicht verändern.
- Einfache Projekte mit nur einer Instanz müssen ohne unnötige zusätzliche Bedienung möglich sein.

Diese Architektur gilt gleichermaßen für Projekte und Presets.

Materialberechnung, Fortschrittsverwaltung, Persistenz, Validierung und Preset-Migration sind entsprechend anzupassen.

## 7. Synchronisierungsgruppen

Unabhängige Instanzen sind der Standard.

Optional können innerhalb der Project Settings beziehungsweise der entsprechenden Preset-Einstellungen Synchronisierungsgruppen erstellt werden.

Es existieren drei getrennte Gruppentypen:

- Instance Groups.
- Phase Groups.
- Step Groups.

Gruppen benötigen keine individuellen Namen. Automatische Bezeichnungen wie Group 1, Group 2 usw. sind ausreichend.

Intern sind stabile IDs zu verwenden.

### 7.1 Gruppenmitgliedschaft

- Beliebig viele Gruppen pro Hierarchieebene.
- Jedes Element darf maximal einer Gruppe seines Typs angehören.
- Gruppen unterschiedlicher Hierarchieebenen sind voneinander unabhängig.
- Eine Gruppe mit nur einem Mitglied darf bestehen bleiben.
- Leere Gruppen dürfen automatisch entfernt werden.
- Nicht gruppierte Elemente bleiben vollständig unabhängig.

Wird ein bereits gruppiertes Element einer anderen Gruppe hinzugefügt, genügt ein einfacher Bestätigungsdialog:

```text
Whale is already a member of Instance Group 1.
Move to Instance Group 2?

[Cancel] [Move]
```

Bei Bestätigung wird das Element aus der bisherigen Gruppe entfernt und der neuen Gruppe hinzugefügt.

Keine automatische Fusion der Gruppen.

### 7.2 Zuständigkeiten der Gruppen

Instance Groups synchronisieren strukturelle Änderungen auf Instanzebene, insbesondere:

- Reihenfolge zugeordneter Phasen.
- Hinzufügen neuer Phasen.
- Löschen zugeordneter Phasen.

Sie synchronisieren nicht automatisch die Inhalte bereits vorhandener Phasen oder Steps.

Phase Groups synchronisieren insbesondere:

- Requirements der jeweiligen Phase.
- Reihenfolge zugeordneter Steps.
- Hinzufügen neuer Steps.
- Löschen zugeordneter Steps.

Sie synchronisieren nicht automatisch die Requirements bereits vorhandener Steps.

Step Groups synchronisieren insbesondere:

- Requirements der jeweiligen Steps.
- Änderungen an diesen Requirements.

Individuelle Instanznamen, Fortschritt, persönliche Bindungen und manuelle Fortschritts-Overrides werden nicht durch Gruppierungen synchronisiert.

Die Synchronisierung ist granular und darf nicht unbeabsichtigt auf andere Hierarchieebenen übergreifen.

### 7.3 Nachträgliche Gruppierung

Das nachträgliche Gruppieren bestehender Elemente darf deren bisherige Strukturen nicht automatisch angleichen.

Beispiel:

```text
Instance 1
 └─ Baum

Instance 2
 └─ Blatt
```

Werden beide Instanzen gruppiert, behalten sie ihre unterschiedlichen Phasen.

Es darf weder Baum automatisch in Instance 2 noch Blatt automatisch in Instance 1 angelegt werden.

Gleichnamige vorhandene untergeordnete Elemente können für strukturelle Operationen einander zugeordnet werden.

Namen dienen dabei der initialen Zuordnung. Anschließend sollen stabile interne IDs verwendet werden.

Mehrdeutige Zuordnungen dürfen nicht willkürlich aufgelöst werden.

Die initiale Zuordnung gleichnamiger Phasen oder Steps erzeugt nicht automatisch eine Synchronisierung ihrer jeweiligen Inhalte.

Das grundlegende Vorbild ist eine granulare, optionale Synchronisierung vergleichbar mit der Channel- und Berechtigungsstruktur von Discord, nicht eine erzwungene vollständige Gleichheit aller gruppierten Elemente.

### 7.4 Neue Elemente innerhalb bestehender Gruppen

Wird innerhalb einer bereits gruppierten Instanz eine neue Phase erstellt:

- Wird diese Phase in allen Instanzen der Gruppe erstellt.
- Die neu erstellten Phasen werden automatisch einer gemeinsamen Phase Group zugeordnet.

Wird innerhalb einer bereits gruppierten Phase ein neuer Step erstellt:

- Wird dieser Step in allen Phasen der Gruppe erstellt.
- Die neu erstellten Steps werden automatisch einer gemeinsamen Step Group zugeordnet.

Dadurch bleiben neu gemeinsam erstellte Strukturen auch auf ihrer jeweiligen Ebene synchronisiert.

Bestehende individuelle Strukturen bleiben davon unberührt.

Beim Löschen werden ausschließlich tatsächlich zugeordnete beziehungsweise synchronisierte Elemente berücksichtigt.

Keine Löschung aufgrund lediglich ähnlicher Namen.

### 7.5 Aufheben von Gruppierungen

Gruppierungen können jederzeit aufgehoben werden.

Dabei bleiben sämtliche bestehenden Definitionen und Fortschrittszustände erhalten.

Lediglich zukünftige Synchronisierungen entfallen.

### 7.6 Optionale Strukturfusion

Zusätzlich zur normalen Gruppierung soll eine ausdrücklich ausgelöste Funktion zur nachträglichen Angleichung bestehender Strukturen angeboten werden.

Arbeitsbezeichnung: Merge Structures.

Beispiel:

```text
Vorher:

Instance 1       Instance 2
 └─ Baum          └─ Blatt

Nachher:

Instance 1       Instance 2
 ├─ Baum          ├─ Baum
 └─ Blatt         └─ Blatt
```

Die entsprechenden Elemente werden anschließend sinnvoll synchronisiert.

Die Instanzen bleiben eigenständige Instanzen mit unabhängigem Fortschritt.

Anforderungen:

- Vorschau der geplanten Änderungen.
- Keine automatische Fusion beim normalen Gruppieren.
- Keine willkürliche Überschreibung unterschiedlicher Definitionen.
- Konfliktauflösung bei gleichnamigen Elementen mit unterschiedlichen Inhalten.
- Keine automatische Addition von Materialmengen.
- Fortschritt kompatibler bestehender Elemente erhalten.
- Neue Elemente beginnen ohne historischen Fortschritt.
- Bestehende Materialvalidierung anwenden.
- Backup vor einer destruktiven strukturellen Änderung.

Die konkrete technische Implementierung der Fusion und Konfliktauflösung liegt bei Work.

### 7.7 Technische Anforderungen

Die Synchronisierung muss zentral im Core implementiert werden und darf nicht ausschließlich durch UI-Operationen entstehen.

Insbesondere sicherstellen:

- Keine rekursiven Synchronisierungsschleifen.
- Keine mehrfach ausgeführten Änderungen.
- Keine widersprüchlichen Gruppenmitgliedschaften.
- Konsistente Änderungen über alle betroffenen Elemente.
- Stabile IDs.
- Konsistente Persistenz.
- Korrekte Materialberechnung nach Synchronisierung.
- Erhalt kompatibler Fortschrittszustände.
- Unterstützung innerhalb von Presets und Projekten.
- Berücksichtigung bei Duplizierung, Save as Preset und Preset-Migration.
- Konsistente Behandlung von Änderungen, die gleichzeitig mehrere Gruppentypen betreffen.

Gruppierte Elemente erhalten in der Oberfläche einen dezenten visuellen Hinweis, beispielsweise ein Kettensymbol mit Tooltip.

## 8. Vererbbare automatische Fortschrittserfassung

Die automatische Fortschrittserfassung wird Bestandteil der Projekt- und Preset-Definition.

Im Editor steht eine Checkbox für Automatic Completion auf folgenden Ebenen zur Verfügung:

| Ebene | Geltungsbereich |
|---|---|
| Project | Gesamtes Projekt |
| Instance | Gesamte Instanz |
| Phase | Phase einschließlich untergeordneter Elemente |
| Step | Step einschließlich seiner Requirements |
| Requirement | Einzelnes Requirement |

Die Einstellung wird hierarchisch nach unten vererbt.

Wird beispielsweise ein Step automatisiert, übernehmen sämtliche unterstützten Requirements dieses Steps die automatische Fortschrittserfassung.

Dies gilt auch für später hinzugefügte Requirements.

Wird die Automatisierung einer übergeordneten Ebene aktiviert:

- Untergeordnete Elemente zeigen den geerbten Zustand an.
- Die geerbte Einstellung kann nicht versehentlich auf untergeordneter Ebene deaktiviert werden.
- Ein Tooltip erklärt die Herkunft der Einstellung.

Ist keine übergeordnete Automatisierung aktiv, können einzelne untergeordnete Elemente unabhängig automatisiert werden.

### 8.1 Unterstützte Requirements

Automatische Fortschrittserfassung darf nur dort erfolgen, wo der tatsächliche Zielzustand zuverlässig festgestellt werden kann.

Insbesondere:

- Mount Unlock.
- Job Level.
- Weitere zukünftig unterstützte und zuverlässig auswertbare Requirement-Typen.

Bereits vorhandene Core-Funktionen entsprechend integrieren.

Nicht implementierte Datenprovider werden durch diesen Auftrag nicht automatisch Bestandteil von Phase 3.

### 8.2 Besitz ist nicht Verbrauch

Materialbesitz darf nicht mit Materialverbrauch oder tatsächlicher Herstellung gleichgesetzt werden.

Ein vorhandener Materialbestand bedeutet nicht automatisch, dass ein Step abgeschlossen wurde.

Consumption Requirements und Manual Tasks bleiben manuell, solange kein zuverlässiger und ausdrücklich freigegebener Mechanismus zur Feststellung ihrer tatsächlichen Erfüllung existiert.

Nicht automatisch auswertbare Requirements müssen auch innerhalb automatisierter Hierarchieebenen korrekt manuell bedienbar bleiben.

### 8.3 Laufende Projekte und Overrides

Die bereits implementierten manuellen Korrekturmöglichkeiten bleiben erhalten:

- Manual Confirmation.
- Manual Hold.
- Rückkehr zum definierten automatischen Verhalten.
- Manuelles Wiederöffnen.

Die Definition der Automatisierung erfolgt im Editor.

Laufende Korrekturen können über geeignete Kontextmenüs vorgenommen werden, ohne die Projektdefinition zu verändern.

Weiterhin gelten:

- Active Projects dürfen automatisch ausgewertet und abgeschlossen werden.
- Inactive Projects dürfen nicht automatisch abgeschlossen werden.
- Archived Projects bleiben schreibgeschützt.
- Cached beziehungsweise unbekannte Zustände dürfen nicht eigenmächtig einen dauerhaften automatischen Abschluss auslösen.
- Bereits abgeschlossene historische Fortschritte dürfen nicht unkontrolliert durch spätere Zustandsänderungen verloren gehen.

---

# Teil C – Benutzeroberfläche

## 9. Allgemeine UI-Grundsätze

Die Benutzeroberfläche soll funktional, übersichtlich und platzsparend sein.

Insbesondere lange Itemnamen und umfangreiche Projektstrukturen müssen ausreichend Platz erhalten.

- Keine permanente Sidebar innerhalb des Hauptfensters.
- Keine unnötigen Konfigurationsmöglichkeiten.
- Keine zusätzlichen UI-Komponenten, wenn bestehende Komponenten sinnvoll wiederverwendet werden können.
- Keine unnötigen Bestätigungsdialoge bei gewöhnlichen, reversiblen Aktionen.
- Einheitliche Bedienkonzepte innerhalb des gesamten Plugins.

Work darf technische und visuelle Detailentscheidungen selbst treffen, sofern diese den festgelegten Anforderungen entsprechen.

Pixelgenaue Abstände, Schriftgrößen und Fensterdimensionen werden nicht vorgegeben. Diese werden bei der visuellen Ingame-Abnahme beurteilt.

## 10. Hauptnavigation

Das Hauptfenster besitzt folgende Haupttabs:

```text
Projects | Presets | Settings | Diagnostics
```

Untertabs werden dort verwendet, wo sie eine sinnvolle funktionale Trennung darstellen.

Die bisherige provisorische Debug-Oberfläche wird durch die reguläre Benutzeroberfläche ersetzt.

## 11. Projektnavigation

Projekte können direkt oder innerhalb von Ordnern organisiert werden.

### Ordner

- Genau eine Ordnerebene.
- Keine verschachtelten Ordner.
- Ordner erstellen, umbenennen, sortieren und löschen.
- Projekte in Ordner verschieben oder daraus entfernen.
- Leere Ordner sind erlaubt.
- Das Löschen eines Ordners löscht keine darin enthaltenen Projekte.
- Ordner beeinflussen weder Fortschritt noch Materialberechnung oder Projektstatus.

### Integrierte Navigation

Standardmäßig erfolgt die Navigation über eine horizontale, bei Bedarf scrollbare Leiste.

Ordner können über geeignete Dropdowns geöffnet werden.

Nicht einsortierte Projekte werden direkt angezeigt.

### Separates Navigationsfenster

Unter Settings → Appearance kann zwischen folgenden Darstellungen gewählt werden:

- Integrated.
- Separate Window.

Das separate Navigationsfenster zeigt die Projektstruktur vertikal an.

Es verwendet dieselben Ordner, Projekte und Sortierungen wie die integrierte Navigation.

Bei aktivierter separater Navigation entfällt die horizontale Projektleiste vollständig.

Das Navigationsfenster besitzt eine eigene gespeicherte Fensterposition und Fenstergröße.

Ein geschlossenes Navigationsfenster muss problemlos erneut geöffnet werden können.

## 12. Separate Projektfenster

In der Projektkopfzeile befindet sich neben dem Projektnamen ein Pop-out-Button.

Ein Projekt kann dadurch in einem eigenen Fenster geöffnet werden.

Anforderungen:

- Mehrere unterschiedliche Projekte können gleichzeitig separat geöffnet sein.
- Maximal ein separates Fenster pro Projekt.
- Ein abgekoppeltes Projekt wird nicht gleichzeitig im Hauptfenster dargestellt.
- Erneute Auswahl eines bereits abgekoppelten Projekts fokussiert dessen Fenster.
- Separate Projektfenster besitzen denselben Funktionsumfang wie die integrierte Ansicht.
- Fensterposition und Fenstergröße werden individuell gespeichert.
- Das Schließen eines temporär abgekoppelten Projekts koppelt es nicht unmittelbar wieder an.
- Bei erneuter Auswahl wird es standardmäßig wieder im Hauptfenster geöffnet.
- Temporäre Abkopplung wird nicht automatisch über Neustarts hinweg wiederhergestellt.

Bei Verwendung des separaten Navigationsfensters stehen zusätzlich folgende sinnvolle Optionen zur Verfügung:

- Always open projects in separate windows.
- Restore open project windows on startup.

Die Wiederherstellung geöffneter Projektfenster ist eine unabhängige Option für diesen permanenten Fenstermodus.

Das Hauptfenster darf geschlossen werden können, ohne dadurch automatisch die separaten Navigations- und Projektfenster zu schließen.

Keine mehrfach implementierten Projektansichten. Alle Darstellungsformen verwenden dieselbe zugrunde liegende UI-Komponente.

## 13. Projekterstellung und Projektverwaltung

Ein neues Projekt kann auf zwei Arten erstellt werden:

- Empty Project.
- From Preset.

Ein leeres Projekt benötigt kein Preset und darf intern auch nicht künstlich an ein verstecktes Preset gebunden werden.

Die Projekterstellung öffnet den regulären Editor.

### Projekt-Kontextmenü

Über RMB auf einem Projekt sollen insbesondere folgende Aktionen erreichbar sein:

- Edit Project.
- Rename.
- Duplicate Project.
- Save as Preset.
- Move to Folder.
- Set Status.
- Reset Project.
- Delete Project.
- Project Settings.

Häufig benötigte Aktionen dürfen zusätzlich direkt in der Projektansicht erreichbar sein.

Destruktive Aktionen benötigen eine angemessene Bestätigung.

Die bestehende Reset-Project-Funktion bleibt erhalten und ist an das neue Instanzmodell anzupassen.

Reset Project setzt Fortschrittszustände und zugehörige Overrides zurück, nicht die Projektdefinition, Synchronisierungsgruppen, Inventarquellen, Namen oder sonstige Projekteinstellungen.

## 14. Projektansicht

Die reguläre Projektansicht besitzt zwei Untertabs:

```text
Progress | Materials
```

Ein zusätzlicher Overview-Tab ist nicht erforderlich.

### Projektkopfzeile

Die Kopfzeile enthält insbesondere:

- Projektname.
- Projektstatus.
- Gesamtfortschritt.
- Preset-Referenz, sofern vorhanden.
- Edit.
- Pop-out.
- Inventory-Statusindikator.
- Zugang zu Project Settings.

Die genaue Anordnung darf Work sinnvoll gestalten.

## 15. Progress-Ansicht

Die Projektstruktur wird hierarchisch dargestellt.

```text
Project
 └─ Instance
     └─ Phase
         ├─ Requirements
         └─ Step
             └─ Requirements
```

Alle Ebenen müssen verständlich voneinander unterscheidbar sein.

Requirements werden ausschließlich auf der jeweils vorgesehenen Phasen- beziehungsweise Step-Ebene dargestellt.

### Materialverteilung

Die Phase definiert weiterhin den gesamten Materialbedarf.

Steps erhalten daraus zugeordnete Teilmengen.

Beispiel:

```text
Phase Requirement: 120 Silver Ingots
Step Allocation:   100 Silver Ingots
```

Darstellung in der Progress-Ansicht:

```text
Phase
 ├─ Silver Ingot ×20
 └─ Step
     └─ Silver Ingot ×100
```

In der Materials-Ansicht beträgt der Gesamtbedarf weiterhin 120.

Es darf keine doppelte Darstellung oder Berechnung der zugeordneten Mengen entstehen.

Vollständig auf Steps verteilte Materialien benötigen keine zusätzliche Materialzeile auf Phasenebene.

Auch verfügbare Bestände dürfen nicht mehrfach verschiedenen Requirements gutgeschrieben werden.

Die zentrale Materialberechnung bleibt maßgeblich.

## 16. Ein- und Ausklappverhalten

### Standardverhalten

Bei mehreren Instanzen:

- Alle Instanzen zunächst eingeklappt.
- Untergeordnete Phasen und Steps ebenfalls eingeklappt.

Bei nur einer Instanz:

- Instanz zunächst ausgeklappt.
- Phasen werden initial so weit ausgeklappt, wie dies ohne vertikales Scrollen sinnvoll möglich ist.
- Steps bleiben standardmäßig eingeklappt.

Die initiale Darstellung darf nicht bei jeder Größenänderung des Fensters erneut erzwungen werden.

### Manuelle Bedienung

Kompakte Buttons mit Tooltips:

- Expand All.
- Collapse All.
- Collapse Completed Steps.
- Collapse Completed Phases.

Die beiden letztgenannten Aktionen verändern ausschließlich die jeweils betroffenen abgeschlossenen Elemente.

Keine automatische Ausblendung abgeschlossener Inhalte.

Keine automatische Einklappung allein durch Abschluss eines Elements.

### Speicherung

Unter Appearance steht die Option zur Verfügung:

Remember expanded/collapsed states.

Bei aktivierter Option werden die individuellen Zustände anhand stabiler IDs gespeichert.

Bei deaktivierter Option gilt beim erneuten Öffnen das Standardverhalten.

Neue Elemente erhalten einen sinnvollen Standardzustand.

## 17. Fortschrittsdarstellung

Ein einheitliches visuelles System ist projektweit zu verwenden.

### Fortschritt auf Strukturebene

- Projekt: abgeschlossene Phasen im Verhältnis zu allen relevanten Phasen.
- Instanz: abgeschlossene Phasen im Verhältnis zu allen relevanten Phasen.
- Phase: abgeschlossene Steps im Verhältnis zu allen relevanten Steps.
- Step: Abschlusszustand und zugehörige Requirements.
- Requirements: typgerechte Darstellung des jeweiligen Zielzustands.

Keine künstliche Gewichtung unterschiedlich großer Phasen.

Der tatsächliche Abschlusszustand bleibt maßgeblich.

Eine Phase mit vollständig abgeschlossenen Steps, aber noch offenen direkten Requirements, darf nicht fälschlicherweise als abgeschlossen dargestellt werden.

### Farbsystem

- Rot: fehlend beziehungsweise kein Fortschritt.
- Gelb: teilweise erfüllt.
- Grün: vollständig erfüllt.
- Neutral/Grau: unbekannter Zustand.

Farben dürfen nicht die einzige Informationsquelle sein.

Numerische Angaben, Symbole und Tooltips ergänzen die Darstellung.

### Material-Fortschrittsbalken

Materialnamen werden innerhalb beziehungsweise vor dem Hintergrund ihres Fortschrittsbalkens dargestellt.

Der Balken zeigt proportional den verfügbaren Bestand im Verhältnis zum relevanten verbleibenden Bedarf.

Beispielhafte Darstellung:

```text
Cobalt Ingot       0/100   (0%)
Darksteel Ingot   25/100  (25%)
Rose Gold Ingot   50/100  (50%)
Mythril Ingot     85/100  (85%)
Steel Ingot      100/100 (100%)
```

Anforderungen:

- Gut lesbare Itemnamen.
- Einheitliche Balkenbreiten innerhalb einer Ansicht.
- Numerische Angaben und Prozentwerte.
- Visuelle Füllung auf maximal 100 % begrenzen.
- Überschüsse numerisch korrekt berücksichtigen.
- Unbekannte Bestände nicht als Null darstellen.
- Abgeschlossene Requirements sinnvoll kennzeichnen.
- Tooltips mit relevanten Berechnungsdetails.

Unter Appearance steht eine einfache Auswahl zur Verfügung:

```text
Progress Bar Style: Gradient | Solid
```

Die Fortschrittsbalken selbst sind ein fester Bestandteil der Oberfläche und benötigen keine separate Ein-/Aus-Option.

Das visuelle System soll auch für geeignete numerische Requirements und übergeordnete Fortschrittsanzeigen wiederverwendet werden.

## 18. Inventory-Statusindikator

In der Projektkopfzeile befindet sich ein kompakter globaler Inventory-Indikator.

- Grün: Current.
- Gelb: Cached.
- Rot: Keine verfügbare Inventardatenbasis.

Die bisherigen Definitionen von Current und Cached bleiben bestehen.

Der Indikator erscheint auch in separaten Projektfenstern.

Ein Tooltip enthält relevante Informationen zum Provider, Cache und letzten erfolgreichen Abruf.

Ein manuelles Inventory-Refresh muss über diesen Bereich erreichbar sein.

Keine redundante Statusanzeige neben jedem einzelnen Material.

Unbekannte oder nicht erfasste Bestände müssen weiterhin von tatsächlichen Nullbeständen unterscheidbar bleiben.

Der Inventory-Indikator bezieht sich auf Inventardaten und darf nicht irreführend den Zustand anderer Requirement-Provider repräsentieren.

## 19. Materials-Ansicht

Die Materials-Ansicht zeigt den aggregierten Materialbedarf des Projekts.

Grundlegender Tabellenaufbau:

```text
Name | Required | Amount | Missing | Progress Bar
```

Der Fortschrittsbalken benötigt keine eigene beschriftete Spaltenüberschrift.

Bedeutung:

- Name: Itemname.
- Required: verbleibender Materialbedarf.
- Amount: relevanter verfügbarer Bestand.
- Missing: tatsächlich fehlende Menge.
- Progress Bar: Verhältnis zwischen verfügbarem Bestand und Bedarf.

Die zentrale Materialberechnung muss weiterhin Doppelzählungen verhindern.

Tooltips können ursprünglichen Bedarf, bereits abgeschlossene Mengen, verbleibenden Bedarf, Überschüsse und die Verteilung auf Instanzen beziehungsweise Phasen darstellen.

### Tabellenbedienung

- Spaltenbreiten anpassbar.
- Sinnvolle Spaltenreihenfolge.
- LMB auf Spaltenüberschrift sortiert auf- beziehungsweise absteigend.
- Separates kleines Filtersymbol je filterbarer Spalte.
- Aktive Filter werden visuell hervorgehoben.
- Reset Filters erscheint bei aktiven Filtern.

### Name-Filter

Der Name-Filter dient zugleich als Suchfunktion.

- Teilstrings.
- Groß-/Kleinschreibung unabhängig.
- Wiederverwendung sinnvoller bestehender Suchmechanismen.

Keine zusätzliche permanente Suchleiste.

### Numerische Filter

Für numerische Spalten stehen folgende Filter zur Verfügung:

- All.
- = 0.
- > 0.
- = X.
- < X.
- > X.

X ist eine vom Nutzer eingegebene nichtnegative Ganzzahl.

Pro Spalte gilt ein Filter.

Filter unterschiedlicher Spalten werden mit AND kombiniert.

Beispiele:

- Missing > 0: Fehlende Materialien.
- Required > 0: Noch benötigte Materialien.
- Amount = 0 und Missing > 0: Benötigte Materialien ohne Bestand.
- Amount > 0 und Missing > 0: Teilweise vorhandene Materialien.
- Required > 0 und Missing = 0: Vollständig verfügbare Materialien.

Unbekannte Bestände dürfen nicht als Null in numerische Filter eingehen.

Keine zusätzlichen redundanten Buttons wie Missing Only oder Hide Completed, wenn diese Funktionen bereits durch die Tabellenfilter abgedeckt werden.

## 20. Icons

Icons sollen dort verwendet werden, wo sie zuverlässig aus verfügbaren Spielinformationen bezogen werden können.

Insbesondere:

- Items.
- Jobs.
- Mounts.
- Weitere unterstützte Requirement-Typen.

Work prüft die verfügbaren offiziellen Dalamud- und Lumina-Schnittstellen.

Anforderungen:

- Keine unnötigen zusätzlichen Abhängigkeiten.
- Keine permanenten Textur-Neuanforderungen pro Frame.
- Sinnvolle Ressourcenverwaltung.
- Einheitliche Darstellung.
- Keine unnötige Vergrößerung der Zeilenhöhe.
- Fehlende Icons dürfen die Funktionalität nicht beeinträchtigen.
- Keine willkürlichen Ersatzicons für benutzerdefinierte Phasen oder Steps.

Unter Appearance:

```text
Show Icons
 ├─ In Project View
 ├─ In Materials View
 ├─ In Editors
 └─ In Tooltips
```

Die übergeordnete Checkbox deaktiviert sämtliche darunterliegenden Inhaltsicons.

Individuelle Untereinstellungen bleiben gespeichert und werden bei erneuter Aktivierung wieder angewendet.

Funktions- und Statussymbole sind von dieser Einstellung unabhängig.

---

# Teil D – Editor und Presets

## 21. Gemeinsamer Projekt- und Preset-Editor

Es soll keinen vollständig separaten Editor mit einer abweichenden Projektdarstellung geben.

Der Editor verwendet die reguläre hierarchische Projekt- beziehungsweise Preset-Ansicht und erweitert diese um einen Bearbeitungsmodus.

Beispiel:

```text
Project Name                         [Save] [Cancel]

▼ Instance
    ▼ Phase
        Requirements
        [+ Item] [+ Requirement]

        ▼ Step
            Requirements
            [+ Item] [+ Requirement]

        [+ Step]

    [+ Phase]

[+ Instance]
```

Die zusätzlichen Buttons befinden sich jeweils auf der Ebene, auf der sie benötigt werden.

### Bearbeitungsfunktionen

- Namen und Beschreibungen bearbeiten.
- Instanzen, Phasen und Steps hinzufügen.
- Items und andere unterstützte Requirements hinzufügen.
- Mengen bearbeiten.
- Elemente löschen.
- Elemente duplizieren.
- Elemente umsortieren.
- Automatic Completion konfigurieren.
- Synchronisierungsgruppen verwalten.

Drag & Drop soll dort eingesetzt werden, wo es eine intuitive und zuverlässige Sortierung ermöglicht.

Geeignete Kontextmenüs für seltenere Aktionen verwenden.

### Bearbeitungsdialoge

Beim Hinzufügen beziehungsweise Bearbeiten von Elementen werden geeignete kompakte Eingabedialoge verwendet.

- Save beziehungsweise Bestätigung übernimmt die Eingabe.
- Enter bestätigt eine gültige Eingabe.
- Cancel beziehungsweise Escape verwirft die Eingabe.
- Die normale Bearbeitung betrifft ausschließlich das ausgewählte Element und dessen Instanz.
- Bestehende Synchronisierungsgruppen werden durch den Core berücksichtigt.

Die dauerhafte Synchronisierung erfolgt über das beschlossene Gruppensystem.
Ein zusätzlicher globaler Edit-All-Instances-Modus ist nicht erforderlich.

### Entwurfsmodell

Die Bearbeitung erfolgt in einem Entwurf.

- Dialogbestätigungen ändern zunächst den Entwurf.
- Der übergeordnete Save-Button speichert die vollständige Definition.
- Cancel verwirft den Entwurf.
- Der gespeicherte Projektzustand darf durch abgebrochene Bearbeitungen nicht verändert werden.
- Fortschrittsänderungen und strukturelle Bearbeitungen müssen sauber voneinander getrennt bleiben.
- Keine unbemerkten Teiländerungen am gespeicherten Projekt.

## 22. Item- und Requirement-Auswahl

Die bereits beschlossenen Such- und Bearbeitungsfunktionen sind umzusetzen.

### Itemsuche

- Suche anhand des Namens.
- Groß-/Kleinschreibung unabhängig.
- Teilstrings.
- Wildcards.

Beispiele:

```text
Book of *
* Ingot
Lump of * Wood
*Kukuru*
```

Unterstützung für:

- Mehrfachauswahl.
- Gemeinsame Mengenangabe.
- Individuelle Mengenangaben.
- Batch Add.
- Optional einen Step pro ausgewähltem Item erstellen.

Wildcards dienen ausschließlich der Suche.

Gespeichert werden konkrete Item-IDs und Mengen.

Keine dauerhaft dynamischen Wildcard-Requirements.

### Materialzuordnung

Wird ein Item zu einem Step hinzugefügt, das noch nicht in der Phase existiert:

- Das Item wird automatisch mit der entsprechenden Menge zur Phase hinzugefügt.
- Keine unnötige zusätzliche Bestätigung.

Existiert das Item bereits in der Phase:

- Die Phasengesamtmenge wird nicht automatisch erhöht.
- Die bestehende Materialverteilung und Validierung bleiben maßgeblich.

Beim Entfernen eines Items aus einem Step oder beim Löschen eines Steps bleibt die Phasengesamtmenge grundsätzlich erhalten.

## 23. Materialverteilung und Validierung im Editor

Die Phase definiert weiterhin den autoritativen Materialbedarf.

Die Steps definieren Teilzuordnungen dieses Bedarfs.

Live-Farben im Editor:

- Weiß beziehungsweise Standard: Keine Zuordnung.
- Gelb: Teilweise zugeordnet.
- Grün: Vollständig zugeordnet.
- Rot: Überalloziert.

Eine Überallokation ist ein Validierungsfehler.

Eine unvollständige Verteilung ist zulässig.

Tooltips zeigen insbesondere:

- Phasengesamtmenge.
- Zugeordnete Menge.
- Nicht zugeordnete Restmenge.
- Überschreitung.
- Verteilung auf Steps.

Auch eingeklappte Phasen sollen relevante Verteilungsprobleme erkennen lassen.

### Speichern

Temporär ungültige Entwürfe sind während der Bearbeitung erlaubt.

Die vollständige Validierung erfolgt beim Speichern.

Bei Fehlern:

- Sämtliche relevanten Fehler gesammelt anzeigen.
- Betroffene Instanz, Phase, Step und Requirement eindeutig identifizieren.
- Mengenabweichungen verständlich darstellen.
- Entwurf vollständig erhalten.
- Keine Änderung der zuletzt gültigen gespeicherten Definition.

Dies gilt ausdrücklich auch für Fehler, die durch Synchronisierungsgruppen oder Strukturfusionen entstehen.

Keine automatische Korrektur von Materialmengen ohne Nutzerentscheidung.

Die Berechnungs- und Validierungslogik muss zentral wiederverwendet werden.

## 24. Preset-Verwaltung

Der Presets-Tab besitzt zwei Untertabs:

```text
Built-in | Custom
```

Presets werden grundsätzlich wie Projekte dargestellt und verwaltet.

Unterschiede ergeben sich ausschließlich aus ihrem Charakter als Vorlage.

### Custom Presets

- Erstellen.
- Bearbeiten.
- Umbenennen.
- Duplizieren.
- Löschen.
- Ordnerverwaltung.
- Create Project.

### Built-in Presets

- Anzeigen.
- Create Project.
- Als Custom Preset duplizieren.
- Schreibgeschützt.

Built-in-Presets werden noch nicht in Phase 3 erstellt.

Der entsprechende Bereich darf zunächst leer sein.

### Darstellung

Presets verwenden dieselben strukturellen UI-Komponenten wie Projekte.

Nicht benötigte projektspezifische Informationen entfallen:

- Kein tatsächlicher Projektfortschritt.
- Keine Fortschrittscheckboxen für laufende Projekte.
- Keine persönliche Inventarberechnung.
- Kein Inventory-Indikator.

Der definierte Materialbedarf und sämtliche strukturellen Requirements bleiben sichtbar.

Der Bearbeitungsmodus verwendet dieselbe Editor-Komponente wie Projekte.

## 25. Save as Preset

Über das Projekt-Kontextmenü kann ein bestehendes Projekt als Custom Preset gespeichert werden.

Die Aktion öffnet einen Preset-Entwurf.

Übernommen werden insbesondere:

- Instanzen und Instanznamen.
- Phasen.
- Steps.
- Requirements.
- Materialmengen.
- Beschreibungen.
- Reihenfolgen.
- Synchronisierungsgruppen.
- Automatic-Completion-Einstellungen.
- Sonstige vorlagenrelevante Definitionen.

Nicht übernommen werden:

- Projektfortschritt.
- Projektstatus.
- Persönliche Bindungen.
- Inventarbestände.
- Individuelle Inventarquellenauswahl.
- Manuelle Fortschritts-Overrides.
- Fensterzustände.

Das ursprüngliche Projekt bleibt unverändert.

Es wird nicht automatisch mit dem neu erstellten Preset verknüpft.

## 26. Preset-Referenz und Synchronisierung

Die bisherige Entscheidung, den Preset-Namen bei individuell veränderten Projekten auszublenden, wird ersetzt.

Ein Projekt mit Preset-Referenz zeigt den Preset-Namen dauerhaft an.

### Darstellung

| Zustand | Anzeige |
|---|---|
| Projektdefinition entspricht dem aktuellen Preset | Normale Textfarbe |
| Projektdefinition unterscheidet sich vom aktuellen Preset | Gelb |
| Projekt ohne Preset-Referenz | Keine Anzeige |

Gelb bedeutet ausschließlich, dass eine strukturelle Differenz besteht.

Es ist unerheblich, ob diese Differenz durch Änderungen am Projekt, am Preset oder an beiden entstanden ist.

### Vergleichsrelevante Informationen

Insbesondere:

- Instanzen einschließlich ihrer Namen.
- Phasen und Steps einschließlich Namen und Beschreibungen.
- Requirements und Materialmengen.
- Reihenfolgen.
- Synchronisierungsgruppen.
- Automatic-Completion-Einstellungen.
- Weitere vorlagenrelevante strukturelle Eigenschaften.

Nicht vergleichsrelevant:

- Projektname.
- Projektfortschritt.
- Projektstatus.
- Inventarquellenauswahl.
- Persönliche Bindungen.
- Manuelle Fortschritts-Overrides.
- Ordnerzugehörigkeit.
- Fenster- und Darstellungszustände.

Der Vergleich muss auf der fachlichen Definition basieren. Unterschiedliche interne IDs allein dürfen nicht fälschlicherweise eine strukturelle Abweichung erzeugen.

### Synchronisierungsdialog

Ein Klick auf den gelben Preset-Namen öffnet eine Vergleichs- und Synchronisierungsansicht.

Anforderungen:

- Unterschiede verständlich darstellen.
- Neue, entfernte und veränderte Elemente erkennen.
- Individuelle Änderungen berücksichtigen.
- Bestehende Konfliktauflösungsmechanismen wiederverwenden und an das neue Instanzmodell anpassen.
- Nutzerentscheidung bei tatsächlichen Konflikten.
- Keine unbemerkte Überschreibung individueller Änderungen.
- Kompatiblen Fortschritt erhalten.
- Geänderte Requirements korrekt neu bewerten.
- Ungültig gewordene Bindungen und Overrides behandeln.
- Backup vor der Anwendung.
- Abbruch ohne Änderung ermöglichen.

Die vorhandene interne Preset-Versionierung und gemeinsame Vergleichsbasis bleiben erhalten.

Versionsnummern müssen nicht dauerhaft in der Projektansicht angezeigt werden.

Gelöschte oder nicht verfügbare Presets dürfen bestehende Projekte nicht unbrauchbar machen.

---

# Teil E – Einstellungen und Diagnostics

## 27. Project Settings

Projektbezogene Einstellungen werden zentral innerhalb der Project Settings verwaltet.

Dazu gehören insbesondere:

- Inventarquellenauswahl.
- Synchronisierungsgruppen.
- Optionale Strukturfusion.
- Weitere tatsächlich benötigte projektbezogene Einstellungen.

Keine unnötige Aufteilung in zusätzliche Einstellungsseiten.

### Inventarquellen

Einfache Checkboxen für die unterstützten Inventarquellen:

- Character Inventory.
- Crystals.
- Saddlebags.
- Premium Saddlebags.
- Retainer.
- FC Chest.

Persönliche Inventarquellen sind standardmäßig aktiviert.

FC Chest ist standardmäßig deaktiviert.

Die Einstellungen gelten projektbezogen.

Keine zusätzlichen Inventarprovider implementieren.

Die bereits vorhandene Core-Unterstützung individueller Owner-Auswahl darf erhalten bleiben. Eine unnötig komplexe Inventarquellenverwaltung ist nicht Bestandteil dieses UI-Auftrags.

## 28. Globale Settings

Globale Einstellungen sollen ausschließlich dort angeboten werden, wo tatsächlich unterschiedliche Nutzerpräferenzen oder Anwendungsfälle bestehen.

Insbesondere unter Appearance:

- Project Navigation: Integrated / Separate Window.
- Always open projects in separate windows.
- Restore open project windows on startup.
- Remember expanded/collapsed states.
- Progress Bar Style: Gradient / Solid.
- Show Icons einschließlich sinnvoller Unteroptionen.

Kontextabhängige Optionen nur dort anzeigen beziehungsweise aktivieren, wo sie relevant sind.

Einstellungen sollen nach Möglichkeit unmittelbar wirksam werden und persistent gespeichert werden.

### Verbindlicher Designgrundsatz

Keine Einstellungen ausschließlich deshalb implementieren, weil eine Eigenschaft technisch konfigurierbar wäre.

Beispiele für unerwünschte Konfigurationsmöglichkeiten:

- Beliebige Icongrößen.
- Beliebige Zeilenabstände.
- Beliebige Positionen einzelner UI-Elemente.
- Unnötige Transparenzeinstellungen.
- Separate Aktivierung einer Funktion, die ohnehin ein fester Bestandteil der Oberfläche ist.

Eine Auswahl zwischen Gradient und Solid benötigt beispielsweise keine zusätzliche Checkbox zum Aktivieren der Fortschrittsbalken.

Sinnvolle Standardwerte haben Vorrang vor unnötiger Konfigurierbarkeit.

## 29. Diagnostics

Die bisherige provisorische Debug-Oberfläche wird durch einen Diagnosebericht ersetzt.

Der Diagnostics-Tab enthält:

- Eine lesbare, scrollbare Darstellung des Diagnoseberichts.
- Refresh.
- Copy to Clipboard.
- Export als Datei.

Alle Darstellungs- und Exportfunktionen verwenden dieselbe Datenbasis.

Ziel ist es, dem Entwickler beziehungsweise Work eine möglichst vollständige Fehleranalyse zu ermöglichen, ohne zwingend Zugriff auf das laufende Spiel zu benötigen.

### Eigenverantwortung von Work

Work entscheidet anhand der tatsächlichen Implementierung eigenständig, welche technischen Informationen, Zustände, Ereignisse, Fehler und Berechnungsergebnisse in den Diagnosebericht aufgenommen werden müssen.

Der Diagnoseumfang wird bewusst nicht abschließend vorgegeben.

Anforderungen:

- Für technische Fehleranalysen ausreichend aussagekräftig.
- Verständlich und strukturiert.
- Keine Zugangsdaten.
- Keine unnötigen personenbezogenen Daten.
- Soweit sinnvoll konsistente Anonymisierung persönlicher Identifikatoren.
- Keine Veränderung von Projektfortschritt oder gespeicherten Daten durch die Diagnoseerstellung.
- Keine unkontrolliert wachsenden Logs.
- Bei zukünftigen Funktionserweiterungen entsprechend pflegbar.

Die bisherigen Testprojekt-Generatoren und provisorischen Debug-Bedienelemente können entfernt werden.

Reguläre Funktionen müssen über die normale Plugin-Oberfläche erreichbar sein.

---

# Teil F – Umsetzung und Qualitätssicherung

## 30. Interne Arbeitspakete

Phase 3 soll vollständig umgesetzt werden.

Aufgrund des Umfangs ist eine interne Unterteilung vorgesehen.

### Arbeitspaket A – Core-Redesign

- Unabhängige Instanzdefinitionen.
- Anpassung des Datenmodells.
- Synchronisierungsgruppen.
- Strukturfusion.
- Vererbbare automatische Fortschrittserfassung.
- Materialberechnung.
- Persistenz.
- Preset-Migration.
- Regressionstests.

### Arbeitspaket B – UI-Grundstruktur

- Hauptnavigation.
- Projekt- und Preset-Navigation.
- Ordner.
- Fensterverwaltung.
- Pop-out.
- Gemeinsame UI-Komponenten.
- Settings-Grundstruktur.

### Arbeitspaket C – Projektansichten

- Progress.
- Materials.
- Fortschrittsbalken.
- Farbsystem.
- Filter.
- Sortierung.
- Icons.
- Inventory-Indikator.

### Arbeitspaket D – Editor und Verwaltung

- Gemeinsamer Editor.
- Projekterstellung.
- Preset-Erstellung.
- Item- und Requirement-Auswahl.
- Synchronisierungsgruppenverwaltung.
- Strukturfusion.
- Validierung.
- Save as Preset.
- Preset-Vergleich und Synchronisierung.

### Arbeitspaket E – Abschluss

- Diagnostics.
- Vollständige Regressionstests.
- Abschließende Dokumentationsprüfung.
- Release-Build.
- Distribution.
- Ingame-Abnahmevorbereitung.

Diese Unterteilung dient der internen Organisation.

Eine separate Freigabe nach jedem Arbeitspaket ist nicht erforderlich.

Work darf die Reihenfolge technisch sinnvoll anpassen oder umfangreiche Arbeitspakete weiter unterteilen.

Grundlegende Architekturentscheidungen sollen jedoch abgeschlossen sein, bevor darauf aufbauende UI-Komponenten final implementiert werden.

### Verbindliche Abschlussanforderung je Arbeitspaket

Vor Beginn des nächsten Arbeitspakets sind die in Abschnitt 2 und 3 definierten Dokumentations- und Checkpoint-Anforderungen vollständig zu erfüllen.

Insbesondere:

- Relevante Tests durchführen.
- Testergebnisse dokumentieren.
- PHASE_3_PROGRESS.md aktualisieren.
- Betroffene Repository-Dokumentationen aktualisieren.
- Entwicklungsstand committen.
- Entwicklungsstand pushen.
- Konkreten Wiedereinstiegspunkt dokumentieren.

Diese Anforderungen gelten ebenfalls für zusätzlich gebildete Arbeitspakete und wesentliche Zwischenmeilensteine.

## 31. Technische Tests

Sämtliche bisherigen fachlich weiterhin relevanten Tests müssen erhalten oder an die bewusst geänderte Architektur angepasst werden.

Tests dürfen nicht lediglich entfernt werden, um eine erfolgreiche Testausführung zu erreichen.

Neue automatisierte Tests müssen insbesondere folgende Bereiche abdecken.

### Unabhängige Instanzen

- Unterschiedliche Phasen und Steps.
- Unterschiedliche Requirements und Mengen.
- Individuelle Änderungen.
- Duplizierung ohne Fortschrittsübernahme.
- Umbenennung und Sortierung.
- Korrekte aggregierte Materialberechnung.
- Unabhängiger Fortschritt.
- Löschen einzelner Instanzen.
- Erhalt stabiler IDs.

### Synchronisierungsgruppen

- Gruppierung ohne nachträgliche Strukturangleichung.
- Eindeutige Mitgliedschaften.
- Verschieben zwischen Gruppen.
- Aufheben von Gruppierungen.
- Synchronisierte Sortierung.
- Hinzufügen und Löschen zugeordneter Elemente.
- Automatische Gruppierung neu gemeinsam erstellter Phasen und Steps.
- Unterschiedliche Gruppen auf unterschiedlichen Hierarchieebenen.
- Keine unbeabsichtigte Synchronisierung anderer Ebenen.
- Keine rekursiven Synchronisierungsschleifen.
- Keine doppelte Anwendung von Änderungen.
- Gleichnamige und unterschiedlich benannte Elemente.
- Mehrdeutige Zuordnungen.
- Persistenz der Gruppen.
- Erhalt individueller Fortschrittszustände.

### Strukturfusion

- Zusammenführen unterschiedlicher Strukturen.
- Gleichnamige Elemente mit identischen Definitionen.
- Gleichnamige Elemente mit unterschiedlichen Definitionen.
- Konfliktauflösung.
- Abbruch ohne Änderungen.
- Erhalt kompatibler Fortschrittszustände.
- Validierungsfehler nach einer Fusion.
- Backup und sichere Speicherung.

### Automatic Completion

- Automatisierung auf jeder unterstützten Hierarchieebene.
- Vererbung auf untergeordnete Elemente.
- Vererbung auf neu hinzugefügte Elemente.
- Unabhängige Automatisierung einzelner Requirements.
- Manuelle Requirements innerhalb automatisierter Strukturen.
- Manual Hold.
- Manual Confirmation.
- Manuelles Wiederöffnen.
- Active, Inactive und Archived.
- Current, Cached und Unknown.
- Kein automatischer Verbrauchsabschluss allein durch Materialbesitz.

### Materialberechnung

- Unterschiedliche Materialanforderungen verschiedener Instanzen.
- Korrekte Aggregation.
- Keine doppelte Berücksichtigung verfügbarer Bestände.
- HQ-/NQ-Behandlung.
- Phasengesamtbedarf und Step-Zuordnungen.
- Nicht zugeordnete Restmengen.
- Überallokationen.
- Synchronisierte Änderungen.
- Unterschiedliche Inventarquellenauswahl.
- Unbekannte Bestände.
- Current- und Cached-Daten.
- Reset Project.

### Editor und Persistenz

- Leere Projekte ohne Preset.
- Neue Presets.
- Gültige und ungültige Entwürfe.
- Gesammelte Validierungsfehler.
- Save und Cancel.
- Unveränderte gespeicherte Definition bei ungültigen Entwürfen.
- Duplizierung.
- Stabile IDs.
- Speicherung und Wiederherstellung.
- Backup-Verhalten.
- Konsistenz nach Plugin- und Spielneustarts.

### Preset-Verwaltung

- Create Project.
- Save as Preset.
- Unabhängigkeit mehrerer Projekte desselben Presets.
- Strukturelle Gleichheit.
- Individuelle Abweichungen.
- Abweichende Instanznamen.
- Änderungen am Preset.
- Änderungen an Projekt und Preset.
- Synchronisierungsgruppen innerhalb von Presets.
- Konfliktauflösung.
- Erhalt kompatibler Fortschrittszustände.
- Gelöschte Presets.
- Projekte ohne Preset.

### UI-nahe Logik

Soweit sinnvoll automatisiert testbar:

- Tabellenfilter.
- Kombination mehrerer Filter.
- Numerische Filter mit unbekannten Werten.
- Sortierung.
- Ordnerverwaltung.
- Fensterzustände.
- Ein- und Ausklappzustände.
- Appearance-Einstellungen.
- Icon-Einstellungen.
- Diagnoseberichtserstellung.

Die konkrete Anzahl und Aufteilung der Tests bestimmt Work anhand der tatsächlichen Implementierung.

Nicht automatisiert testbare UI-Funktionen werden Bestandteil der Ingame-Abnahmematrix.

## 32. Ingame-Abnahme

Work erstellt eine strukturierte Ingame-Abnahmematrix.

Die Tests sollen möglichst realistische und nachvollziehbare Anwendungsfälle verwenden.

Neue Testprojekte werden über die reguläre Benutzeroberfläche erstellt.

Insbesondere folgende Szenarien berücksichtigen:

1. Erstellung eines einfachen Projekts ohne Preset.
2. Erstellung eines Projekts mit mehreren unabhängigen Instanzen.
3. Duplizierung einer Instanz.
4. Unterschiedliche Phasen und Steps innerhalb verschiedener Instanzen.
5. Nachträgliche Gruppierung ohne Strukturangleichung.
6. Synchronisiertes Hinzufügen einer Phase.
7. Automatische Gruppierung neu erstellter Phasen.
8. Synchronisiertes Hinzufügen eines Steps.
9. Verschieben zwischen Synchronisierungsgruppen.
10. Aufheben einer Gruppierung.
11. Optionale Strukturfusion.
12. Materialzuordnung und Live-Validierung.
13. Ungültiger Entwurf und Fehleranzeige beim Speichern.
14. Automatische Fortschrittserfassung und Vererbung.
15. Manuelle Requirements innerhalb automatisierter Strukturen.
16. Manuelle Overrides.
17. Materials-Tabelle einschließlich Sortierung und Filter.
18. Wechsel zwischen integrierter und separater Navigation.
19. Ordnerverwaltung.
20. Temporäre und permanente Projektfenster.
21. Fensterwiederherstellung.
22. Ein- und Ausklappverhalten.
23. Appearance- und Icon-Einstellungen.
24. Inventarquellenauswahl.
25. Current, Cached und fehlende Inventardaten.
26. Save as Preset.
27. Projekterstellung aus einem Preset.
28. Gelbe Preset-Referenz bei struktureller Abweichung.
29. Preset-Synchronisierung und Konfliktauflösung.
30. Reset Project.
31. Persistenz nach Neustart.
32. Diagnostics-Anzeige, Clipboard und Dateiexport.

Work darf sinnvolle weitere Tests ergänzen und zusammengehörige Szenarien effizient kombinieren.

Die Abnahmematrix soll keine unnötigen Wiederholungen bereits ausreichend getesteter Funktionen erzeugen.

Nicht durchgeführte Ingame-Tests sind ausdrücklich als offen zu kennzeichnen.

Work darf keine manuelle Ingame-Abnahme behaupten, die tatsächlich nicht stattgefunden hat.

## 33. Build, Release und Distribution

Nach Abschluss der Implementierung:

- Vollständigen Build durchführen.
- Vollständige automatisierte Test-Suite ausführen.
- Relevante Warnungen und Fehler beseitigen.
- Bestehende CI/CD-Prozesse verwenden.
- Release-Artefakte erzeugen.
- Plugin-Manifest und Custom Repository prüfen.
- Konsistenz zwischen Plugin-Version, Manifest und Release-Artefakten sicherstellen.
- ZIP-Inhalt und Prüfsummen verifizieren.
- Bestehenden Installations- und Updatepfad erhalten.

Vorgesehene Versionsnummer für Phase 3:

`0.3.0.0`

Sofern technische Gründe eine abweichende Versionsnummer erforderlich machen, ist dies nachvollziehbar zu dokumentieren.

Keine zusätzliche DEV-Installation.

Kein zweiter Plugin-InternalName.

Keine zweite parallele Release-Struktur.

Die bisherigen Installationen sollen über den bestehenden Distributionsweg aktualisiert werden können.

Die ausdrücklich freigegebene Entfernung bisheriger Testdaten ist dabei kontrolliert umzusetzen.

## 34. Abschließende Dokumentation

Nach Abschluss aller Arbeitspakete ist eine vollständige Konsistenzprüfung der Repository-Dokumentation durchzuführen.

Insbesondere:

- [README.md](../../../README.md)
- [AGENTS.md](../../../AGENTS.md)
- [ARCHITECTURE.md](../../../ARCHITECTURE.md)
- [ROADMAP.md](../../../ROADMAP.md)
- [CHANGELOG.md](../../../CHANGELOG.md)
- [KNOWN_ISSUES-0.3.9.1.md](../history/KNOWN_ISSUES-0.3.9.1.md)
- PHASE_3_PROGRESS.md

Erstelle zusätzlich:

`PHASE_3_ABSCHLUSS.md`

Der Abschlussbericht muss insbesondere enthalten:

- Zusammenfassung des Entwicklungsauftrags.
- Tatsächlich implementierter Funktionsumfang.
- Abgeschlossene Arbeitspakete.
- Architekturänderungen.
- Änderungen am Instanzmodell.
- Funktionsweise der Synchronisierungsgruppen.
- Funktionsweise der Strukturfusion.
- Vererbbare automatische Fortschrittserfassung.
- Neue UI-Struktur.
- Projekt- und Preset-Editor.
- Preset-Synchronisierung.
- Umgang mit bisherigen Testdaten.
- Build- und Testergebnisse.
- Release-Version.
- Relevante CI-/Release-Referenzen.
- Bekannte Fehler und Einschränkungen.
- Noch offene Ingame-Tests.
- Abweichungen vom Entwicklungsauftrag.
- Begründung relevanter eigenständig getroffener Entscheidungen.
- Empfehlungen für die anschließende Ingame-Abnahme.

Implementiert, automatisiert getestet, manuell getestet und durch den Auftraggeber abgenommen sind eindeutig voneinander zu unterscheiden.

Die technische Fertigstellung durch Work stellt noch keine abschließende Abnahme durch den Auftraggeber dar.

---

# Teil G – Abgrenzung

## 35. Nicht Bestandteil von Phase 3

Folgende Funktionen werden nicht eigenmächtig vorgezogen:

- Clipboard-basierter Materialimport.
- Regulärer Projekt- und Preset-Import beziehungsweise -Export.
- Umfangreiche Built-in-Presets.
- Zodiac-spezifische Implementierungen.
- Submarine-spezifische Implementierungen.
- Neue umfangreiche Requirement-Provider.
- Native Inventarprovider als Ersatz für Allagan Tools.
- Hybrid-Inventarprovider.
- Automatische Durchführung von Spielaktionen.
- Externe Synchronisierung mit Google Sheets.
- Sonstige nicht ausdrücklich freigegebene Folgephasen.

Der Diagnostics-Export ist ausdrücklich Bestandteil von Phase 3 und von der Abgrenzung regulärer Projekt- und Preset-Exporte ausgenommen.

Die Roadmap bleibt grundsätzlich:

- Phase 3: Core-Redesign, UI und Editor.
- Phase 4: Import und Export.
- Phase 5: Praktische Testprojekte und Usability.
- Phase 6: Built-in-Presets.

Die Roadmap ist entsprechend dem erweiterten Umfang von Phase 3 zu aktualisieren.

