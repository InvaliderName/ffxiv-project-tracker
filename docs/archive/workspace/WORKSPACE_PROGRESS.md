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

## A · auf Basis 05730a8

Editor direkt im Arbeitsbereich umgesetzt. Ein Draft mit SaveDraft, Issues und vorhandenen Sicherungen. Bei X, Cancel, angenommenem Escape, Tabwechsel oder konkurrierender Bearbeitung bleibt der Entwurf bis zur Entscheidung erhalten. Picker, Gruppen und Vergleiche nutzen den Arbeitsbereich als Besitzer. Alte Fensteridentitäten für beide Editoren entfernt. Inaktive gespeicherte Geometrien werden ignoriert. Scrollpositionen verschiedener Baumcontainer werden nicht erzwungen. Keine Änderung der Fachmodelle.

Lokal gegen API 15 gebaut, alle 484 Checks erfolgreich. Geänderte Fensterprüfungen und sieben zusätzliche Prüfungen für Besitzer, Änderungsprüfung und einmalige Fortsetzung. Kein Ingame-Nachweis. Bisherige Navigation nur bis Paket B im Quellstand. Kein Tracker-Release. Nächster Schritt native Library-Vorschau in ImGuiLab und gezielte Freigabe.

## B · Freigabepunkt 28.12.2026

[A 885f680](https://github.com/InvaliderName/ffxiv-project-tracker/commit/885f680) hat im [SDK-Lauf](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52209428385) alle 484 Checks, Build und Paketprüfung bestanden. Kein Tracker-Release.

[ImGuiLab 0.2.1.0](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.1.0) veröffentlicht, [Library.cs aus ee84ef9](https://github.com/InvaliderName/ImGuiLab/blob/ee84ef9/src/ProjectTrackerUiLab/Library.cs) als native Referenz. [Öffentliche Paket- und Manifestprüfung](https://github.com/InvaliderName/ImGuiLab/actions/runs/52209894371) erfolgreich. Nutzer prüft mit /ptui → Projekte bzw. Vorlagen die vertikale Liste, Breite, Auswahl, Klappen, Drag-Ziele, Kontextmenü und Offenhalten. Nur temporäre Beispieldaten. Zwischenabnahme am 28.12.2026 nutzerseitig bestanden. Gestaltung, Anordnung und Bedienung vollständig freigegeben. Zusätzlich bestätigt sind das Ablegen auf geschlossene Ordner, die Abweisung ungültiger Ziele und das erneute Öffnen und Fokussieren nach Fensterwechsel. Keine Wiederholung dieser Lab-Prüfungen.

B und C freigegeben. Den Lab-Renderer in die produktive Library übernehmen. Die Haupt-Tabs Projekte und Vorlagen dürfen dann nur die Library öffnen. Auswahl, Entwurfswechsel über Leave/Change, Ordner, Reihenfolge, leere Built-in-Ansicht und getrennte Pop-outs anbinden. Interimsnavigation, Separate und alte Texte entfernen. Fenstergeometrie und kompatible Einstellungen prüfen. Anschließend Paket C mit eigenem Testplan und Tracker-Release. Offener Fokusbefund bleibt separat.

## B · Umsetzung nach Zwischenabnahme 6598754

Library.cs nutzt den freigegebenen Renderer aus ee84ef9 für Katalog und Charakter. Ohne Beispielinhalte, mit den bisherigen Verwaltungsaktionen. Separate, alte Projekt-, Vorlagen- und Ordnerleisten sowie zugehörige Texte entfallen. Kein weiterer Navigationsmodus. Fenster, Wiederherstellung und Offenhalten siehe ARCHITECTURE. Integrierte Vorlagen bleiben leer. Der Kopierpfad lässt die Quelle unverändert.

API-Build lokal und 510 Checks erfolgreich, darunter 26 neue Prüfungen mit isoliertem Altformat, Einstellungen, Ordnern, Reihenfolge, Wiederherstellung, Übersetzungen und Auswahl. Keine Ingame-Prüfung. Nächster Schritt C mit Wechselprüfung, kompaktem Testplan, Gesamtbuild und Release.

## C · Integration und Releasevorbereitung 0.3.6.0

[B 3475965](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52261229826) im SDK mit 510 Prüfungen erfolgreich. Acht weitere Prüfungen für Entwurfszustand, Wechsel und gespeicherte Testdaten ergänzt. Lokal 518 Prüfungen erfolgreich, Plugin gegen API 15 gebaut, Paket und Manifest für 0.3.6.0 validiert. Isolierte Testdaten, kein Ingame-Lauf. Die echte Fensterinteraktion bleibt Gegenstand der [Nutzerprüfung](WORKSPACE_TESTPLAN.md). Keine Wiederholung der Lab-Abnahme. Nächster Schritt ist der SDK-Lauf mit anschließender Veröffentlichung und Downloadprüfung.

## C · 28.12.2026 · Bereitgestellt

[0cb17b9 · SDK-Prüfung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52261866062) und [5f3b48b · Veröffentlichung](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52262041536) erfolgreich. Beide Läufe mit 518 bestandenen Prüfungen, null Warnungen und null Fehlern. [Release v0.3.6.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.6.0) über den bestehenden Kanal. Die öffentliche repo.json und die darin verlinkte latest.zip stimmen jeweils per SHA-256 mit dem geprüften Release-Build überein. ZIP-SHA-256 8BC2BFF20530155A5FA34AD332D1754DD3C1F4ECCDC3E221E186189324DBC3DF.

Für den einmaligen Start des Publish-Jobs war der Push auf main an Vorgänger und Committext gebunden. Der reguläre manuelle Auslöser ist wiederhergestellt.

## Nutzerabnahme 28.12.2026

Integrated Edit Mode und Library Navigation in 0.3.6.0 abgenommen. [WS-01 bis WS-03](WORKSPACE_TESTPLAN.md) abgeschlossen. Frühere Validierung akzeptiert. Titelleistenbefund separat untersuchen und anschließend die freigegebene Navigationskorrektur umsetzen.

## 0.3.6.1 · 28.12.2026

Abnahme d9c8a8e, Korrektur der horizontalen Titelleistenpolsterung 1c7e40e. Ursache und Grenzen siehe ARCHITECTURE. Projekte und Vorlagen sind nur noch innerhalb der Bibliothek auswählbar. Die Hauptleiste trennt die Bibliotheksaktion vom Arbeitsbereich, Einstellungen und Diagnose. Vorhandener Entwurfsschutz und Fensterzuordnung bleiben maßgeblich. Keine Änderung der Datenformate. Lokaler API-Build, 530 Prüfungen einschließlich zwölf neuer Navigationsfälle sowie Paket- und Manifestprüfung erfolgreich. Kein Ingame-Test durch Work. Nächster Schritt SDK-Build und Veröffentlichung, danach nur [HF-01 und HF-02](WORKSPACE_HOTFIX_TESTPLAN.md).

### Veröffentlichung 28.12.2026

[SDK-Prüfung e47bb0a](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52270258399) und [Release-Lauf b5e5f51](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/52270460705) bestanden. Je 530 Prüfungen, null Warnungen und null Fehler. [Version 0.3.6.1](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.6.1) ist im bisherigen Kanal veröffentlicht. API 15, InternalName, Paketinhalt, Versions- und Downloadangaben validiert. Öffentliche repo.json und latest.zip per SHA-256 mit den jeweiligen Build-Artefakten abgeglichen. Release-ZIP 67368E66D3AFA17721A86E7981ED5C30C1153E18E5FC73CBFD372ED0A9698942. Einmaliger Push-Auslöser mit festem Vorgänger und Committext entfernt und ursprünglicher Workflow wiederhergestellt. Die anschließende Nutzerabnahme ist unten dokumentiert.

### Abschluss am 28.12.2026

Der Nutzer hat [HF-01 und HF-02](WORKSPACE_HOTFIX_TESTPLAN.md) in 0.3.6.1 ingame bestanden. Damit sind [UI-Integration](../ui/UI_INTEGRATION_PROGRESS.md), [Integrated Edit Mode und Library Navigation](WORKSPACE_TESTPLAN.md) einschließlich der Korrekturen abgenommen. Keine weiteren Prüfungen dieser Abschnitte vorgesehen. Die [Roadmap](../../../ROADMAP.md) enthält die weitere Planung.
