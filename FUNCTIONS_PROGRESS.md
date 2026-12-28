# Custom Tasks und manuelle Materialerfassung · 0.3.7.0

## A · Analyse abgeschlossen

Basis 4b0d4f9, API-Build und 530 lokale Prüfungen erfolgreich. Step.Manual verhindert in Project.Evaluate den automatischen Abschluss eines Steps auch nach Erfüllung seiner Ziele. Weder eigene ID noch Name, Beschreibung oder Fortschrittsfeld existieren dafür. Die Daten gehören zum Step und dessen Abschluss. Eine Umwandlung würde das Verhalten bei Wiederöffnung verändern. Das Flag bleibt unter präziserer Beschriftung bestehen. Keine Migration oder Neuberechnung alter Abschlüsse.

B verwendet Requirement, Link und Individual, die vorhandenen Editor- und Vergleichspfade sowie getrennte Zähler je PhaseKey und Anforderungs-ID. Zieländerungen behalten höchstens die neue Zielmenge. Keine Spielabfrage. C ergänzt einen optionalen Projektmodus und NQ/HQ-Paare je Item vor der gemeinsamen Zuteilung in Balance. Ohne Eintrag unbekannt. Kopien erhalten einen unabhängigen Stand. Keine Bestände in Presets. D prüft Zusammenspiel, Altstände, Paket und Veröffentlichung.

Vorhandene Widgets, Mengenfelder, Menüs und Dialoge reichen aus. Keine neue Lab-Probe. Nächster Schritt B, danach C und D. Keine Ingame-Tests durch Work.
