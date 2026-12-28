# TextConverters & ITextConvertible Developer Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](TextConvert.md) | [한국어](TextConvert.koKR.md) | [All guides](README.md)

## 1. Overview

`ITextConvertible` is the common interface for transforming text or barcode data immediately before marking. The `TextConverters` enum selects how the original `SourceText` is converted into `ConvertedText`.

Public `demos/editor_barcode_textconvert` creates Data Matrix and Text and then applies Event, SimpleScript, File, Offset, and Link each.

## 2. Supported Entities

The representative objects implementing `ITextConvertible` are as follows.

- `EntityText`, `EntitySiriusText` and Circular Text
- `EntityImageText`
- `EntityBarcode1D_v2`
- `EntityQRCode`, `EntityDataMatrix`, `EntityPDF417`, `EntityAztec`

Make sure your actual support is converted to `ITextConvertible`.

## 3. ITextConvertible Properties

| Property | Purpose |
|---|---|
| `IsAllowConvert` | `true` only performs dynamic conversion. |
| `TextConverter` | `Event`, `SimpleScript`, `File`, `Offset`, `Link` |
| `SourceText` | Original string, script or default value |
| `ConvertedText` | Conversion results used in real shapes and marks |
| `ExternalFile` | Text file to read in file mode. |
| `LinkEntity` | The entity name link. |

When `IsAllowConvert = true`, the application must not overwrite `ConvertedText` arbitrarily. The Marker updates the value according to the selected conversion method and regenerates the required geometry.

## 4. Conversion Timing and Failure Handling

When conversion is enabled, the marker obtains a value for each target and prepares a processing copy with the required text or barcode geometry. The library releases this temporary copy after marking. A null or empty result, failed script, exhausted file, missing offset data or invalid link stops the operation. Check the entity name and conversion mode in the log.

Use test data and a separate copy of the input queue when verifying file and serial-number conversion. Marker Preview can operate hardware.

## 5. TextConverters.Event

`IMarker.OnTextConvert` receives the marker and conversion target. Use the supplied target when deciding which value to return. Temporarily disable conversion when changing a converter and its inputs. Enabling it after setup avoids evaluating partially configured scripts.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode))
    throw new InvalidOperationException("Missing conversion target MyBarcode.");
barcode.IsAllowConvert = false;
barcode.TextConverter = TextConverters.Event;
barcode.IsAllowConvert = true;

marker.OnTextConvert -= Marker_OnTextConvert;
marker.OnTextConvert += Marker_OnTextConvert;

string Marker_OnTextConvert(IMarker activeMarker, ITextConvertible target)
{
    if (target is IEntity entity &&
        (entity.Name == "MyBarcode" || entity.Name == "MyText"))
        return DateTime.Now.ToString("HH:mm:ss");

    return target?.SourceText;
}
```

This event can be called from the Marker's non-motion workflow. Do not touch the UI Control directly, do not register multiple Handler in one Marker. If there are multiple Handler, a warning will be recorded and the final return value will result.

## 6. TextConverters.SimpleScript

Evaluate `SourceText` as C# Script in `Marker.ScriptInstance`.

```csharp
if (!document.FindByName("MyText", out IEntity textEntity) ||
    !(textEntity is ITextConvertible text))
    throw new InvalidOperationException("Missing conversion target MyText.");
text.IsAllowConvert = false;
text.TextConverter = TextConverters.SimpleScript;
text.SourceText = @"Time(""HH:mm:ss"")";
text.IsAllowConvert = true;
```

To use a serial number instead, change the script on the same entity.

```csharp
text.SourceText = @"NextSerialNo(1)";
```

A multiline script can combine the date, serial number and shift.

```csharp
text.SourceText = @"
string date = Date(""yyMMdd"");
string serial = NextSerialNo(""D5"");
string shift = Shift(""A"", ""B"", ""C"");
return $""{date}-{serial}-{shift}"";
";
```

Script files and `IScript` implementation please see `ScriptUserManual.md` and Public `demos/editor_script`.

## 7. TextConverters.File

Read one line by one from the first line of `ExternalFile` The lines used for real marking are removed from the file, so separate the original file from the Queue file for production.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode))
    throw new InvalidOperationException("Missing conversion target MyBarcode.");
barcode.IsAllowConvert = false;
barcode.TextConverter = TextConverters.File;
barcode.ExternalFile = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "test.txt");
barcode.IsAllowConvert = true;
```

When two objects share a file at the same time, each object consumes a line separately. to display the same data in Barcode and Text, one is made as Event/File Master and the other is safe to use the Link.

## 8. TextConverters.Offset

Currently I use `Marker.WorkingSet.Offset.ExtensionData`.

Single value:

```csharp
marker.Offsets = new[]
{
    new Offset(-10, 0) { ExtensionData = "LEFT" },
    new Offset(+10, 0) { ExtensionData = "RIGHT" }
};
```

Individual values:

```csharp
barcode.Name = "MyBarcode";
text.Name = "MyText";
barcode.TextConverter = TextConverters.Offset;
text.TextConverter = TextConverters.Offset;
barcode.IsAllowConvert = text.IsAllowConvert = true;

marker.Offsets = new[]
{
    new Offset(-10, 0)
    {
        ExtensionData = "MyBarcode|DM-001|MyText|TEXT-001"
    },
    new Offset(+10, 0)
    {
        ExtensionData = "MyBarcode|DM-002|MyText|TEXT-002"
    }
};
```

The default distinctor is `|` in `UI.Config.RemoteSeparator`. The conversion order may vary depending on LayerFirst/OffsetFirst, so check the actual order with the OffsetIndex in WorkingSet.

## 9. TextConverters.Link

`LinkEntity` identifies another entity by name. In this example `MyText` uses the current `ConvertedText` of `MyBarcode`. Define the `Marker_OnTextConvert` handler from section 5 first.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode) ||
    !document.FindByName("MyText", out IEntity textEntity) ||
    !(textEntity is ITextConvertible text))
    throw new InvalidOperationException("Create MyBarcode and MyText first.");

barcode.IsAllowConvert = text.IsAllowConvert = false;
barcode.TextConverter = TextConverters.Event;
marker.OnTextConvert -= Marker_OnTextConvert;
marker.OnTextConvert += Marker_OnTextConvert;

text.TextConverter = TextConverters.Link;
text.LinkEntity = "MyBarcode";
barcode.IsAllowConvert = true;
text.IsAllowConvert = true;
```

Process the source barcode before the linked text to avoid an empty or stale value. Linking to another `Link` entity logs an error and stops marking. Markers sharing a document read the latest value on the source at lookup time. Later updates do not change an already prepared processing copy.

## 10. Demo execution flow

1. Wait for device setup and marker preparation in [editor_barcode_textconvert](../demos/editor_barcode_textconvert/Form1.cs). Save any current work before clicking **Create**. It resets the document with `ActNew()`, then adds `MyBarcode` (Data Matrix) and `MyText` (Windows text) together.
2. Use the conversion buttons after creating the pair or reopening a matching sample. Keep both names unique in the active layer. If a target is missing, renamed, duplicated or of the wrong type, restore the pair first. The demo skips changes during marking, simulation and shutdown, or when editing is locked.
3. **Event Handler** supplies the current time for each target. **Link** processes the barcode first and reuses its value for the text. Keep the barcode before the text in the layer. **Simple Script** sets `NextSerialNo(1)` for the barcode and `Time("HH:mm:ss")` for the text.
4. **External File** uses `test.txt` beside the executable. The demo leaves the current mode unchanged if the file is missing. Provide separate test data since the two targets consume separate lines.
5. **Offset with Extension Data** sets two positions at X = −10 mm and +10 mm with separate values for each target. Switching modes, creating a new document or opening a file restores the preceding offset array if the demo's array is still assigned.
6. On shutdown await `DisposeDevices()`, detach callbacks and release the host-owned document before calling `Core.Cleanup()`.

## Related features

See [Offset coordinates and data parsing](OffsetUserManual.md), [text](TextUserManual.md), [barcodes](BarcodeUserManual.md), [hatching](HatchUserManual.md) and [complete EntityFactory](EntityUserManual.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
