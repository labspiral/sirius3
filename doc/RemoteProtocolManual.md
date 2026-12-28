# Remote Control Protocol Manual

> API reference: Sirius3 Core/UI 1.18.0 (public features)

[English](RemoteProtocolManual.md) | [한국어](RemoteProtocolManual.koKR.md) | [All guides](README.md)

## 1. Choose a connection

| Connection | Data format | Where to start |
| --- | --- | --- |
| MQTT 5 | One UTF-8 JSON object per message | [Direct MQTT connection and editor_remote](Remote/README.md) |
| TCP/IP server, RS-232 or WebSocket | Delimited text commands | Sections 2–6 below |
| HTTP MCP | Tool calls from an authenticated client | [MCP guide](MCP.md) |

### Read status over MQTT 5

Use Core/UI 1.18.0 or later for the prefix or four-topic `CreateMqtt` overload. The older 1.17.2 two-topic signature cannot be used with the [current demo helper](../demos/helper.cs). See the [migration and configuration steps](Remote/README.md). Set `PROTOCOL=MQTT` and `TOPIC_PREFIX=equipment/laser01` under `[REMOTE0]` in [config.ini](../demos/config.ini). Connect the editor and HMI to the same broker. Subscribe to `equipment/laser01/result`, `equipment/laser01/state` and `equipment/laser01/event`. Publish this request to `equipment/laser01/command` with Retain off.

```json
{"id":"q1","command":"Status"}
```

Match the request ID and `Snapshot` on `result`. Read the mode and status on `state`. For marking, check `success` on the `Ended` event with the original Start ID. The delimiters, terminators and `RegisterCommandHandler` examples in sections 2–6 apply only to text protocols.

### TCP/IP, serial and WebSocket text protocol

- The TCP server example in [config.ini](../demos/config.ini) uses port `50001`.
- Separate arguments with `|` and end each command with `;` by default.
- The basic responses are `OK;` on success and `NG;` on failure.
- Use the [test page](Remote_WebSocket_Demo.html) to try WebSocket commands.

## 2. Control mode

In Local mode the built-in commands reject marker control, recipe changes, offset updates, text updates and property writes. Read the status and control mode before requesting a change. In Remote mode these operations still depend on the marker state and command arguments.


## 3. Push Notification

The editor sends notifications for marking start and completion.

- `Status|Started;` indicates that marking has started.
- `Status|Ended|{Result}|{Elapsed};` reports `OK` or `NG` and elapsed seconds to three decimal places. If no elapsed time is available, the last field is `0`.


## 4. Main Command List


## 4.1 Mark control (Marker control)

- `marker|start;` defaults to Page 1. To select another page explicitly, use `marker|start|2;` with a page number from 1 to 4. Validate the integer at the sender. A nonnumeric page can fall back to Page 1.
- `OK;` acknowledges dispatch. Check the `Status|Started;` and `Status|Ended|...;` notifications for actual progress and completion.
- `marker|stop;` requests a stop. Wait for the marker to become idle after acknowledgement.
- `marker|reset;` requires an idle marker. Local mode blocks these marker commands. A rejected operation can return `NG;`.

## 4.2 Control mode viewing (ControlMode)

Send `controlmode;`. The direct response is `ControlMode|Local;` or `ControlMode|Remote;` without a preceding `OK;`.
  
## 4.3 Status view (Status)

Send `status;` to receive `Status|{State};`. The default state values in priority order are `Error`, `Busy`, `Ready` and `NotReady`.

## 4.4 Recipe Control (Recipe)

- To open a recipe in Remote mode while idle, send `recipe|ProductA.sirius3;` or `recipe|10;`. The editor checks the supplied file path, then a path relative to `SpiralLab.Sirius3.Config.RecipePath`. A numeric argument can resolve to `10/laser.sirius3` under that folder. The response is `OK;` or `NG;`.
- `recipe;` returns `OK;` followed by `Recipe|{FileName};`. The MQTT `Open` command accepts only a positive recipe number.

## 4.5 Offset control (offset)

- `offset|{Count}|{X1}|{Y1}|{Z1}|{Angle1}|...;` replaces the entire offset array. Supply a positive count and the same number of fields per offset. Each group starts with X, Y, Z and the Z rotation, followed by optional extension fields.
- A successful update returns `OK;` and replaces any previous `ExtensionData`. Include it again with the new offsets or send a subsequent `text` command. An invalid update returns `NG;`.
- `offset;` returns `OK;` followed by `Offset|{Count}|{X1}|{Y1}|{Z1}|{Angle1}|...;`. Use `text;` to read extension data.

## 4.6 Dynamic Text Data Control (Text)

For an entity using `TextConverters.Offset`, the current offset supplies either a single string or pairs of entity names and values. See [text conversion](TextConvert.md) for the mapping rules.

- `text|{Count}|{Name1}|{Value1}|...;` updates extension data without moving offsets. The positive count must equal the current offset count. Use an equal number of fields per offset. The editor splits fields into equal groups and stores each group in `ExtensionData`.
- For name-based conversion, use `Name|Value` pairs. A count mismatch or uneven grouping returns `NG;`. A successful update returns `OK;`.
- `text;` returns `OK;` followed by `Text|{Count}|{Text1}|...;`.

1. Set one offset with `offset|1|10|20|0|0;` and assign `text|1|EntityName|Hello;`.
2. For two offsets, send `offset|2|0|0|0|0|10|10|0|0;` followed by `text|2|EntityName|Text1|EntityName|Text2;`.
3. After the second example, `text;` returns `OK;` followed by `Text|2|EntityName|Text1|EntityName|Text2;`.

## 4.7 Select and Deselect Entities

- `select|2|Circle_1|Rect_1;` selects two named entities and returns `OK;` or `NG;`.
- `deselect;` clears the selection and returns `OK;`.
- `select;` returns `OK;` followed by `Select|{Count}|{Name1}|...;`.

## 4.8 Layer, Entity, EntityPen, and LayerPen Property Control

Use `layer`, `entity`, `entitypen` or `layerypen` as the first token. The 1.18.0 text parser uses the spelling `layerypen` for a layer pen. Property names are case-sensitive. Writes require Remote mode.

- Read `entity|Circle_1|Radius;` to receive `OK;` and then `Entity|Circle_1|Radius|{Value};`.
- To write a value, add it after the property name as in `entity|Circle_1|Radius|20.0;`. Check the `OK;` or `NG;` response.
- Send `entitypen|White|properties;` to list properties. The response begins with `OK;`, followed by newline-separated `{propertyName}|{currentValue};` entries.

## 4.9 Scanner field correction (Field correction)

Send `fieldcorrection|{Rows}|{Cols}|{Interval}|{ErrX1}|{ErrY1}|...;` in Remote mode with the marker idle. Use odd row and column counts of at least three and supply one X/Y error pair per point from the upper left, in row order. The command opens the [2D correction dialog](Correction2dUserManual.md). Wait for it to close before expecting `OK;` or `NG;`.


## 5. Common Responses

Command keywords are case-insensitive. Preserve the exact case of property names and the spelling of entity names. Parse complete frames using [the configured terminator](Sirius3UIConfigUserManual.md). Handle status notifications independently of command replies. Acknowledgement does not establish marking completion.


## 6. Developer Extension Guide

Call `IRemote.RegisterCommandHandler` to add a text command or override a built-in text command.

6.1 Command Handler Registration and Priority
- Registration method: `remote.RegisterCommandHandler("command_keyword", handler_delegate);`
- Matching ignores keyword case. A registered handler takes priority and must send its own reply. A `false` return reports failure without calling the built-in handler. Use `remote.UnregisterCommandHandler("recipe")` to restore built-in processing.
- Overrides also replace built-in checks. Validate parameters, mode and device state before any operation that changes a document or device.

6.2 Code Examples (C#)

The first handler validates `MyCmd|Param1|Param2;`. The second deliberately rejects both recipe lookup and changes. Register these handlers before starting the text endpoint.

```csharp
using UIConfig = SpiralLab.Sirius3.UI.Config;
using SpiralLab.Sirius3.Remote;

static void RegisterHandlers(IRemote remote)
{
    // Example 1
    remote.RegisterCommandHandler("MyCmd", async (r, tokens) =>
    {
        bool valid = tokens.Length == 3
            && !string.IsNullOrWhiteSpace(tokens[1])
            && !string.IsNullOrWhiteSpace(tokens[2]);
        string reply = valid ? UIConfig.RemoteOk : UIConfig.RemoteNG;
        return await r.Send(reply + UIConfig.RemoteTerminator);
    });

    // Example 2
    remote.RegisterCommandHandler("recipe", async (r, tokens) =>
    {
        return await r.Send(UIConfig.RemoteNG + UIConfig.RemoteTerminator);
    });
}
```

6.3 Built-in command examples

Use the built-in commands with no override installed. Try read-only queries first.

- Read the recipe with `recipe;` and the current selection with `select;`.
- Inspect a circle with `entity|Circle_1|properties;`.
- Set one offset and its extension data with `offset|1|0|0|0|0|Text_1|Value_1;`.
- Update that single offset’s data with `text|1|Text_1|NewValue;`.
- Select two entities with `select|2|Circle_1|Rect_1;` and clear the selection with `deselect;`.


## 7. MCP and asynchronous cleanup

The Remote license option also includes authenticated HTTP MCP for AI clients. MCP uses document/entity/device tools rather than the pipe-delimited commands in this manual; see [MCP](MCP.md).

`IRemote` and `IMCPServer` support `IAsyncDisposable`. Await `remote.DisposeAsync()` or `server.DisposeAsync()` before disposing their assigned marker/editor. If registered on a Sirius editor, use `await editor.DisposeDevices()` instead; it owns the ordered remote/MCP and device cleanup. Keep the UI thread/Dispatcher available until it finishes. See [WinForms](WinForms.md) and [WPF](WPF.md) for closing patterns.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
