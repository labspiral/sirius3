# TreeView Page Control User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](TreeviewUserManual.md) | [한국어](TreeviewUserManual.koKR.md) | [All guides](README.md)

## 1. Hierarchy and Processing Order

`TreeViewPageControl` displays the Layers, Groups, BlockInsert entries, and entities in one Page as a hierarchy. Moving nodes up or down or reorganizing them with drag-and-drop also changes the actual Marker execution order.

## 2. Selection and Synchronization

When you select the nodes in TreeView, the Editor selection and PropertyGrid are updated, and when you select in Editor, the nodes are synchronized.

- Bold: Active Layer
- Strikethrough: `IsAllowMark = false`
- Gray: `IsAllowRender = false`

## 3. Structure Editing

- Additional Layer
- Mixed/Uniform Group Creation and Ungroup
- Block/Block Insert Conversion
- Change the order to up/down
- Move Layers with drag-and-drop, or move entities between Layers

Mixing different layer levels or placing the Layer below the Entity is rejected. Mass nodes may display extension confirmation according to the `UI.Config.MaxTreeNodeItems` standard.

## 4. Arrow Keys When TreeView Has Focus

When TreeView has focus, Up/Down/Left/Right navigate, collapse, or expand nodes even when a modifier key is held. Therefore, the editor's `CTRL+Arrow` entity movement shortcut does not run. Click the editor first to move focus before using keyboard movement shortcuts.

## 5. Editor and marker shortcuts

TreeView forwards non-directional editor and marker shortcuts. Each handled shortcut runs once, preventing duplicate actions or native node searches from the same key.

| Key | Action |
|---|---|
| `CTRL+C/X/V` | Copy / Cut / Paste |
| `CTRL+Z/Y` | Undo / Redo |
| `R` / `CTRL+R` | Toggle rendering permission |
| `M` / `CTRL+M` | Toggle marking permission |
| `F` / `CTRL+F` | Fit the selection, or active-layer contents if nothing is selected |
| `V` / `Shift+V` | Next / previous Grip |
| `G` | Toggle magnetic Grip snap |
| `F1` / `Ctrl+F1` / `Ctrl+Alt+F1` | Fast / normal / slow simulation |
| `F4` | Preview |
| `F5` | Start actual marking of the current page |
| `F6` / `F8` | Stop / Reset |

F5 can start real marking while TreeView has focus. Check the active devices, page and work area before use. If the document, marker or page changes during confirmation, the shortcut cancels the start. Failed regeneration or marker preparation also blocks the start. Recheck the target and correct the reported error before trying again.

These letter shortcuts work in the Page, Block, Substrate and Wafer trees in
WinForms and WPF. A handled letter does not also search for another node. Text
inputs keep their editing keys, and Tab keeps normal focus navigation; focus the
viewport for Tab/Shift+Tab mode changes. V/Shift+V is also forwarded to the viewport. M changes marking permission
and adds an Undo/Redo action; it does not start marking.

## 6. HiDPI and framework support

WinForms 1.15.0 measures TreeView rows and node styles for the current DPI, including pages first displayed after a DPI change. `UI.Config.TreeviewFontSize` remains a logical point size and can refresh existing trees when changed on the UI thread. WPF supplies its own tree adapter and device-independent layout. See [WinForms](WinForms.md) and [WPF](WPF.md).



In the viewport, Tab/Shift+Tab changes Move/Vertex/Size modes. Tab in the tree moves focus.

### Page tabs, active layer and reusable blocks

1. Each of the four page tabs owns a `TreeViewPageControl`. Switching tabs changes
   the document's page; the bold layer is that page's active editing destination.
   See [page synchronization](DocumentUserManual.md).
2. Select source objects and use the Block command to create a reusable master.
   `IDocument.ActBlock` is the document action behind this operation. The separate
   `TreeViewBlockControl` displays the block library.
3. Insert the master repeatedly as `EntityBlockInsert`. Each insertion has its
   own position, scale and rotation. Edit the master to change every reference;
   edit an insertion to change only its placement. This is useful for repeated
   laser patterns. See [entity containers](EntityUserManual.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
