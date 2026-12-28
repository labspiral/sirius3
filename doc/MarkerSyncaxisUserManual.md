# SyncAXIS Integrated Marker Control User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](MarkerSyncaxisUserManual.md) | [한국어](MarkerSyncaxisUserManual.koKR.md) | [All guides](README.md)


## 1. Overview

This guide explains how to use Sirius3 `MarkerSyncAxis` and `MarkerSyncAxisControl` with SCANLAB syncAXIS hardware for coordinated scan-head and motion-stage processing. syncAXIS combines the scanner and stage into one coordinated motion system for large-area or continuous-transport processing.

## 2. Operation status

Check `Rtc6SyncAxis.OpStatus` alongside Ready, Busy and Error. Unknown calls for initialization and connection checks. Stop and Warning require diagnosis. Green still requires verification of limits, calibration and interlocks.

## 3. Targets and order

**All** and **Selected** apply to the requested page. **LayerFirst** processes layers at each offset. **OffsetFirst** processes each layer across the offsets. The layer's motion type determines scanner and stage participation.

## 4. Run and stop

Confirm mode and target after any dialog. Check `Ready(document)` and await `Start(page)`. A rejected start may return before any completion event. To cancel, await `Stop()`, check controller status and inspect the axes. Resolve the cause and confirm the system is idle before resetting. Check the result of `Reset()`.

## 5. Preview and simulation

The built-in `MarkerSyncAxis.Preview()` uses scanner-only guide motion for selected bounds. It cannot validate stage travel or collisions. Use syncAXIS simulation to review position, velocity and limit checks for the full trajectory.

## 6. Setup

Use the x64 [editor_syncaxis](../demos/editor_syncaxis/Form1.cs) with the correct `config_syncaxis.ini` and equipment-specific XML. Verify the USB dongle, license and paths. Initialize in simulation mode before attempting a hardware connection.

## 7. Hardware prerequisites

Verify the RTC6, syncAXIS software, scan head, stage controller, motion settings and correction tables as a coordinated system. Consult [syncAXIS setup](Rtc6SyncaxisUserManual.md) before switching modes.

## 8. Marker selection

`MarkerFactory.CreateSyncAxis(index)` creates a syncAXIS marker. `CreateAuto(rtc)` selects it for `IRtcSyncAxis`. The [editor_marker](../demos/editor_marker/Form1.cs) demo uses `MyMarkerSyncAxis` on syncAXIS. Initialize the custom marker and register it with the editor's scanner and laser. See the [marker example](MarkerUserManual.md) and [offsets](OffsetUserManual.md).

## 9. Errors, elapsed time and setup execution

The lower **Errors** link in WinForms `MarkerSyncAxisControl` opens the assigned syncAXIS scanner's internal error queue, matching the ScannerControl setup page. Read it together with `Rtc6SyncAxis.OpStatus` and Ready/Busy/Error. Green operation status is not proof of calibration quality or machine safety. After a planning error, inspect the queue and correct the configuration or pattern before resetting the idle marker; use Stop while a job is active.

The setup page's elapsed-time display follows the marker operation. Its per-step Run uses the current mode and automatically opens Viewer only after a successful simulation has completed and output is available. This is separate from the regular marker panel's Measurement Plot option. A stopped or failed setup run does not launch Viewer. See the [six setup steps and repetition workflow](Rtc6SyncaxisUserManual.md#syncaxis-setup).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
