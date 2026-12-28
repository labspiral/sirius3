# IRtcMultiBeam Developer Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](MultibeamDeveloperManual.md) | [한국어](MultibeamDeveloperManual.koKR.md) | [All guides](README.md)

## 1. Choose the editor layout

Two controllers share one laser source. An acousto-optic modulator (AOM) on each path and cross-connected digital token signals coordinate access. The editor layout and the optical sharing protocol are independent choices.

- [editor_multibeam](../demos/editor_multibeam/Form1.cs) has two editors, each with its own document and marker.
- [editor_multibeam2](../demos/editor_multibeam2/Form1.cs) uses one `SiriusMultiEditorControl`, a shared document and two marker slots.
- [editor_multiple2](../demos/editor_multiple2/Form1.cs) illustrates independent device sets.

## 2. Configuration and units

[multibeamhelper.cs](../demos/multibeamhelper.cs) reads [config_multibeam.ini](../demos/config_multibeam.ini). Pair 0 uses `MultiBeamIndex` 0 and 1. Verify that the license covers both RTC instances and the multi-beam option.

| Section or key | Meaning |
|---|---|
| `[RTC0]`, `[RTC1]` | Per-head controller, calibration and optical path settings. The demo supports `RtcVirtualMultiBeam`, `Rtc5MultiBeam`, `Rtc6MultiBeam` and `Rtc6EthernetMultiBeam`. |
| `TOKEN_BIT`, `AOM_BIT` | Distinct zero-based bit positions in 0–15 on each controller. The helper converts each to a mask using `1 << position` and rejects out-of-range values. |
| `AOM_CHANNEL` | Analog output channel. Reserve it separately from laser power control. |
| `AOM_0_ODR_V`, `AOM_1_ODR_V` | Calibrated voltages for zero and first diffraction order. |
| `AOM_HOLD_MSEC` | Settling time in milliseconds following a list AOM change. |
| `[LASER0]` | Shared source used by `CreateLaser(0, out laser)`. Check per-index power map and default power settings during device creation as well. |

## 3. Ownership

Check each factory and initialization result. Pass the same laser to both calls to `CreateDevices`. A failed call releases its newly created devices and leaves the supplied laser with its owner. If the first call fails before registration, release that laser. If the first head is registered, close through the editor cleanup path. Both forms arrange for the shared laser to be disposed once. Await `DisposeDevices()` before releasing documents.

## 4. Prepare the pair

1. Verify each marker's device binding with `Ready`. Under approved commissioning conditions use `RtcMultiBeamHelper.CheckPins(pairIndex)` to test the crossed token lines. This test **changes outputs**.
2. While both controllers are idle, check the return from `SetMode(pairIndex, mode, side)`. A successful change invalidates both readiness flags.
3. Check `ReadyMode(pairIndex)` and `IsReady(pairIndex)`. In Both mode, preparation selects zero order on both paths and assigns the initial token to the preferred side.

## 5. Start and completion

The forms capture mode, preferred side, markers and documents. After confirmation they recheck these targets and prepare every selected head. A missing or busy marker, active document simulation or failed regeneration/readiness check prevents the group start. The parameterless `Start()` requests Page1.

In Both mode the two tasks run concurrently. The forms await both and report failure if either fails. A failure after dispatch **does not automatically stop the other head**. Follow the machine's stop procedure and inspect both controllers before recovery.

## 6. Token handoff

During a handoff the current head closes its AOM and releases its token. The next head checks the peer's token input before asserting its own and reopening its path. `ListAOM` records the enable bit, analog voltage and settling wait. The helper can overlap part of the release delay with a jump. Keep the controller-specific sequence intact.

## 7. Stop and reset

Stop requests cancellation on the selected markers. If one marker is missing or fails, the other selected marker still receives its stop request. The Reset button resets selected markers. `RtcMultiBeamHelper.ResetMode` reapplies `ReadyMode` for the **current** mode and may assert outputs. Only a successful preparation of `None` requests zero order with both enable bits and tokens low. Verify actual outputs and [machine safety provisions](MultibeamSystemManual.md) independently.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
