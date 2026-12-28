# Laser Power Control & RTC Integration User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](LaserVirtualUserManual.md) | [한국어](LaserVirtualUserManual.koKR.md) | [All guides](README.md)

## 1. What LaserVirtual controls

`LaserVirtual` implements laser functions through the assigned scanner. **A virtual laser bound to a physical RTC can change real outputs.** For software-only testing verify that the scanner itself is virtual. `Initialize()` sets the adapter's state. It cannot check wiring, optical power or the laser's response.

## 2. Demo configuration

The [shared helper](../demos/helper.cs) reads [config.ini](../demos/config.ini). In `[LASER0]`, set `TYPE = Virtual` and verify the following keys before launching the editor.

| Key | Meaning |
|---|---|
| `MAXPOWER` | Rated maximum power in W. Use the correct positive rating for the source. |
| `DEFAULT_POWER` | Initial power request in W, applied through `CtlPower` during device creation. If omitted the helper uses 5% of the rated power. |
| `POWERCONTROL` | Method from the table below. |
| `POWERCONTROL_DELAY` | Settling delay in ms. |
| `POWERMAP_ENABLE`, `POWERMAP_FILE` | Optional [power map](PowermapUserManual.md). Verify calibration and category before relying on compensation. |

| Method | Range keys | Effect |
|---|---|---|
| `Analog1`, `Analog2` | `POWERCONTROL_VOLTAGE_MIN`, `POWERCONTROL_VOLTAGE_MAX` | Maps the request to the selected analog port in V. |
| `Frequency` | `POWERCONTROL_FREQUENCY_MIN`, `POWERCONTROL_FREQUENCY_MAX` | Changes frequency in Hz while retaining pulse width. |
| `DutyCycle` | `POWERCONTROL_DUTYCYCLE_MIN`, `POWERCONTROL_DUTYCYCLE_MAX` | Changes duty percentage by adjusting pulse width at the current frequency. |
| `DigitalBits8`, `DigitalBits16` | `POWERCONTROL_DO8_MIN` / `POWERCONTROL_DO8_MAX` or `POWERCONTROL_DO16_MIN` / `POWERCONTROL_DO16_MAX` | Maps the request to an 8-bit or 16-bit digital value. |
| `Unknown` | None | No power output method is selected. A successful call does not confirm emission. |

The adapter also supports `PowerControlMethods.Rs232` through a compatible `IRtcSerialComm` and `Rs232StringFormat`. Configure this path in application code. The shared demo switch above does not select it. Review [serial communication](SerialCommUserManual.md).

## 3. Immediate and list control

`CtlPower(targetWatt, category)` requests immediate control. `ListPower(targetWatt, category)` records a change in the active list. When a map and category are supplied, the adapter looks up compensated power. A failed lookup prevents the command. The adapter converts watts to a percentage of `MaxPowerWatt` and clamps that percentage to 0–100 before applying the selected range.

For supported list methods, the command is followed by a wait based on `PowerControlDelayTime`. Repeated requests for the same category with a power difference below 0.001 W can skip the command and its wait. Keep explicit process delays independent of repeated power calls. Check return values and stop building a failed list.

## 4. Before operation

Check port assignments and leave channels used by other devices, such as AOMs, free. Validate the power curve, settling time, standby and guide behavior on the installed system. See [custom laser integration](LaserUsermanual.md) for ownership and initialization.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
