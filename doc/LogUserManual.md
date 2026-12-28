# System Log Monitoring & Logger Events User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](LogUserManual.md) | [한국어](LogUserManual.koKR.md) | [All guides](README.md)


## 1. Overview

WinForms and WPF `LogControl` display messages delivered through `SpiralLab.Sirius3.Config.OnLogged`. The controls filter the displayed rows independently of file logging.

## 2. Reading and filtering messages

- The grid shows local time (`HH:mm:ss.fff`), severity and message.
- Information, Warning, Error and Critical are selected initially. Enable Debug or Trace when diagnosing a problem.
- Enter at least two characters to filter message text. The search ignores case and combines with the selected levels.
- Clear Search removes the text filter. Clear removes the displayed and pending messages and leaves files on disk.
- Open Folder opens `Config.LogPath`. Use Ctrl+C to copy selected rows as tab-separated text.

## 3. Logger Event Architecture

`Config.OnLogged` uses `Action<Microsoft.Extensions.Logging.LogLevel, string>`. An event can arrive on a worker thread. Keep handlers brief and post UI updates through WinForms `BeginInvoke` or the WPF Dispatcher. Both controls refresh pending messages on a 100 ms timer while active.

WinForms subscribes on load. WPF subscribes when the runtime control is created. `Unloaded` pauses the WPF refresh timer. Dispose a standalone control on final close to detach the event handler. Remove any host subscriptions with `-=` as well. See the [Core configuration example](Sirius3ConfigUserManual.md).

## 4. Severity and display

WinForms shows Trace and Debug in gray, Information in the default style, Warning on yellow, and Error and Critical in white on maroon. In either framework, use the level column to identify severity. For an initialization failure, preserve the preceding warnings and information together with the error.

## 5. Configuration

| Core setting | Default | Effect |
|---|---|---|
| `Config.MaxLogItems` | 10,000 | Row limit for the log display. Use a positive value. |
| `Config.LogPath` | `siriuslogs` below the application directory | File log location |
| `Config.IsLogEnable` | `true` | Enables Sirius3 logging and log event delivery |
| `Core.Initialize(minLogLevel: "Debug", maxLogArchiveDays: 90)` | Debug, 90 days | Sets the log threshold and archive retention at startup |

## 6. Troubleshooting

If messages are missing, clear the search, select the relevant levels and check the application’s log threshold. Keep repeated per-point or per-frame logging out of normal operation. For host startup and cleanup see [WinForms](WinForms.md) and [WPF](WPF.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
