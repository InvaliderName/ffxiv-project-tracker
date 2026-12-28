# Funktionsinventar vor Rendererwechsel

Basis f5cd842, ImGuiLab a8fd5ac. Je Zeile ein prüfbarer Bedienfall oder Zustand. Ziel nennt den Zugang im neuen Renderer. Die [kombinierte Abnahme](UI_INTEGRATION_TESTPLAN.md) ist abgeschlossen. Die letzte Spalte verweist auf Arbeitsabläufe ohne Einzeltestbehauptung.

ID | Funktion | Alt | Bedingung | Logik | Lab-Bereich | Ergänzung | Ziel | Umsetzung | Prüfung
---|---|---|---|---|---|---|---|---|---
F001 | Aufruf per /ptracker | Plugin.Open | geladen | ShowMain und Request | Fenster | Befehl | Fenster / Plugin.Open | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F002 | Pluginmenü öffnen | Plugin.Open | geladen | ShowMain und Request | Fenster | Befehl | Fenster / Plugin.Open | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F003 | Sprache und Fallback | Plugin.Draw + Windows | Client bzw. Meldung | SetLanguage / Dismiss | Fenster | Texte | Fenster / Plugin.Draw + Windows | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F004 | Hinweis schließen | Plugin.Draw + Windows | Client bzw. Meldung | SetLanguage / Dismiss | Fenster | Texte | Fenster / Plugin.Draw + Windows | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F005 | Projekte | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F006 | Vorlagen | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F007 | Einstellungen | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F008 | Diagnose | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 · Ablauf abgeschlossen
F009 | Projekt wählen | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F010 | Offenes Projekt fokussieren | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F011 | Neue Projekte leer | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F012 | Neue Projekte aus Vorlage | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F013 | Ordner anlegen | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F014 | Ordner umbenennen | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F015 | Ordner hoch | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F016 | Ordner runter | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F017 | Ordner entfernen und Einträge behalten | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F018 | In Ordner verschieben | Eintragskontext | Projekt oder Vorlage | Layout.InFolder | Leiste | Rechtsklick | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F019 | Aus Ordner lösen | Eintragskontext | Projekt oder Vorlage | Layout.InFolder | Leiste | Rechtsklick | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 · Ablauf abgeschlossen
F020 | Projekt umbenennen | Actions am Projekt | kein Archiv | Ask / store.Save / Reset | Kontext | Rückfrage | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F021 | Fortschritt zurücksetzen | Actions am Projekt | kein Archiv | Ask / store.Save / Reset | Kontext | Rückfrage | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F022 | Projektkopie | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F023 | Als Vorlage sichern | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F024 | Projekt löschen | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F025 | Aktivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F026 | Deaktivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F027 | Archivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 · Ablauf abgeschlossen
F028 | Eigene Vorlagen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F029 | Built-in Leerzustand | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F030 | Vorlage auswählen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F031 | Vorlage anlegen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F032 | Vorlage umbenennen | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F033 | Vorlage duplizieren | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F034 | Vorlage löschen | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F035 | Vorlagenvorschau | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F036 | Vorlage bearbeiten | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F037 | Projekt daraus erstellen | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 · Ablauf abgeschlossen
F038 | Titel und Beschreibung | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F039 | Projektstatus | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F040 | Phasenfortschritt | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F041 | Aktueller Bestand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F042 | Cache-Zustand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F043 | Kein Bestand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F044 | Verbindung und Abrufzeit | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F045 | Bestand aktualisieren | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F046 | Auslagern | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F047 | Projekt bearbeiten | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F048 | Projektoptionen | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F049 | Verknüpfung | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F050 | Abweichungsfarbe | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F051 | Vorlagenvergleich | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F052 | Fehlende Vorlage | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 · Ablauf abgeschlossen
F053 | Fortschritt | ProjectView | Projekt | Balance.Calculate / Switcher | Tab | Produktivdaten | Tab / ProjectView | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F054 | Materialien | ProjectView | Projekt | Balance.Calculate / Switcher | Tab | Produktivdaten | Tab / ProjectView | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F055 | Alles öffnen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F056 | Alles schließen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F057 | Erledigte Steps einklappen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F058 | Erledigte Phasen einklappen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F059 | Goals aktualisieren | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F060 | Instanz wählen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F061 | Seitenbreite ziehen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F062 | Doppelklick zurücksetzen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F063 | Horizontaler Streifen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F064 | Hierarchie | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F065 | Abschnitte | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F066 | Einzelinstanz | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F067 | Aufklappen und Merken | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 · Ablauf abgeschlossen
F068 | Phasenname und Notiz | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F069 | Stepname und Notiz | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F070 | Volltext-Hover | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F071 | Phase abschließen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F072 | Phase öffnen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F073 | Step abschließen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F074 | Step öffnen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F075 | Warnung offene Ziele | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F076 | Sperre aufheben | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F077 | Teilfortschritt Phase | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F078 | Binärstatus | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F079 | Manueller Step | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 · Ablauf abgeschlossen
F080 | Freie Phasenmenge | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F081 | Stepanteil | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F082 | Qualität | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F083 | Itemicon | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F084 | Mengenhinweis | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F085 | Mount | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F086 | Joblevel | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F087 | Messwertstatus | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F088 | Automatikquelle | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F089 | Manuell bestätigen | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F090 | Offen halten | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F091 | Definition verwenden | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 · Ablauf abgeschlossen
F092 | Materialsuche | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F093 | Name sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F094 | Bedarf sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F095 | Bestand sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F096 | Fehlmenge sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F097 | Richtung wechseln | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F098 | Bedarfsfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F099 | Bestandsfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F100 | Fehlmengenfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F101 | Operatoren und X | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F102 | Filter kombinieren | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F103 | Zurücksetzen | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F104 | Mengen und Prozent | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F105 | Unbekannter Bestand | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F106 | Überschuss und Herkunftshinweis | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F107 | Spaltenbreite ändern | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 · Ablauf abgeschlossen
F108 | Name ändern | DrawEditor | Projekt- oder Vorlagenentwurf | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F109 | Beschreibung ändern | DrawEditor | Projekt- oder Vorlagenentwurf | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F110 | Automatik | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F111 | Projektoptionen öffnen | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F112 | Quellen wählen | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F113 | Quellen auf Entwurf anwenden | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F114 | Entwurf speichern | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F115 | Validierungsfehler | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F116 | Versionskonflikt | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F117 | Sicherungsfrage | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F118 | Entwurf erneut fokussieren | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F119 | X | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F120 | Abbrechen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F121 | Escape | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F122 | Speichern bei Schließen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F123 | Verwerfen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F124 | Weiterbearbeiten | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 · Ablauf abgeschlossen
F125 | Instanz hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F126 | Phase hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F127 | Step hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F128 | Umbenennen | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F129 | Notiz ändern | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F130 | Duplizieren | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F131 | Entfernen | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F132 | Hoch | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F133 | Runter | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F134 | Ziehen innerhalb Eltern | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F135 | Suchfeld Phase Step Gruppe | Editor | Entwurf | LinkPicker.Matches / Toggle | Werkzeuge | Gruppensuche | Werkzeugleiste / Gruppensuche | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F136 | Alle umschalten | Editor | Entwurf | LinkPicker.Matches / Toggle | Werkzeuge | Gruppensuche | Werkzeugleiste / Gruppensuche | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F137 | Automatik pro Knoten | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F138 | Geerbte Automatik | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F139 | Manuelle Aufgabe umschalten | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 · Ablauf abgeschlossen
F140 | Item hinzufügen | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F141 | Phasenliste | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F142 | Gesamtliste | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F143 | ID und Sternsuche | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F144 | Qualität | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F145 | Mehrfachwahl | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F146 | Einzelmenge | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F147 | Alle Mengen | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F148 | Step je Item | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F149 | Menge ändern | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F150 | Qualität ändern | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F151 | Beschaffung | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F152 | Notizen | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F153 | Material entfernen | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F154 | Verteilungshinweis | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F155 | Ziel hinzufügen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F156 | Mount wählen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F157 | Job und Stufe | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F158 | Zielsuche | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F159 | Ziel bearbeiten | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F160 | Ziel entfernen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F161 | Goal-Automatik | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 · Ablauf abgeschlossen
F162 | Gemeinsam anlegen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F163 | Individuell anlegen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F164 | Entkoppeln | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F165 | Erneut teilen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F166 | Konflikte prüfen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F167 | Nur kompatible übernehmen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F168 | Gruppen öffnen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F169 | Sidebar | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F170 | Popover | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F171 | Seitenbreite einstellen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F172 | Schließen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F173 | Gruppe erstellen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F174 | Mitglied zuweisen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F175 | Wechsel bestätigen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F176 | Entkoppeln | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F177 | Gruppe löschen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F178 | Mitglieder | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F179 | Freie Knoten | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F180 | Name Pfad Nummer suchen | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F181 | Mitglied fokussieren | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 · Ablauf abgeschlossen
F182 | Merge-Vorschau | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F183 | Mitglieder aufklappen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F184 | Konflikt wählen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F185 | Validierung | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F186 | In Entwurf übernehmen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F187 | Abbruch | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F188 | Lokale Änderungen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F189 | Basisvergleich | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F190 | Lokal behalten | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F191 | Vorlage wählen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F192 | Fortschrittsvorschau | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F193 | Upgrade mit Backup | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F194 | Lokal ersetzen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F195 | Abbruch | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 · Ablauf abgeschlossen
F196 | Layout | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F197 | Dichte | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F198 | Gruppenmodus | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F199 | Verlauf und einfarbig | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F200 | Baumzustand merken | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F201 | Separate Navigation | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F202 | Navigation öffnen | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F203 | Immer auslagern | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F204 | Wiederherstellen | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F205 | Icons global | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F206 | Projekticons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F207 | Materialicons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F208 | Editoricons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F209 | Tooltipicons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 · Ablauf abgeschlossen
F210 | Diagnose aktualisieren | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F211 | Kopieren | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F212 | Datei schreiben | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F213 | Inventarsuche | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F214 | Item auswählen | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F215 | Bestände je Quelle | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F216 | Inventar abrufen | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 · Ablauf abgeschlossen
F217 | Fenstergröße | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F218 | Position | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F219 | Monitorgrenzen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F220 | Mehrere Pop-outs | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F221 | Unabhängige Dialoge | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F222 | Fokus zurück | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F223 | Scrollen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F224 | Dialogabbruch | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F225 | Enter bestätigen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F226 | Charakterwechsel | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F227 | Cache erhalten | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F228 | Ladefehler | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
F229 | Automatische Aktualisierung | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 · Ablauf abgeschlossen
