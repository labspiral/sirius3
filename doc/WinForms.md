# Sirius3 WinForms integration guide

> Sirius3 Core/UI 1.18.0 API reference

[English](WinForms.md) | [한국어](WinForms.koKR.md) | [WPF](WPF.md) | [All guides](README.md)

## 1. Packages and demo projects

Use compatible `SpiralLab.Sirius3`, `SpiralLab.Sirius3.UI` and `SpiralLab.Sirius3.Dependencies` NuGet packages. Keep the Dependencies runtime files with the application. The current shared [demo helper](../demos/helper.cs) calls both direct MQTT overloads, so projects that compile it require Core/UI 1.18.0 or later even if they select another protocol in `config.ini`. See [MQTT configuration](Remote/README.md).

The public demos use Visual Studio 2022 or later and target `net481;net8.0-windows;net9.0-windows`. The library also supports `net10.0-windows`; that target is outside the current public demo configuration.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFrameworks>net481;net8.0-windows;net9.0-windows</TargetFrameworks>
    <UseWindowsForms>true</UseWindowsForms>
    <LangVersion>latest</LangVersion>
    <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="SpiralLab.Sirius3" Version="1.*" />
    <PackageReference Include="SpiralLab.Sirius3.UI" Version="1.*" />
    <PackageReference Include="SpiralLab.Sirius3.Dependencies" Version="1.*" />
  </ItemGroup>
</Project>
```

| Demo | Entry files and purpose |
|---|---|
| [beginner](../demos/beginner/Form1.cs) | `Program.cs`, `Form1.cs`, `Form1.Designer.cs`: basic editor and explicit device creation; inspect its scanner factory before running it |
| [editor_ui](../demos/editor_ui/Form1.cs) | `Form1` for one device set, `Form2` for multiple sets; editable control sources in namespace `Demos` |
| [editor_multiple2](../demos/editor_multiple2/Form1.cs) | Indexed device registration and switching |
| [editor_viewer](../demos/editor_viewer/Form1.cs) | Separate viewer windows sharing a document |
| [editor_fieldcorrection_3d](../demos/editor_fieldcorrection_3d/Form1.cs) | Opens the [3D calibration dialog](Correction3dUserManual.md) with a ready 3D RTC configured through `config.ini`. |
| [editor_remote_mcp](../demos/editor_remote_mcp/MainForm.cs) | Authenticated HTTP MCP server and asynchronous shutdown |

Package controls use namespace `SpiralLab.Sirius3.UI.WinForms`. The source examples in `editor_ui` use `Demos` and still consume NuGet packages.

The public APIs provide SVG vector and 3MF mesh import, `IDocument.ActClip` clipping, and global Linear/PCHIP interpolation through `Config.PowerMapInterpolationMode`. Public demos retain `Version="1.*"` references; restore NuGet packages after an update and check the resolved version. See [document import](DocumentUserManual.md), [clipping](ClippingUserManual.md), and [PowerMap](PowermapUserManual.md).

When copying `editor_ui`, keep both controls' `.cs`, `.Designer.cs` and `.resx` files, shared `EditorControlSupport.cs`, and the resources they use together. Public source keeps namespace `Demos` and NuGet references, and uses public APIs in place of library-internal methods.

### Language resources and native assets

The public demos retain `ko-KR;zh-CN;ja-JP;de-DE;vi-VN;es-ES` in
`SatelliteResourceLanguages`. English (United States) is neutral. Vietnamese
and Spanish appear only when the restored packages supply the resources and
the host selects `vi-VN` or `es-ES` before creating controls. Keep these
cultures in your own explicit satellite resource list if you use them. The
project setting alone does not translate the demo's own labels.

Sirius3 1.18.0 filters unused SkiaSharp, HarfBuzzSharp, and PDFium native
files from Windows build and publish output, also for indirect references.
They keep the Windows x86/x64 files supplied in `x32` and `x64` and retain
the three libraries' ARM64 runtime files when ARM64 is selected explicitly.
This does not imply ARM64 support for vendor devices. Set
`Sirius3FilterNativeAssets=false` to disable the filter. Check a fresh output
folder; the filter does not remove files left by earlier builds.

## 2. Configure DPI before creating forms

On .NET 8/9, `ApplicationHighDpiMode=PerMonitorV2` is applied through the generated `ApplicationConfiguration.Initialize()`. Call it before constructing any form or control. Set the UI culture before creating localized controls.

```csharp
[STAThread]
static void Main()
{
#if NET8_0_OR_GREATER
    ApplicationConfiguration.Initialize();
#else
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
#endif
    bool licensed = SpiralLab.Sirius3.Core.Initialize();
    try
    {
        if (!licensed)
            return;

        using (var form = new MainForm())
            Application.Run(form);
    }
    finally
    {
        SpiralLab.Sirius3.Core.Cleanup();
    }
}
```

This example requires a valid license. If `Core.Initialize()` returns `false`, Core has started in evaluation mode. Call `Core.Cleanup()` once before exiting.

This entry point owns Core initialization and cleanup. Its form must finish asynchronous device cleanup before allowing closure; do not duplicate Core initialization or cleanup in the form.

For `net481`, add the following section to the executable's `App.config`:

```xml
<configuration>
  <System.Windows.Forms.ApplicationConfigurationSection>
    <add key="DpiAwareness" value="PerMonitorV2" />
  </System.Windows.Forms.ApplicationConfigurationSection>
</configuration>
```

The executable manifest must declare Windows 10 compatibility with `supportedOS` ID `{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}`. Keep the Framework DPI selection in app.config instead of adding a competing DPI declaration to that manifest. An ordinary unsigned demo uses `uiAccess="false"`.

The public demos already share these Framework settings through [Directory.Build.targets](../demos/Directory.Build.targets), [WinForms.App.net481.config](../demos/WinForms.App.net481.config), and [WinForms.app.manifest](../demos/WinForms.app.manifest). Existing project-specific manifests are retained. When copying one demo outside this directory, copy or recreate those settings too. The Framework-only configuration section must not be added to a modern .NET application's config. See Microsoft's [Framework HiDPI setup](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms).

## 3. Main form design and custom layout

The main form's generated design file uses a 96-DPI baseline:

```csharp
this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
```

Change both values together: `(6F, 13F)` is the previous font-based baseline. Apply the same DPI baseline to additional forms and dynamically created viewer windows. Set `Dock` and `Anchor` for resizable editor panels; use `TableLayoutPanel` or `FlowLayoutPanel` for custom buttons and fields. Size selection dialogs from their content and give resizable dialogs a usable minimum size.

Keep font sizes in logical points. Sirius3 scales its owned toolbar images, tabs, TreeView rows, PropertyGrid description area, and custom value editors. Do not multiply those metrics by the display scale again. Custom owner-drawn UI still needs its own current-DPI measurements.

Process DPI awareness belongs to the executable. Referencing the UI DLL does not enable it for the host. Existing products with font-based forms should review their own layout before changing their scaling baseline.

### syncAXIS setup and nested fonts

In 1.17.1, assigning the initialized `IRtcSyncAxis` device shows a syncAXIS setup tab in ScannerControl. The integrated editor passes its document and marker; a separately hosted ScannerControl needs the same `Document`, `Scanner` and `Marker` assignments. Keep one host owner for those objects. See [setup steps, Create's document reset and Run](Rtc6SyncaxisUserManual.md#syncaxis-setup).

Keep nested user-control fonts in logical points and allow one DPI scaling pass. Scanner/setup panels, Font Editor, PowerMap preview and serial controls follow the common WinForms font/DPI handling. Do not enlarge each child font again or mix an old font-based baseline into a 96-DPI host. Check resize, monitor changes, numeric inputs and wrapped descriptions at the target display scale.

## 4. Register documents and devices

Initialize Core before constructing the editor. Read `config*.ini` and use the demo factories in [helper.cs](../demos/helper.cs) to create and initialize the scanner, laser, power meter, digital I/O, and marker. The `beginner` demo creates its devices explicitly instead. Use virtual device factories when checking UI without equipment.

Run this initialization step on the owning UI thread inside a startup error handler. The demo helper disposes any devices it created and clears its outputs on failure. Register only a successful set. Optional ports and the power meter can be null.

```csharp
if (!EditorHelper.CreateDevices(out var rtc, out var laser,
    out var diExt1, out var diLaserPort, out var doExt1, out var doExt2,
    out var doLaserPort, out var powerMeter, out var marker))
    throw new InvalidOperationException("Device initialization failed.");

editor.RegisterDevices(rtc, laser, powerMeter,
    diExt1, diLaserPort, doExt1, doExt2, doLaserPort, marker);
if (!marker.Ready(editor.Document, editor.View, rtc, laser, powerMeter))
    throw new InvalidOperationException("Marker preparation failed.");
```

`RegisterDevices` returns `void`. It calls `Ready` internally but does not expose the result. The [editor_ui](../demos/editor_ui/Form1.cs) demo checks the Boolean result of an explicit `Ready` call before continuing. `IsReady` also reflects current document and device status. If preparation fails, stop startup and follow the normal asynchronous shutdown path for registered devices. See [multiple device sets](SiriusMultiEditorUserManual.md).

Select an entity in the editor or TreeView before changing its properties. Use document actions to preserve Undo/Redo and geometry regeneration. Shared documents have one disposal owner; do not dispose a document while another viewer still uses it.

## 5. MCP and asynchronous shutdown

Create MCP after the device set and marker are prepared. `MCPFactory.CreateServer` constructs the server. Set `AccessMode` before `await server.Start()` and check the result. For the [direct MQTT demo](Remote/README.md), assign `editor.Remote = remote` before awaiting `remote.Start()` once. Both features require the Remote license option. See [MCP setup](MCP.md) and [remote protocols](RemoteProtocolManual.md).

In 1.15.0, `DisposeDevices()` returns `Task`. Call and await it on the owning UI thread before releasing the editor or document. It first awaits the registered MCP server and remote connections, then disposes the remaining devices. A normal control `Dispose()` does not replace device cleanup.

Use the `FormClosing` pattern in the linked demos: cancel the first close, guard against repeated requests, yield back to the event loop, await cleanup, then allow a second `Close()`. Do not block the UI thread with `.Wait()` or `.Result`. Log cleanup failures and continue releasing host-owned resources.

| Ownership | Cleanup |
|---|---|
| MCP/remote registered on the editor | Included in `await editor.DisposeDevices()` |
| Separately owned MCP/remote | Await `DisposeAsync()` before releasing its editor or marker |
| Editor control | Dispose after device cleanup |
| Host-owned document | Detach from all viewers and dispose once |
| Core | Call `Core.Cleanup()` once after the UI/device lifetime ends |

If `await DisposeDevices()` gives CS4008, the compiler resolved an older `void` signature. Verify the restored UI package and assembly, then refresh the affected package/version. Keep `await` when consuming the asynchronous API.

## 6. Check the resulting application

Check cold startup at 100%, 150%, and 200%, movement between monitors, and pages first opened after a DPI change. Inspect combo boxes, dialog minimum sizes, toolbar images, TreeView rows, PropertyGrid descriptions, and the editor viewport. Compilation alone does not verify DPI layout or GPU rendering. Review the configured devices before launching a demo; only one Sirius3 process should own them at a time.

Related guides: [integrated editor](SiriusEditorUserManual.md), [multi-editor](SiriusMultiEditorUserManual.md), [UI configuration](Sirius3UIConfigUserManual.md), [WPF](WPF.md).

## Entity grips and Font Editor

The viewport supports Move/Vertex/Size with Tab and reverse cycling with Shift+Tab,
V/Shift+V grip navigation, G magnetic snapping and F/Ctrl+F Fit. Editing is
Undo/Redo-safe. Move includes whole-entity movement and supported axis rotation; Size edits dimensions or model scale. See [Editor](EditorUserManual.md) for input focus and grid rules.
Open **Font Edit** from the context menu for the separate font-file workflow;
see [Font Editor](FontEditorUserManual.md).

See the [editor guide](EditorUserManual.md) for current Grip modes, curve centers and keyboard input. [Font Editor](FontEditorUserManual.md) covers conversion; [Document](DocumentUserManual.md) covers PDF pages and page switching.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
