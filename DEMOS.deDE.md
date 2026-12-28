# Liste der Demoprogramme

## beginner

Initialisiert die Sirius3-Bibliothek sowie Scanner, Laser und weitere Geräte und verbindet sie mit der Benutzeroberfläche.

## console_document

Zeigt die Verwendung von Geräten, Markern und Dokumenten in einer Konsolenanwendung.

## console_syncaxis_setup

Führt die grundlegende Einrichtung und Diagnose eines RTC6-basierten XL-SCAN-Systems mit syncAXIS aus. Das Beispiel lädt `syncAXISConfig.xml`, unterstützt Simulation und Hardwarebetrieb, steuert Follow/Unfollow und führt Bewegungs-, Kalibrierungs- und Verzögerungstests aus.

## editor_automatic_laser_control

Demonstriert Automatic Laser Control (ALC) für definierte Vektoren, Soll-/Istgeschwindigkeit und Spot Distance Control. Ausgangsdaten können gemessen und als Diagramm dargestellt werden.

## editor_barcode

Erzeugt verschiedene 2D-Barcodes, Zellkombinationen und den zugehörigen Klartext. Das Aussehen und die Bearbeitungsbedingungen werden über den Entity-Stift eingestellt.

## editor_barcode_textconvert

Ändert Barcodedaten unmittelbar vor der Bearbeitung durch Ereignisse, C#-Skripte, externe Dateien oder positionsabhängige Offsets.

## editor_clip

Demonstriert `IClippable` und Undo/Redo im Dokument. Laden Sie ein Geometriebeispiel und öffnen Sie den Clipping dialog, um XY-Bereiche in Weltkoordinaten anzuzeigen und Pfad- oder Flächen-Clipping mit Schraffurpfaden, Füllregeln, Umlaufrichtung und optionalem Entfernen der Ausgangsobjekte anzuwenden.

## editor_dio

Verwendet die digitalen Ein- und Ausgänge der RTC-Erweiterungsports. Pins können benannt, Zustände ausgegeben und externe Startsignale verarbeitet werden.

## editor_document

Zeigt Erzeugung, Austausch und gemeinsame Darstellung von Dokumenten in Editoren und Viewern nach dem Prinzip „ein Dokument, mehrere Ansichten“.

## editor_entity

Erzeugt die von Sirius3 bereitgestellten Bearbeitungs- und Vektordaten, fügt sie Seiten hinzu und demonstriert Blöcke, Einfügungen und Gruppen.

## editor_entity_custom

Implementiert anwendungsspezifische Rhombus-, Fiducial- und Bohrungsentitäten einschließlich Eigenschaften, Regeneration, Rendering, Klonen, Schraffieren und Markieren.

## editor_fieldcorrection_2d

Erzeugt aus gemessenen Fehlern eines regelmäßigen Musters eine neue 2D-Korrekturdatei und demonstriert das Laden und Auswählen der neuen Tabelle.

## editor_fieldcorrection_3d

Führt die 3D-Kalibrierung mit `RtcCalibrationLibrary` schrittweise aus: Strahlneigung, Fokus bei Z=0, Fokuskoeffizienten A/B/C und Stretch-Korrektur im Z-Volumen.

## editor_fieldcorrection_3d_pointscloud

Erzeugt aus einer 3D-Punktwolke eine höhenabhängige Korrekturdatei. 2D-XY-Bearbeitungsdaten werden dadurch auf die Oberfläche des 3D-Netzes projiziert.

## editor_hardjump

Vergleicht normale MicroVector-Sprünge mit einem Hard Jump innerhalb eines 10-µs-Zyklus. Hard Jumps verkürzen die Sprungzeit, belasten den Scanner jedoch stärker.

## editor_hatch

Erzeugt Linien- und Polygonschraffuren für geschlossene Konturen, optimiert ihre Reihenfolge und weist einzelnen Schraffuren unterschiedliche Entity-Stifte zu.

## editor_hatch_clip

Zeigt den Schnitt einer Fläche mit einer Aussparung und einem FOV-Rechteck sowie das Schraffieren der resultierenden geschlossenen Konturen.

## editor_interrupt

Unterbricht die Verarbeitung eines RTC-Listenpuffers, lässt die Anwendung eine Benutzerfunktion ausführen und setzt anschließend die weiterhin vorbereitete Liste fort.

## editor_laser_ui

Zeigt, wie ein eigenes `ILaser`-Gerät und eine zugehörige Benutzeroberfläche über `OnCreateLaserUI` integriert werden.

## editor_marker

Enthält den offenen Beispielcode für `MarkerRtc`, `MarkerRtcFast` und `MarkerSyncAxis`, damit der Markierablauf an eigene Anforderungen angepasst werden kann.

## editor_measurement_skywriting_wobbel

Kombiniert Skywriting-Modi, Wobble-Formen und eine Messfunktion zur grafischen Kontrolle der Ausgangsdaten.

## editor_mof_interrupt

Kombiniert MoF mit Listenunterbrechungen. Vor der Bearbeitung wird auf die Encoderposition gewartet, die Scannerverfolgung gestartet und nach Abschluss beendet.

## editor_mof_offsets

Bearbeitet ein Muster an bis zu 1.000 Offsetpositionen in einem virtuellen Bildfeld und zeigt zusätzlich SCANAhead-Einstellungen für RTC6 + excelliSCAN.

## editor_mof_trigger

Startet MoF nach einem externen Trigger, erzeugt dynamische Barcodedaten kurz vor der Bearbeitung und zählt ausgeführte Objekte mit freien Variablen.

## editor_mof_xy

Erzeugt für jedes Objekt eigene Encoder-Wartebedingungen für zweiachsige MoF-Anwendungen.

## editor_mof_xy_raster

Synchronisiert jede Rasterzeile von Bildern, 1D-/2D-Barcodes und ImageText mit der Encoderposition, sodass die Bearbeitung nahe der Feldmitte erfolgt.

## editor_multibeam

Verteilt eine Laserquelle über zwei AOM auf zwei Scanköpfe. Während ein Kopf springt, übernimmt der andere die Bearbeitung, um die Laserquelle besser auszulasten.

## editor_multibeam2

Stellt eine Bedienoberfläche für zwei RTC-MultiBeam-Instanzen bereit, prüft die Signalleitungen und steuert Head 1, Head 2 oder beide gemeinsam.

## editor_multiple

Erzeugt zwei vollständige Gerätesysteme, zwei Editoren und zwei Dokumente zur parallelen Bearbeitung unterschiedlicher Daten.

## editor_multiple2

Erzeugt zwei Gerätesysteme, die dasselbe Dokument über einen Editor bearbeiten.

## editor_offset

Wiederholt dieselben Daten an mehreren Positionen mit individuellen dx/dy/dz-Werten, Z-Drehung und Skalierung.

## editor_pen

Ändert Bearbeitungsbedingungen über Layer- und Entity-Stifte und demonstriert das Überschreiben ihrer Anwendung über Markerereignisse.

## editor_pen_multiple

Legt eigene Standardwerte für neu erzeugte Stifte fest und weist verschiedenen Objekten unterschiedliche Entity-Stifte zu.

## editor_points_sync_pulses_count

Synchronisiert die Laser-Einschaltdauer eines Punktes mit dem SYNC-OUT-Puls der Laserquelle und zeigt weitere verfügbare Synchronisationssignale.

## editor_powermap

Erzeugt, prüft und verwendet eine PowerMap zur Kompensation der Differenz zwischen angeforderter und gemessener Laserleistung. `my_powermap.cs` enthält den anpassbaren Ablauf.

## editor_remote

SpiralLab.Sirius3.UI 1.18.0+ · MQTT 5 · Remote

In `config.ini` für MQTT 5 `PROTOCOL=MQTT` wählen, für WebSocket `PROTOCOL=WEB`. Pro Editor eine der folgenden Varianten nutzen. Vier einzeln angegebene Topics haben Vorrang vor dem Präfix.

Die Option Remote ist erforderlich. Stellen Sie im Editor `TOPIC_PREFIX=equipment/laser01` ein. Verbinden Sie HMI und Editor mit demselben Broker. Wählen Sie je Editor ein eigenes Präfix.

```ini
[REMOTE0]
PROTOCOL=MQTT
BROKER_ADDRESS=127.0.0.1
BROKER_PORT=1883
TOPIC_PREFIX=equipment/laser01
```

```ini
TOPIC_COMMAND=equipment/laser01/command
TOPIC_RESULT=equipment/laser01/result
TOPIC_STATE=equipment/laser01/state
TOPIC_EVENT=equipment/laser01/event
```

```csharp
var remote = RemoteFactory.CreateMqtt(0, "Laser01", marker,
    "127.0.0.1", 1883, "equipment/laser01");
editor.Remote = remote;
if (!await remote.Start()) return;
```

```csharp
var remote = RemoteFactory.CreateMqtt(0, "Laser01", marker,
    "127.0.0.1", 1883,
    commandTopic: "equipment/laser01/command",
    resultTopic:  "equipment/laser01/result",
    stateTopic:   "equipment/laser01/state",
    eventTopic:   "equipment/laser01/event");
editor.Remote = remote;
if (!await remote.Start()) return;
```

`equipment/laser01/result` · `equipment/laser01/state` · `equipment/laser01/event`

Zuerst abonnieren. State meldet Modus und Zustand, Result die Antwort mit ID und Event Beginn und Ende der Markierung. Anfrage ohne Retain senden. Prüfen, ob online gleich true ist. Für jede Anfrage eine neue ID verwenden.

```text
equipment/laser01/command   {"id":"q1","command":"Status"}
equipment/laser01/result    {"id":"q1","command":"Status","outcome":"Snapshot","reason":""}
```

Befehle erst nach Prüfung der Anlage erlauben. Start erfordert Remote und Ready. Seite 1 bis 4 wählen. Befehle einzeln senden.

```text
command → {"id":"run-1","command":"Start","page":1}
result  ← {"id":"run-1","command":"Start","outcome":"Accepted","reason":""}
event   ← {"id":"run-1","name":"Started"}
event   ← {"id":"run-1","name":"Ended","success":true,"elapsedSeconds":1.23}
```

`Open` lädt nur nummerierte Rezepte. `Start` benötigt eine Seite von 1 bis 4. `Stop` erhält eine eigene ID. `Ended` enthält die ID von `Start`. Während der Bearbeitung sind `Reset` und `Open` gesperrt.

> Lassen Sie nur vertrauenswürdige Clients zu. Deaktivieren Sie Retain für Befehle. Not-Halt und Verriegelungen müssen unabhängig vom Softwarebefehl Stop funktionieren.

[RealLink2](https://github.com/labspiral/reallink2)

## editor_remote_mcp

Diese Demo verbindet einen eingebetteten MCP-Server mit einem WinForms-`SiriusEditorControl`. Sie unterstützt per Umgebungsvariablen konfiguriertes authentifiziertes HTTP, die Bearbeitung von Dokumenten und Entitäten sowie freigegebene Gerätesteuerung. Verwenden Sie für jeden Editor einen eigenen Server und HTTP-Port. MCP-Gerätebefehle können angeschlossene Hardware bedienen; prüfen Sie vor der Verwendung die Demo-README und den Zugriffsmodus.

## editor_scanahead

Verwendet RTC6 SCANAhead und Auto Delays. Sprung-, Polygon-, Markier- und Laserzeiten werden automatisch berechnet und die Entity-Stift-Eigenschaften entsprechend gefiltert.

## editor_scanahead_sdc

Kombiniert SCANAhead und ALC über den Layer-Stift und setzt Spot Distance Control über den Entity-Stift.

## editor_script

Aktualisiert Entitätsdaten unmittelbar vor dem Markieren. Das Beispiel erzeugt Seriennummern und lädt oder kompiliert Skripte aus `.script`, C#-Quelldateien oder DLLs.

## editor_slicer

Lädt ein 3D-Netz, schneidet es an einer Z-Ebene in Konturen und fügt Schraffuren in die resultierenden Bereiche ein.

## editor_steppermotor

Steuert einen Schrittmotor über den Erweiterungsanschluss einer RTC-Karte.

## editor_stitchedimage

Erzeugt ein `EntityStitchedImage` aus Kameraraster, Auflösung und Sichtfeld, simuliert die Bildaufnahme pro Kachel und demonstriert Löschen und Neuaufbau.

## editor_syncaxis

Demonstriert ein XL-SCAN-System aus ACS Motion Control, excelliSCAN bzw. intelliSCAN iV und RTC6 einschließlich synchronisierter Bewegung und Motion Decomposition.

## editor_ui

Die bereitgestellten Steuerelemente und `EditorControlSupport.cs` verwenden dieselbe DPI-Behandlung für Symbolleisten. Vorhandene Font-Hosts können über die EXE-DPI-Einstellungen im README umgestellt werden. Passen Sie eigene ImageLists und feste Pixelmaße an die Monitor-DPI an.

Enthält den offenen UI-Quellcode für `SiriusEditorControl` und `SiriusMultiEditorControl` als Ausgangspunkt für eigene WinForms-Oberflächen.

## editor_viewer

Verknüpft ein Dokument gleichzeitig mit Editor und Viewer und zeigt das Szenario „ein Dokument, mehrere Ansichten“.

## editor_zpl

Erzeugt `EntityImageZPL` mit dem lokalen BinaryKits-Renderer und demonstriert Etikettengröße, Druckdichte, Unicode-ZPL, `^CW`-Schriftzuordnung und Fallback-Schriften.

## wpf_editor_entity

Diese native WPF-Demo verwendet die Beispiele aus `editor_entity` mit `SpiralLab.Sirius3.UI.WPF.SiriusEditorControl`. Sie demonstriert PropertyGrid-Bearbeitung und Mehrfachauswahl, Undo/Redo, Editorfenster per Rechtsklick sowie Befehle für die Rasterdarstellung in den unterstützten Zielframeworks. Die Standardkonfiguration verwendet virtuelle Geräte.

## wpf_editor_multiple

Diese native WPF-Entsprechung zu `editor_multiple` enthält zwei unabhängige `SiriusEditorControl`-Instanzen auf Registerkarten. Jeder Editor registriert ein eigenes Gerätesystem und besitzt ein eigenes Document, sodass zwei unterschiedliche Datensätze unabhängig bearbeitet und verarbeitet werden können. Die gemeinsame `config.ini` verwendet standardmäßig virtuelle Geräte.

## wpf_editor_multiple2

Diese native WPF-Entsprechung zu `editor_multiple2` registriert zwei Gerätesysteme in einem `SiriusMultiEditorControl`. Der Editor wechselt das aktive Gerätesystem, behält dabei jedoch ein gemeinsames Document bei, sodass dieselben Daten mit beiden Systemen verarbeitet werden können. Die gemeinsame `config.ini` verwendet standardmäßig virtuelle Geräte.

## wpf_editor_ui

Stellt den öffentlichen Quellcode der nativen WPF-Steuerelemente `SiriusEditorControl`, `SiriusMultiEditorControl` und ihrer Unterstützungsdatei zur Anpassung der Editoroberfläche bereit. Der Host verwendet standardmäßig virtuelle Geräte.
