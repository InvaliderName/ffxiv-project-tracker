# Integrated Edit Mode und Library Navigation

## 0 · 28.12.2026 · Basis 5f8a906

0.3.5.5 einschließlich D-02 nutzerseitig abgenommen. Keine Wiederholungen. Sporadischer Fokusverlust separat in KNOWN_ISSUES. Keine Ingame-Tests durch Work.

- Editor.cs nutzt einen Draft mit Snapshot, Issues, SaveDraft und ggf. asynchroner Sicherungsfrage. LinkWorkspace, Hierarchy und Picker sind wiederverwendbar. Eigenes Fenster, EditorId und separater Host bestimmen bisher Fokus, Geometrie und Escape. Künftig gehört der Entwurf zum Hauptfenster oder dem konkreten Pop-out. Wechsel erst nach erfolgreichem Abschluss fortsetzen, bei Abbruch oder Fehler im Entwurf bleiben.
- Diagnostics zeichnet Hauptfenster, Navigation, Pop-outs, Editor und Dialoge der Reihe nach. Visuals.Switcher setzt Tabs sofort. Arbeitsseite und die bloße Anzeige der Library müssen unabhängig werden. Ein geöffneter Dialog bleibt vorrangig. Auswahl und Baumzustand beim Wechsel in den Entwurf übertragen.
- Layout speichert Geometrie, Ordnerliste, InFolder, Expanded und Windows getrennt für Charakter und Vorlagenkatalog. Einträge sind bisher alphabetisch, keine explizite Reihenfolge. Für Drag & Drop die Reihenfolge erst bei Bedarf ergänzen. Separate entfällt, Always und Restore bleiben sinnvoll. Keine Built-in-Datenquelle im Bestand. Keine Änderung der Projektdaten oder fachlichen Logik.

## Reihenfolge

1. A · Integrierten Modus, Wechsel- und Entwurfsschutz implementieren und automatisiert prüfen.
2. B · Native Library im ImGuiLab ab a8fd5ac bereitstellen. Vor produktiver Übernahme visuelle Freigabe einholen. Danach eine Library, Baum, Drag & Drop, Keep Library Open und Pop-out-Anbindung, alte Navigation entfernen.
3. C · Kompakte Abnahme entlang eines Testdatenbestands, Gesamtbuild, Paket und Kanal prüfen, veröffentlichen. Keine separaten Tracker-Zwischenreleases.
