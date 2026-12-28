# SCANLAB RTC5 Controller User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](Rtc5UserManual.md) | [한국어](Rtc5UserManual.koKR.md) | [All guides](README.md)

## 1. RTC5 and RTC5e

RTC5 supports 20-bit XY and 16-bit Z coordinates. Confirm the available features for the installed controller, firmware and license.

## 2. Capacity and timing

- A Sirius3 single list holds up to 2<sup>20</sup> commands. Include pen, laser, I/O, wait and end commands in the total. For larger jobs, use `ListBufferTypes.Auto` and monitor job completion separately from transmission.
- RTC5 supports four correction tables and up to four simultaneous measurement channels.
- Scanner setpoints use a 10 µs time base. Laser delay resolution is 0.5 µs.

## 3. Supported functions

RTC5 supports jump, mark, arc, raster, timed marking, classic MoF, variable jump/polygon delays, jump modes, Wobbel, automatic laser control (ALC), character sets, measurement, free variables and interrupts. Second-head and 3D functions depend on the installed options.

**Sky Writing modes 1–3** are available through `IRtcSkyWriting`. Mode 4 requires a compatible [RTC6](Rtc6UserManual.md) system. RTC5 does not implement `IRtcSCANAhead` or `IRtcMoFExtension`. The [measurement demo](MeasurementUserManual.md) uses all four channels on RTC5.

## 4. KFactor and correction

Multiply position in mm by `KFactor` in bits/mm to obtain controller coordinates in bits. KFactor sets the overall scale. The `.ct5` or compatible `.ctb` correction table compensates for position-dependent distortion.

## 5. Delays and advanced features

Match laser on/off, jump, mark and polygon delays to the scan head and laser. Configure Wobbel in the entity pen. Check the prerequisites and combination limits for Sky Writing and ALC, then validate one change at a time under the machine’s commissioning procedure.

## 6. Interfaces and ports

Verify voltage, polarity, grounding and cabling for the LASER, extension I/O, scan head and encoder ports. See the [serial](SerialCommUserManual.md) and [stepper](StepperMotorUserManual.md) guides for the RTC interfaces and their operating limits.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
