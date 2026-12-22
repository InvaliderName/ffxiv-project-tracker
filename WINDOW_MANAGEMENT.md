# Window Management · Entwicklungsstand und Abschlussprotokoll

## A · Bestandsaufnahme und technische Grundlage

Basis bf67fa5, 0.3.3.3. KNOWN_ISSUES und PHASE_3_TESTS führen den im Hintergrund geöffneten Projekteditor. Diagnostics.Window ermittelte die Identität aus dem Titel. Alle Dialoge nutzten PTdialog mit FirstUseEver 900 × 540, beide Editoren PTeditor. Damit teilte ImGui Größen, Positionen und Widgetzustände trotz unterschiedlicher Titel. Nur PTnav und PT plus Projekt-GUID wurden in Layout.Geometry erfasst. Vier Fokusflags und eine separate Projekt-ID ohne gemeinsame Priorität, keine Rückgabe beim Schließen, globales Escape und das Verwerfen des Dialogdelegaten über X erklären Risiken. Die tatsächliche Vordergrundreihenfolge in Dalamud bleibt zu prüfen.

| Klasse | Bestand und Entscheidung |
|---|---|
| Arbeitsfenster | Hauptfenster mit Projects, Presets, Settings und Diagnostics, separate Navigation, jedes Pop-out, Projekteditor, Preseteditor, Materialsuche, Anforderungsauswahl, Fusionsvorschau, Vorlagenvergleich. Getrennte Schlüssel und gespeicherte Geometrie. |
| Inhaltsabhängig | Projekterstellung aus leerem Projekt oder Vorlage, Projekt- und ggf. Vorlageneinstellungen, Material bearbeiten, Instanz, Phase, Step, Ordner anlegen, Ordner, Projekt, Vorlage oder Knoten umbenennen, Beschreibung. |
| Bestätigung | Ordner, Vorlage, Projekt, Gruppe oder Knoten löschen, Projekt zurücksetzen, Abschluss trotz offener Ziele, Anforderungen prüfen, Gruppenwechsel und Direktverbindung, mit Sicherung speichern oder Vorlagenänderungen übernehmen. |
| Eingebettet und temporär | Gruppenleiste und Direktwahl im Editor, Gruppen-Popover linkPicker, Ordner-Popups, Kontextmenüs operations, project, node und rule, Untermenüs, Materialfilter, Sortier- und Operatorauswahl, Tooltips. ImGui-IDs im Elternkontext, keine separate dauerhafte Geometrie. Auswahl- und Ergebnislisten, Strukturbaum und Leisten bleiben Child-Bereiche. |

WindowPolicy definiert Größenklassen, Identitäten, Platzierung und einmalige Fokusanforderungen mit Dialogkette. Keine Schemaänderung. Vorhandene Layoutschlüssel bleiben gültig. 392 lokale Checks einschließlich 17 neuer Prüfungen für Geometrie, Fokus, Dialoge und Layout-Backup. A isoliert getestet, noch keine geänderte Fensterdarstellung. Nächster Schritt B mit Anbindung und Testmatrix. Keine Freigabe zur Veröffentlichung.
