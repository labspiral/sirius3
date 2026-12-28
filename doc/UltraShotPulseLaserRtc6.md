# ULTRA SHORT PULSE LASER with PULSE PICKING AND SYNCHRONIZATION

> Sirius3 Core/UI 1.18.0 API reference

[English](UltraShotPulseLaserRtc6.md) | [한국어](UltraShotPulseLaserRtc6.koKR.md) | [All guides](README.md)

## 1. Choose one timing mode

**RTC6 Pulse Picking and LASER1 Pulse Synchronization cannot be combined.** Select the method supported by the laser source before configuring signals. Check the installed RTC6 manual and firmware. The references below use the RTC6 Manual, revision 1.1.5, sections 7.4.8 and 7.4.11.

| Requirement | Mode | Signal path |
|---|---|---|
| Output every Nth LASER1 pulse on LASER2 | Pulse Picking | RTC6 generates the LASER1 and LASER2 outputs. |
| Align LASER1 to an external laser clock | Pulse Synchronization | The laser supplies the clock to DIGITAL IN1 on the RTC6 LASER connector. |

Verify the source's input specification, voltage levels, ground, polarity, interlocks and standby behavior with emission inhibited. A diagram of signal functions cannot determine the wiring for a particular laser.

## 2. Pulse Picking

During laser-active operation LASERON is active and LASER1 supplies the modulation pulses. `CtlPulsePickingMode(no)` accepts 0–63. For 1–63, LASER2 outputs every Nth LASER1 pulse. With 0, LASER2 follows LASERON. To leave pulse-picking mode, explicitly restore the required standard mode with `CtlLaserMode`.

By default, picked pulses use the LASER1 pulse width. `CtlPulsePickingConstantLength(true, pulseWidth)` specifies a separate LASER2 width in µs. The controller encodes 0–65,535 ticks at 1/64 µs per tick. Check both the representable range and laser requirements. The example uses 0.5 µs (500 ns) and issues configuration commands only.

```csharp
using SpiralLab.Sirius3.Scanner.Rtc;

// The caller supplies an initialized, idle RTC6 with pulse synchronization disabled.
bool ConfigurePicking(Rtc6 rtc, uint divider)
{
    if (rtc == null || rtc.IsBusy || divider < 1 || divider > 63)
        return false;

    if (!rtc.CtlPulsePickingMode(divider))
        return false;

    return rtc.CtlPulsePickingConstantLength(true, 0.5);
}
```

A failed step may leave earlier settings in effect. Inhibit emission, inspect status and restore the approved configuration before proceeding. Q-switch delay applies in this mode. A First Pulse Killer signal is unavailable. During standby the two outputs carry in-phase standby pulses without picking. Review `CtlStandBy` settings independently.

## 3. External LASER1 synchronization

Use `CtlLASER1Synchronization(enable, delayTime)` only with a compatible laser mode. It affects LASER1 alone. Pulse Picking, CO₂ mode and laser modes 4 and 6 are incompatible. Avoid simultaneous clock-cycle synchronization. Check the external TTL signal and the edge selected by `Rtc6LaserControlSignal.Bit.ExtSignalPulseRisingEdge`.

The delay is in µs. Keep it nonnegative and below the programmed pulse period to avoid losing subsequent pulses. Recheck the limit whenever frequency changes. See [editor_points_sync_pulses_count](../demos/editor_points_sync_pulses_count/Form1.cs) for the separate RTC6 synchronization branch. Verify the effective `EntityPen.PixelPulses` value for the intended operation. `IsPixelPulsesExit` controls when the wait ends and does not assign a pulse count.

## 4. Verification

Review actual output signals, the controller’s error state, the selected input edge and the operating mode before authorizing a job. Check every command result. For background see the [RTC6 controller guide](Rtc6UserManual.md).

---
2026 Copyright (c) SpiralLAB. All rights reserved.
