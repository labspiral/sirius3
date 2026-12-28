# SiriusEditorControl User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](SiriusEditorUserManual.md) | [한국어](SiriusEditorUserManual.koKR.md) | [All guides](README.md)

## 1. Integrated Editor

`SiriusEditorControl` is available for WinForms and WPF. It combines EditorControl, the Page/Layer TreeView, PropertyGrid, and Scanner, Laser, Marker, I/O, and PowerMeter UI on one screen. Use `beginner` and `editor_ui` for WinForms or `wpf_editor_ui` for WPF customization.

## 2. Page Tab

Pages 1–4 can hold separate drawings or processing steps. Selecting a page updates the editor and TreeView. The default F5 shortcut can start physical marking on the active page. When invoking `IMarker.Start` from code, pass `document.Page` explicitly to follow that selection. Omitting the argument selects `DocumentPages.Page1`. See [Marker](MarkerUserManual.md).

## 3. Block Tab

Block manages the master shape to be reused and BlockInsert is a reference placed on the Page. It is suitable for repeated logos or arrangements, but make sure that the ModelMatrix of the Block, the ModelMatrix of the Insert and the Marker Offset are not duplicated.

## 4. Entity Pen Tab

Object colour-by-colour Power, PowerMax, PowerMapCategory, Frequency, PulseWidth, Mark/Jump Speed, Delay, Raster, Hard Jump and Wobbel.

## 5. Layer Pen Tab

Layer edits the Sky Writing, ALC, Variable Polygon/Jump Delay, SCANAhead connection and syncAXIS conditions to be applied before starting.

## 6. PropertyGrid

When you select an object in Editor or TreeView, the image, Text, Hatch, Transform and Pen properties will be displayed. you can search for the properties name, class, description, and you can focus on the search window with `CTRL+F`. in multiple choices only common properties will be displayed.

## 7. Scanner Tab

Check the RTC status, KFactor, correction files and Table, Laser Mode, Delay, I/O, Measurement and support extensions. in RTC6, SCANAhead, Auto Delay and Preview Time are used in accordance with the installed scan heads configuration.

## 8. Laser Tab

Check Laser Ready, maximum output, Power Control method and manufacturer-specific settings. Registering the Laser renews the connection to PowerMax and PowerMap in EntityPen. Manual output command can lead to real output.

## 9. Marker Tab

Goal Page/Layer/Offset, Repeat Order, Preview, Start, Stop, Reset and Progress status. `LayerFirst` and `OffsetFirst` set any axis of Layer and Offset to external repetition. Check Ready/Busy/Error and current target number before starting.

## 10. Device Registration

The [demo helper](../demos/helper.cs) reads `config.ini` and initializes the scanner, laser, optional power meter, I/O and marker. If `CreateDevices` returns `false`, it has released the devices it created and cleared the outputs. Stop startup. After registration check `marker.Ready(editor.Document, editor.View, rtc, laser, powerMeter)` before starting any [remote connection](RemoteProtocolManual.md) or [MCP server](MCP.md). `RegisterDevices` accepts an optional remote and MCP server, and returns `void`.

Before releasing the editor or document, await `editor.DisposeDevices()` on the owning UI thread. In 1.15.0 this returns `Task` and awaits the registered MCP server and remote before releasing devices. A separately owned server requires `await server.DisposeAsync()` first. Dispose owned controls/documents once, then call `Core.Cleanup()` from the application lifetime owner.

## 11. Framework selection and HiDPI

Package controls use `SpiralLab.Sirius3.UI.WinForms` or `SpiralLab.Sirius3.UI.WPF`; public source copies use `Demos`. WPF controls initialize their required theme resources. WPF Multi-Beam navigation is shown only for an assigned `IRtcMultiBeam`, and virtual/vendor laser panels follow the registered laser or custom WPF UI factory.

WinForms hosts select `PerMonitorV2`, and the demo forms use `AutoScaleMode.Dpi` with `AutoScaleDimensions = (96, 96)`. WPF hosts use a DPI-aware executable manifest and device-independent XAML layout. Follow the [WinForms](WinForms.md) or [WPF](WPF.md) guide for framework-specific startup, registration, and closing examples.

## Entity grips and Font Editor

The viewport supports Move/Vertex/Size with Tab and reverse cycling with Shift+Tab,
V/Shift+V grip navigation, G magnetic snapping and F/Ctrl+F Fit. Editing is
Undo/Redo-safe. Move includes whole-entity movement and supported axis rotation; Size edits dimensions or model scale. See [Editor](EditorUserManual.md) for input focus and grid rules.
Open **Font Edit** from the context menu for the separate font-file workflow;
see [Font Editor](FontEditorUserManual.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
