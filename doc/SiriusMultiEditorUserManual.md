# SiriusMultiEditorControl User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](SiriusMultiEditorUserManual.md) | [한국어](SiriusMultiEditorUserManual.koKR.md) | [All guides](README.md)

## 1. Purpose

`SiriusMultiEditorControl` is available for WinForms and WPF and shares one `IDocument` and editor while switching among one to four indexed Scanner/Laser/Marker device sets. It does not edit multiple recipes simultaneously; it connects the same recipe to multiple device configurations for status inspection and execution.

For one document and several device sets, see [WinForms](../demos/editor_multiple2/Form1.cs) and [WPF](../demos/wpf_editor_multiple2/MainWindow.xaml.cs). To open separate editors and documents, see [editor_multiple](../demos/editor_multiple/Form1.cs) and [wpf_editor_multiple](../demos/wpf_editor_multiple/MainWindow.xaml.cs). The editable controls are in `editor_ui` and `wpf_editor_ui`.

## 2. Initialization Order

1. Call `Core.Initialize()` before creating the editor. A `false` return means evaluation mode. If your application requires a license, call `Core.Cleanup()` and exit before creating the editor.
2. Set `MaxDeviceCounts` to 1–4. Valid indices are zero-based and less than `MaxDeviceCounts`.
3. For each index call `EditorHelper.CreateDevices`. The helper reads the corresponding sections of `config.ini`. It creates no remote endpoint.
4. Register each successful set using `RegisterDevices(index, ...)`. Check marker preparation before proceeding.
5. Call `SwitchDevices(index)` for the desired set and verify the selected devices.
6. On failure, stop registering sets. Follow the same shutdown procedure as for a normal close to release any previously registered sets.

## 3. RegisterDevices

`RegisterDevices` takes the index followed by the scanner, laser, power meter, I/O ports, marker and optional remote and MCP server. Each remote belongs to a device set. The editor has one `MCPServer`. Registration returns `void`. The demos explicitly check `marker.Ready(editor.Document, editor.View, rtc, laser, powerMeter)` after registration. `marker.IsReady` also reflects the current document and equipment status.

Use the same index across the registered arrays.

- `Scanners[index]`
- `Lasers[index]`
- `PowerMeters[index]`
- `Markers[index]`
- `DIExt1s[index]`, `DILaserPorts[index]`, `DOExt1s[index]`, `DOExt2s[index]`, `DOLaserPorts[index]`
- `Remotes[index]`

## 4. SwitchDevices

`SwitchDevices(index)` re-connects the active Scanner/Laser/Marker to the sub-UI control and PropertyGrid. The document and selected objects are retained, but the PropertyGrid items and status indications supported by the active device may be different.

Switch only between registered sets while all markers are idle. WPF can return `false` when a set is incomplete or a marker is busy. WinForms can log a missing device and still return `true`. Check the result, `CurrentDeviceIndex` and the selected scanner, laser and marker. A successful switch alone does not establish marking readiness.

## 5. Safety and Cleanup

- Many devices share the same Document so don’t change process data when one Marker is Busy.
- Check KFactor, correction files, Laser Mode, PowerMax and PowerMap for each set according to the index.
- Keep the document reference. Await `editor.DisposeDevices()` once on the UI thread to release the registered MCP server, remotes and devices. Dispose the control and then the host-owned document after all viewers detach. Call `Core.Cleanup()` once at application shutdown after successful initialization.
- The real Marker Start shortcut can run the selected active device.

## 6. Difference from Multi-Beam

Each selected set can use a different scanner and laser. In a [multi-beam system](MultibeamDeveloperManual.md), a pair of RTCs shares one laser through AOM and token control. The owner of that shared laser must release it once after all users have finished.

## 7. WinForms and WPF hosts

The two frameworks share indexed device registration and asynchronous cleanup, but have different control types and layout systems. WinForms demo forms use a 96-DPI `AutoScaleMode.Dpi` baseline; WPF windows use device-independent layout and a Per-Monitor V2 manifest. See [WinForms](WinForms.md) and [WPF](WPF.md). Register an MCP server on the multi-editor through `MCPServer` so `DisposeDevices()` can close it before the device sets.

## Entity grips and Font Editor

The viewport supports Move/Vertex/Size with Tab and reverse cycling with Shift+Tab,
V/Shift+V grip navigation, G magnetic snapping and F/Ctrl+F Fit. Editing is
Undo/Redo-safe. Move includes whole-entity movement and supported axis rotation; Size edits dimensions or model scale. See [Editor](EditorUserManual.md) for input focus and grid rules.
Open **Font Edit** from the context menu for the separate font-file workflow;
see [Font Editor](FontEditorUserManual.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
