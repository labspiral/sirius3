# RTC Laser Marker Control User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](MarkerUserManual.md) | [한국어](MarkerUserManual.koKR.md) | [All guides](README.md)


## 1. Overview

This guide explains how to use Sirius3 `MarkerRtc` and `MarkerRtcControl` for laser processing with a SCANLAB RTC controller. The Marker converts drawing entities into RTC list commands, submits those commands to the controller, and manages execution state.

## 2. Mark targets

**All** processes eligible entities on the requested page. **Selected** limits processing to selected entities.

## 3. Processing order

- **LayerFirst** processes all layers at one offset before advancing to the next offset.
- **OffsetFirst** processes one layer across all offsets before advancing to the next layer.

## 4. Equipment checks

Enable the supported temperature, supply and position acknowledgement checks for the installed scan head. Verify the optical path, guarding and interlocks independently.

## 5. Starting a job

Initialize the scanner, laser and marker. Check `Ready(document, view, scanner, laser, powerMeter)` with the same objects registered in the editor. The shorter `Ready(document)` prepares a document on that binding. It can fail while busy or if regeneration fails. Use the following example only after binding and operator authorization.

```csharp
using SpiralLab.Sirius3.Document;
using SpiralLab.Sirius3.Marker;
using System.Threading.Tasks;

async Task<bool> MarkPageAsync(IMarker marker, IDocument document, DocumentPages page)
{
    if (marker == null || document == null || marker.IsBusy || document.IsSimulationWorking)
        return false;
    if (!marker.Ready(document) || !object.ReferenceEquals(marker.Document, document)
        || !document.IsReady || document.IsSimulationWorking || !marker.IsReady
        || marker.IsBusy || marker.IsError)
        return false;

    return await marker.Start(page);
}
```

`Start()` defaults to `DocumentPages.Page1`. Pass `document.Page` explicitly for the current page. Recheck the target after confirmation dialogs, handle exceptions in the caller and keep Stop available while awaiting the job.

## 6. Buffering and measurement

Select `Single` only if all commands fit in the buffer. `Auto` can split transmission. For a graph, enclose the geometry in measurement entities and enable `IsMeasurementPlot`. See [measurement](MeasurementUserManual.md).

## 7. Status and completion

`IsReady`, `IsBusy` and `IsError` report current state. Await the Boolean result of `Start(page)`. A rejected start can return `false` without raising `OnStarted` or `OnEnded`. Dispatch UI updates to the UI thread and detach temporary handlers in `finally`.

## 8. Stop, reset and preview

Await `marker.Stop()` when cancelling. A failure or timeout requires inspection of the scanner and laser. Check actual position before continuing. Stop does not guarantee a return to the origin. Once the cause is resolved, reset only the same idle marker if necessary and check `Reset()` for success. Guide preview helps check selected bounds. Verify the travel envelope separately.

## 9. Scripts

- ScriptingInstance: Use 'ScriptFactory.Create' to create and specify external script objects.
- If you use TextConverters.SimpleScript for text and barcode objects, this script automatically supports string conversion.
- In the EditorControl, the short key (F2) allows you to verify and edit the properties of ScriptingInstance.

## 10. MarkerFactory and implementation selection

`MarkerFactory` creates an instance; it does not initialize devices, take ownership of the scanner or start a job. Choose the marker for the initialized scanner and bind the same document/view/scanner/laser/power meter through the editor's `RegisterDevices`/marker `Ready` flow.

| Factory / instance | Processing structure | Appropriate use and differences |
|---|---|---|
| CreateVirtual → MarkerVirtual | Software processing without physical RTC execution. | Device-free traversal/host development; does not validate hardware timing. |
| CreateRtc → MarkerRtc | Begins, ends and executes RTC lists at layer/offset boundaries. | General RTC4/5/6 workflow; handles layer-level ALC processing. |
| CreateRtcFast → MarkerRtcFast | Uses one continuous logical list between ListBegin and ListEnd rather than a separate pair for each layer. | Reduces submission overhead; suited to a single EntityLayer, for example MoF. Automatic buffering can still divide the native transmission. Layer-level ALC setup is not provided. |
| CreateSyncAxis → MarkerSyncAxis | Builds jobs by layer motion type through IRtcSyncAxis and coordinates laser lists. | syncAXIS scanner/stage processing; requires the compatible controller/job configuration. |
| CreateAuto(IRtc) | IRtcSyncAxis → SyncAxis; RtcVirtual → Virtual; otherwise Rtc. | Does not automatically choose RtcFast. |

```csharp
using SpiralLab.Sirius3.Marker;

// Creation only. Bind initialized devices before starting a job.
IMarker marker = MarkerFactory.CreateRtc(0);
IMarker fastMarker = MarkerFactory.CreateRtcFast(0);
IMarker syncMarker = MarkerFactory.CreateSyncAxis(0);
```

Fast is a different submission strategy, not a guarantee of a faster physical scan. Keep required per-layer setup and controller capabilities explicit when switching implementations. Do not substitute an ordinary RTC marker for a syncAXIS job marker. Factory selection alone does not commission a scanner, stage or laser.

Check `Initialize()` before registering a new marker. Dispose any unused factory instance when replacing it with a custom marker. After registration await the editor's `DisposeDevices()` before disposing its document and cleaning up Core.

## 11. Public marker source

The public [editor_marker](../demos/editor_marker/editor_marker.csproj) demo supplies [Form1.cs](../demos/editor_marker/Form1.cs) and custom MyMarkerRtc, MyMarkerRtcFast and MyMarkerSyncAxis source. It is a NuGet consumer in namespace Demos. The host selects MyMarkerRtc for ordinary RTCs, MyMarkerSyncAxis for syncAXIS and the built-in virtual marker for RtcVirtual. MyMarkerRtcFast is supplied for customization but is not the default selection.

Use these sources to study traversal, list/job boundaries and hooks. Preserve initialization, capability checks, failure/abort handling and device ownership when changing them. A copied implementation must be reviewed against the installed SDK and the current library version.

## 12. Offset position and per-location data

`Offsets` adds placement through Translate.X/Y/Z (mm), AngleZ (degrees, positive counterclockwise) and Scale. ExtensionData carries per-location metadata; it does not alter coordinates. Z is a coordinate displacement, not an implicit stage-move request. Prepare offsets while idle and avoid duplicating the entity's placement transform.

With `TextConverters.Offset`, a plain ExtensionData string supplies the same value to all converted entities. `MyBarcode|A|MyText|B` assigns values by entity Name; JSON can represent values containing the separator. Delimiter names are case-insensitive, JSON keys are case-sensitive, and repeated delimiter names use the last matching pair. See [Offset](OffsetUserManual.md) for the parser, worked examples and transformation order.

Related guides: [syncAXIS](MarkerSyncaxisUserManual.md), [laser adapters](LaserUsermanual.md), [digital I/O](DigitalIOUserManual.md).

## 13. Per-offset processing callbacks

`OnBeforeOffset` and `OnAfterOffset` provide the current index and Offset and return a Boolean continuation result. Use them for per-location processing conditions or monitoring, while keeping UI dispatch and final state restoration in the host. Their timing depends on the marker's buffering and LayerFirst/OffsetFirst procedure; an After callback need not mean physical completion. See [callback signatures and lifetime](OffsetUserManual.md#offset-callbacks) and the [syncAXIS laser-delay example](Rtc6SyncaxisUserManual.md#syncaxis-setup).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
