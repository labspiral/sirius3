# ViewerControl User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](ViewerUserManual.md) | [한국어](ViewerUserManual.koKR.md) | [All guides](README.md)

## 1. View a document

Use ViewerControl to inspect drawings or monitor a processing path without
editing geometry in the viewport. Assign the host's `IDocument` to `Document`.
An editor and multiple viewers can share it; edits made elsewhere are reflected
in the viewers. A viewer is not an interlock or a lock on external document changes.

## 2. Cameras and appearance

Wheel zooms around the pointer, middle drag pans and right drag rotates a
perspective camera. Use Fit to inspect the intended region. Choose different
cameras for top/side inspection in separate windows. Imported mesh colors and
textures affect visualization, while machining follows prepared paths and pens.

## 3. Integration and cleanup

In [editor_viewer](../demos/editor_viewer/Form1.cs), each WinForms viewer receives the editor's `Document`. The host uses `Show(this)` to track owned windows and sets `viewerControl.Document = null` on `FormClosed`. Closing an individual viewer leaves the document available to the editor and other viewers.

At application shutdown, await the editor's `DisposeDevices()`, close the owned viewer windows, detach the document from the editor and dispose the document once. A WPF viewer may be unloaded and loaded again. Call `Dispose()` on final close to release its view resources. See [WinForms](WinForms.md) and [WPF](WPF.md).

For editing, use [EditorControl](EditorUserManual.md). See
[view/camera](ViewUserManual.md), [simulation](SimulationUserManual.md) and
[Font Editor](FontEditorUserManual.md) for the related workflows.


---
2026 Copyright (c) SpiralLAB. All rights reserved.
