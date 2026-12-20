# Phase 3.2 · Entwicklungsstand

Basis 3de2347 · Testversion veröffentlicht. Nur synthetische Daten. Keine Abnahme.

## A1 · Textänderungen

bd0fc3c · Umbenennung und Beschreibung folgen der eigenen Phasen- oder Stepgruppe. Instanztexte bleiben lokal. 296/296 lokal. Weiter mit Anforderungen.


## A2 · Individuelle Anforderungen und B1 · Matrixmodell

A1 bd0fc3c mit grünem Windows-Lauf 50685066894. Individuelle Anforderungen, Anzeigen, Entkopplung, Fusions- und Vorlagenpfade umgesetzt. B1 liefert die unabhängige Ansichtssortierung, Größenberechnung und synthetische Struktur für B2. Lokal 336/336 einschließlich 10 × 8 × 7 Steps, 56 Stepgruppen, isolierter Speicherung und Fortschritt. Als Nächstes B2 Matrixfenster und C Regression.


## B2 · Gruppenmatrix

A2/B1 d8d7b8c mit grünem Windows-Lauf 50685807469. Alle Matrizen im freigegebenen Aufbau, 337/337 lokal. Temporäre ImGui-Prüfung mit MatrixTests.Large, 650/1050/1450 × 850, programmatische Scrollposition der Stepmatrix jeweils X 700 und Y 410 erreicht. Bei 1050 px blieben in der Bildprüfung Name und Gruppenköpfe sichtbar. Keine Ingame-Prüfung. Nächster Schritt C mit Kompatibilität, Integration und CI.

## C1 · Integration 0.3.2.0

B2 06b803e grün im Windows-Lauf 50686282314. 353 lokale Prüfungen bestanden, lokales Prüf-Paket validiert. Der Dreierfall mit fehlender erster Phase bietet nur echte Quellen an. Weiter mit Windows-Lauf und Testfreigabe.

## C2 · Prüfdokumentation

c9500ad · CI 50691254836, 353/353, Build 0 Warnungen und 0 Fehler, Manifest und ZIP gültig. Testplan und Status mit 20 Fällen sowie vorläufiger Bericht liegen vor. Nächster Schritt ist die Freigabe zur Testveröffentlichung.

## R · 21.12.2026

[Release-Lauf 50692137266](https://github.com/InvaliderName/ffxiv-project-tracker/actions/runs/50692137266) · Commit 8b58532 · 353/353 Prüfungen, 0 Warnungen, 0 Fehler. [Testversion 0.3.2.0](https://github.com/InvaliderName/ffxiv-project-tracker/releases/tag/v0.3.2.0) veröffentlicht. Der Workflow hat die öffentlichen Downloads von repo.json und latest.zip per Hash mit den Build-Dateien verglichen. SHA256 von latest.zip lautet CCE39B243B527EF82F5E6274E7519FDDA0E143467FC71DFB8577647F99ECD1CA. Regulärer Ingame-Updateweg und Abnahme offen. Manueller Auslöser wiederhergestellt.
