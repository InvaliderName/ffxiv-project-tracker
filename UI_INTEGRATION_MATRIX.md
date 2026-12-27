# Funktionsinventar vor Rendererwechsel

Basis f5cd842, ImGuiLab a8fd5ac. Je Zeile ein prüfbarer Bedienfall oder Zustand. Ziel nennt den Zugang im neuen Renderer. UI-Nummern bündeln die manuellen Prüfungen.

ID | Funktion | Alt | Bedingung | Logik | Lab-Bereich | Ergänzung | Ziel | Umsetzung | Prüfung
---|---|---|---|---|---|---|---|---|---
F001 | Aufruf per /ptracker | Plugin.Open | geladen | ShowMain und Request | Fenster | Befehl | Fenster / Plugin.Open | integriert · Code geprüft | UI-01 offen
F002 | Pluginmenü öffnen | Plugin.Open | geladen | ShowMain und Request | Fenster | Befehl | Fenster / Plugin.Open | integriert · Code geprüft | UI-01 offen
F003 | Sprache und Fallback | Plugin.Draw + Windows | Client bzw. Meldung | SetLanguage / Dismiss | Fenster | Texte | Fenster / Plugin.Draw + Windows | integriert · Code geprüft | UI-01 offen
F004 | Hinweis schließen | Plugin.Draw + Windows | Client bzw. Meldung | SetLanguage / Dismiss | Fenster | Texte | Fenster / Plugin.Draw + Windows | integriert · Code geprüft | UI-01 offen
F005 | Projekte | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 offen
F006 | Vorlagen | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 offen
F007 | Einstellungen | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 offen
F008 | Diagnose | DrawWorkspace | angemeldet | Switcher | Tab | echte Inhalte | Tab / DrawWorkspace | integriert · Code geprüft | UI-01 offen
F009 | Projekt wählen | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F010 | Offenes Projekt fokussieren | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F011 | Neue Projekte leer | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F012 | Neue Projekte aus Vorlage | Navigation | Projekt oder + Project | OpenProject / NewDocument / FromPreset | Leiste | Auswahl und Erstellen | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F013 | Ordner anlegen | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F014 | Ordner umbenennen | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F015 | Ordner hoch | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F016 | Ordner runter | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F017 | Ordner entfernen und Einträge behalten | Navigation beider Listen | Ordner oder + Folder | Ask / Layout.Move / Remove | Leiste | Ordnerpopup | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F018 | In Ordner verschieben | Eintragskontext | Projekt oder Vorlage | Layout.InFolder | Leiste | Rechtsklick | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F019 | Aus Ordner lösen | Eintragskontext | Projekt oder Vorlage | Layout.InFolder | Leiste | Rechtsklick | Projekt- und Vorlagenleiste | integriert · Code geprüft | UI-02 offen
F020 | Projekt umbenennen | Actions am Projekt | kein Archiv | Ask / store.Save / Reset | Kontext | Rückfrage | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 offen
F021 | Fortschritt zurücksetzen | Actions am Projekt | kein Archiv | Ask / store.Save / Reset | Kontext | Rückfrage | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 offen
F022 | Projektkopie | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 offen
F023 | Als Vorlage sichern | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 offen
F024 | Projekt löschen | Actions am Projekt | Projekt | store.Duplicate / EditPreset / Delete | Kontext | Befehle und Bestätigung | Kontext / Actions am Projekt | integriert · Code geprüft | UI-03 offen
F025 | Aktivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 offen
F026 | Deaktivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 offen
F027 | Archivieren | Set Status | anderer Zielstatus | store.ChangeStatus | Kontext | Statusmenü | Kontext / Set Status | integriert · Code geprüft | UI-03 offen
F028 | Eigene Vorlagen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 offen
F029 | Built-in Leerzustand | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 offen
F030 | Vorlage auswählen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 offen
F031 | Vorlage anlegen | Vorlagen | Katalog | Navigation / NewDocument | Tab | Katalog | Tab / Vorlagen | integriert · Code geprüft | UI-04 offen
F032 | Vorlage umbenennen | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 offen
F033 | Vorlage duplizieren | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 offen
F034 | Vorlage löschen | Vorlagenkontext | Vorlage | library.Save / Duplicate / Delete | Kontext | Bestätigung | Kontext / Vorlagenkontext | integriert · Code geprüft | UI-04 offen
F035 | Vorlagenvorschau | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 offen
F036 | Vorlage bearbeiten | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 offen
F037 | Projekt daraus erstellen | PresetView + Kontext | Vorlage | Hierarchy / EditPreset / FromPreset | Kopf | Vorschau | Kopf / Vorschau | integriert · Code geprüft | UI-04 offen
F038 | Titel und Beschreibung | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 offen
F039 | Projektstatus | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 offen
F040 | Phasenfortschritt | ProjectHeader | Projekt | StructureSummary / Done / Runs | Kopf | Status | Kopf / Status | integriert · Code geprüft | UI-05 offen
F041 | Aktueller Bestand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 offen
F042 | Cache-Zustand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 offen
F043 | Kein Bestand | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 offen
F044 | Verbindung und Abrufzeit | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 offen
F045 | Bestand aktualisieren | Bestandschip | je nach Daten | session / Request | Kopf | Abrufchip | Kopf / Abrufchip | integriert · Code geprüft | UI-05 offen
F046 | Auslagern | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 offen
F047 | Projekt bearbeiten | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 offen
F048 | Projektoptionen | ProjectHeader | Hauptansicht bzw. nicht archiviert | OpenProject / EditProject / ProjectSettings | Kopf | Aktionen | Kopf / Aktionen | integriert · Code geprüft | UI-05 offen
F049 | Verknüpfung | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 offen
F050 | Abweichungsfarbe | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 offen
F051 | Vorlagenvergleich | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 offen
F052 | Fehlende Vorlage | Vorlagenknopf | verknüpft / Vergleich nur mit Vorlage | Structure.Equivalent / ComparePreset | Kopf | Vorlagenlink | Kopf / Vorlagenlink | integriert · Code geprüft | UI-05 offen
F053 | Fortschritt | ProjectView | Projekt | Balance.Calculate / Switcher | Tab | Produktivdaten | Tab / ProjectView | integriert · Code geprüft | UI-06 offen
F054 | Materialien | ProjectView | Projekt | Balance.Calculate / Switcher | Tab | Produktivdaten | Tab / ProjectView | integriert · Code geprüft | UI-06 offen
F055 | Alles öffnen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 offen
F056 | Alles schließen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 offen
F057 | Erledigte Steps einklappen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 offen
F058 | Erledigte Phasen einklappen | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 offen
F059 | Goals aktualisieren | Hierarchy | letzte drei nur Projekt | Toggle / goals.Requested | Werkzeuge | Schnellaktionen | Werkzeugleiste / Schnellaktionen | integriert · Code geprüft | UI-06 offen
F060 | Instanz wählen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 offen
F061 | Seitenbreite ziehen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 offen
F062 | Doppelklick zurücksetzen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 offen
F063 | Horizontaler Streifen | Hybrid | mehrere Instanzen | selection / Divider / PaneWidth | Rail | gespeicherte Breite | Board / Instanzwahl | integriert · Code geprüft | UI-06 offen
F064 | Hierarchie | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 offen
F065 | Abschnitte | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 offen
F066 | Einzelinstanz | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 offen
F067 | Aufklappen und Merken | Hierarchy | Layout und Remember | Expanded / Structure.Children | Baum | Zustand je Besitzer | Board / Struktur | integriert · Code geprüft | UI-06 offen
F068 | Phasenname und Notiz | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F069 | Stepname und Notiz | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F070 | Volltext-Hover | Zeilenhinweis | Beschreibung optional | Node.Name / Description | Zeile | inline | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F071 | Phase abschließen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F072 | Phase öffnen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F073 | Step abschließen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F074 | Step öffnen | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F075 | Warnung offene Ziele | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F076 | Sperre aufheben | Zeile | Projekt außerhalb Archiv / Hold | Mark / NeedsConfirmation / SetMode | Zeile | Warnung und Freigabe | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F077 | Teilfortschritt Phase | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F078 | Binärstatus | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F079 | Manueller Step | Hierarchy.Row | Fortschrittsdaten | Progress / Step.Manual | Zeile | Status | Board / Hierarchiezeile | integriert · Code geprüft | UI-07 offen
F080 | Freie Phasenmenge | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F081 | Stepanteil | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F082 | Qualität | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F083 | Itemicon | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F084 | Mengenhinweis | Requirements | Material | Balance.Portions / PhaseDistribution | Material | echte Anteile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F085 | Mount | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F086 | Joblevel | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F087 | Messwertstatus | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F088 | Automatikquelle | GoalRow | Goal und Messwert | goals.Values / AutomationSource | Material | Zielzeile | Material- oder Zielzeile | integriert · Code geprüft | UI-08 offen
F089 | Manuell bestätigen | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 offen
F090 | Offen halten | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 offen
F091 | Definition verwenden | Goal-Kontext | kein Archiv | Override / SetMode | Kontext | Regelmenü | Kontext / Goal-Kontext | integriert · Code geprüft | UI-08 offen
F092 | Materialsuche | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F093 | Name sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F094 | Bedarf sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F095 | Bestand sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F096 | Fehlmenge sortieren | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F097 | Richtung wechseln | Materials | Projekt | Filters.Apply | Werkzeuge | Sortierung | Werkzeugleiste / Sortierung | integriert · Code geprüft | UI-09 offen
F098 | Bedarfsfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F099 | Bestandsfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F100 | Fehlmengenfilter | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F101 | Operatoren und X | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F102 | Filter kombinieren | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F103 | Zurücksetzen | Filterpopup | Materialien | Filters.Numbers | Werkzeuge | Mehrfachfilter | Werkzeugleiste / Mehrfachfilter | integriert · Code geprüft | UI-09 offen
F104 | Mengen und Prozent | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 offen
F105 | Unbekannter Bestand | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 offen
F106 | Überschuss und Herkunftshinweis | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 offen
F107 | Spaltenbreite ändern | Tabelle | Materialien | Presentation.Stock / Balance.Lines | Material | Tooltip und Spalten | Material- oder Zielzeile | integriert · Code geprüft | UI-09 offen
F108 | Name ändern | DrawEditor | Projekt- oder Vorlagenentwurf | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · UI-INT-01 korrigiert, 0.3.5.2 Ingame offen
F109 | Beschreibung ändern | DrawEditor | Projekt- oder Vorlagenentwurf | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 · UI-INT-01 korrigiert, 0.3.5.2 Ingame offen
F110 | Automatik | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 offen
F111 | Projektoptionen öffnen | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 offen
F112 | Quellen wählen | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 offen
F113 | Quellen auf Entwurf anwenden | DrawEditor | Quellen nur Projekt | Draft / SettingsDialog | Kopf | Metadaten | Kopf / Metadaten | integriert · Code geprüft | UI-10 offen
F114 | Entwurf speichern | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 offen
F115 | Validierungsfehler | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 offen
F116 | Versionskonflikt | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 offen
F117 | Sicherungsfrage | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 offen
F118 | Entwurf erneut fokussieren | Editor | Änderung oder offener Entwurf | Start / Issues / SaveDraft | Kopf | Sicherheitsdialog | Kopf / Sicherheitsdialog | integriert · Code geprüft | UI-10 offen
F119 | X | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F120 | Abbrechen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F121 | Escape | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F122 | Speichern bei Schließen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F123 | Verwerfen | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F124 | Weiterbearbeiten | Editor | Rückfrage bei Änderung | DraftStamp / ConfirmDraftClose | Dialog | Schutz | Dialog / Editor | integriert · Code geprüft | UI-10 offen
F125 | Instanz hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 offen
F126 | Phase hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 offen
F127 | Step hinzufügen | Editor + EditNode | passender Elternknoten | Ask / Structure.Add | Kontext | Instanz direkt | Kontext / Editor + EditNode | integriert · Code geprüft | UI-11 offen
F128 | Umbenennen | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F129 | Notiz ändern | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F130 | Duplizieren | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F131 | Entfernen | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F132 | Hoch | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F133 | Runter | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F134 | Ziehen innerhalb Eltern | EditNode | Knoten | EditText / Duplicate / Remove / Move | Kontext | Rechtsklick und Punkte | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F135 | Suchfeld Phase Step Gruppe | Editor | Entwurf | LinkPicker.Matches / Toggle | Werkzeuge | Gruppensuche | Werkzeugleiste / Gruppensuche | integriert · Code geprüft | UI-11 offen
F136 | Alle umschalten | Editor | Entwurf | LinkPicker.Matches / Toggle | Werkzeuge | Gruppensuche | Werkzeugleiste / Gruppensuche | integriert · Code geprüft | UI-11 offen
F137 | Automatik pro Knoten | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F138 | Geerbte Automatik | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F139 | Manuelle Aufgabe umschalten | EditNode | übergeordnet oder Step | Automation / Manual | Kontext | Schalter | Kontext / EditNode | integriert · Code geprüft | UI-11 offen
F140 | Item hinzufügen | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F141 | Phasenliste | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F142 | Gesamtliste | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F143 | ID und Sternsuche | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F144 | Qualität | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F145 | Mehrfachwahl | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F146 | Einzelmenge | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F147 | Alle Mengen | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F148 | Step je Item | ItemPicker | Step oder Phase | Search / PlanMaterial | Dialog | Picker | Dialog / ItemPicker | integriert · Code geprüft | UI-12 offen
F149 | Menge ändern | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F150 | Qualität ändern | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F151 | Beschaffung | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F152 | Notizen | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F153 | Material entfernen | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F154 | Verteilungshinweis | EditLines | Material | MaterialChange / EditMaterial / PhaseDistribution | Material | Mengenfeld und Menü | Material- oder Zielzeile | integriert · Code geprüft | UI-12 offen
F155 | Ziel hinzufügen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F156 | Mount wählen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F157 | Job und Stufe | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F158 | Zielsuche | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F159 | Ziel bearbeiten | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F160 | Ziel entfernen | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F161 | Goal-Automatik | GoalPicker und EditLines | Goal oder Phase oder Step | PlanGoal / GoalChange | Dialog | Picker | Dialog / GoalPicker und EditLines | integriert · Code geprüft | UI-12 offen
F162 | Gemeinsam anlegen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F163 | Individuell anlegen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F164 | Entkoppeln | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F165 | Erneut teilen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F166 | Konflikte prüfen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F167 | Nur kompatible übernehmen | ScopeChoice und ScopeButton | Material oder Goal | RequirementPlan / Review | Material | Geltungsbereich | Material- oder Zielzeile | integriert · Code geprüft | UI-13 offen
F168 | Gruppen öffnen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F169 | Sidebar | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F170 | Popover | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F171 | Seitenbreite einstellen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F172 | Schließen | Groups und Badge | Editor | Inspect / LinkWorkspace / ResetLinks | Gruppe | Fallback bei wenig Breite | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F173 | Gruppe erstellen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F174 | Mitglied zuweisen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F175 | Wechsel bestätigen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F176 | Entkoppeln | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F177 | Gruppe löschen | LinkPanel | je Ebene und Mitgliedschaft | MatrixModel / Join / Delete | Gruppe | Bestätigung | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F178 | Mitglieder | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F179 | Freie Knoten | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F180 | Name Pfad Nummer suchen | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F181 | Mitglied fokussieren | LinkPanel | Editor | LinkPicker / Parents | Gruppe | Navigation | Editor / Gruppenbereich | integriert · Code geprüft | UI-13 offen
F182 | Merge-Vorschau | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F183 | Mitglieder aufklappen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F184 | Konflikt wählen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F185 | Validierung | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F186 | In Entwurf übernehmen | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F187 | Abbruch | FusionDialog | mehrere Mitglieder | Structure.Preview / Fusion | Dialog | Konfliktkarten | Dialog / FusionDialog | integriert · Code geprüft | UI-14 offen
F188 | Lokale Änderungen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F189 | Basisvergleich | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F190 | Lokal behalten | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F191 | Vorlage wählen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F192 | Fortschrittsvorschau | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F193 | Upgrade mit Backup | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F194 | Lokal ersetzen | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F195 | Abbruch | ComparePreset | verknüpft / Anwenden nur außerhalb Archiv | Preview / PreviewEdit / Upgrade / Edit | Dialog | Drei-Wege-Vergleich | Dialog / ComparePreset | integriert · Code geprüft | UI-14 offen
F196 | Layout | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F197 | Dichte | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F198 | Gruppenmodus | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F199 | Verlauf und einfarbig | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F200 | Baumzustand merken | Appearance | Settings | AppearanceSettings / save | Auswahl | produktive Optionen | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F201 | Separate Navigation | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F202 | Navigation öffnen | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F203 | Immer auslagern | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F204 | Wiederherstellen | Appearance | abhängige Optionen | ShowNavigation / Layout.Restore | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F205 | Icons global | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F206 | Projekticons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F207 | Materialicons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F208 | Editoricons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F209 | Tooltipicons | Appearance | globale Option | Settings / Icon | Auswahl | Abhängigkeiten | Settings / Optionsgruppe | integriert · Code geprüft | UI-15 offen
F210 | Diagnose aktualisieren | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F211 | Kopieren | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F212 | Datei schreiben | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F213 | Inventarsuche | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F214 | Item auswählen | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F215 | Bestände je Quelle | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F216 | Inventar abrufen | ReportView | angemeldet und ggf. Bestand | Report.Create / Request / SelectedItem | Tab | Diagnose | Tab / ReportView | integriert · Code geprüft | UI-16 offen
F217 | Fenstergröße | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F218 | Position | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F219 | Monitorgrenzen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F220 | Mehrere Pop-outs | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F221 | Unabhängige Dialoge | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F222 | Fokus zurück | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F223 | Scrollen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F224 | Dialogabbruch | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F225 | Enter bestätigen | Windows und Ask | je Fenster und Fokus | WindowFlow / WindowPlacement | Fenster | Dalamud-Host | Fenster / Windows und Ask | integriert · Code geprüft | UI-17 offen
F226 | Charakterwechsel | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 offen
F227 | Cache erhalten | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 offen
F228 | Ladefehler | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 offen
F229 | Automatische Aktualisierung | Plugin.Update und Load | Charakter und Quellen | ClearProjects / InventorySession / goals.Tick | Fenster | Meldungen | Fenster / Plugin.Update und Load | integriert · Code geprüft | UI-17 offen
