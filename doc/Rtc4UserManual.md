# SCANLAB RTC4 Controller User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](Rtc4UserManual.md) | [한국어](Rtc4UserManual.koKR.md) | [All guides](README.md)

## 1. RTC4 and RTC4e

RTC4 uses 16-bit XY/Z coordinates. Check the installed board, firmware and options before selecting a feature. Commands with similar names on later cards can have different units or prerequisites.

## 2. Capacity and timing

- Sirius3 single list capacity is 8,000 commands. Allow space for laser, delay, I/O and end commands as well as moves. Use `ListBufferTypes.Auto` for larger jobs.
- The controller supports two correction tables, up to two simultaneous measurement channels and a 10 µs scanner time base.

## 3. Supported functions

RTC4 supports jump, mark, arc, raster, timed marking, classic MoF, variable jump/polygon delays, elliptical Wobbel, measurement, conditional I/O and interrupts. Check the installed options for a second head and 3D operation.

**RTC4 does not support Sky Writing.** The Sirius3 RTC4 driver also lacks `IRtcAutoLaserControl`, `IRtcSerialComm`, `IRtcStepper` and `IRtcSCANAhead`. The [measurement demo](MeasurementUserManual.md) requires four channels. Its buttons reject RTC4 before changing the document, even with Sky Writing off.

## 4. KFactor and correction

Multiply the position in mm by `KFactor` in bits/mm to get controller coordinates in bits. KFactor sets the overall scale. The `.ctb` correction table compensates for position-dependent lens and scanner distortion.

## 5. Laser port

The laser mode and board settings determine the function and polarity of `LASER1`, `LASER2` and `LASERON`. Verify pin assignments, wiring and voltage levels against the applicable RTC4 hardware manual and check signals with an oscilloscope before enabling emission.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
