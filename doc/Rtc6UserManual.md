# SCANLAB RTC6 Controller User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](Rtc6UserManual.md) | [한국어](Rtc6UserManual.koKR.md) | [All guides](README.md)

## 1. RTC6 Role

RTC6 converts geometry and process parameters prepared in Windows into deterministic scanner, laser, and I/O commands that run independently of normal Windows scheduling. Sirius3 uses RTC6/RTC6e as its primary controller generation.

Successful list submission means that RTC accepted the command and started execution. Confirm actual completion with `Ready`, `Busy`, and `Error` state, job status, and device logs.

The Sirius3 1.16.0 Dependencies package includes runtime files from SCANLAB RTC6 Software Package 1.25.1. DLL availability does not establish controller firmware, installed options or license compatibility. Check the actual loaded DLL and controller state in initialization logs.

## 2. Coordinates and KFactor

- RTC6 represents the scan field in high-resolution controller-bit coordinates.
- The unit of `KFactor` is **bits/mm**.
- The conversion is **Controller position (bits) = user position (mm) × KFactor (bits/mm)**.
- For example, if the KFactor is 10,000 bits/mm, 12.5 mm will be converted to 125,000 bits before the field correction.
- `2<sup>20</sup> ÷ FOV` is only a scale illustration. The actual value must match the RTC generation, coordinate range, correction file, optical field, and axis direction.

KFactor sets the overall scan-field scale. Barrel, pincushion, trapezoidal, and local optical distortions are corrected separately with 2D or 3D correction data.

## 3. Jump, Mark and Microstep

- `Jump`: Move to the next start point with the laser gate inactive.
- `Mark`: Move along a straight segment with `LASERON` active.
- `Arc`: Mark an arc defined by the current position, center, and angle.

RTC6 divides Jump, Mark, and Arc motion into **position setpoints at 10 µs intervals (Microsteps)** and sends them to the scan head. At a commanded speed `v`, the distance between setpoints is `Δs = v × 10 µs`. Microstep is the RTC motion time unit; it is distinct from the Sirius3 `MicroVector` raster mode and from laser pulse width.

## 4. List Buffer

The RTC6 Single List capacity used by Sirius3 is **2<sup>23</sup> commands**. Geometry, pen, delay, laser, I/O, measurement, and termination commands share this capacity, so retain adequate headroom.

- `Single`: Create and run one limited RTC list.
- `Auto`: Sirius3 splits a long logical job across native lists, fills the buffers, and executes them in sequence.
- `Ctl*`: An immediate command that changes RTC control state.
- `List*`: A buffered command recorded between `ListBegin` and `ListEnd` and executed in order by RTC.

## 5. Laser and Scanner Delays

Scanner mirrors and laser sources do not respond instantaneously to commands. Laser delays align actual emission start and end with scanner position; scanner delays give the mirrors time to reach the commanded position and velocity.

1. Prepare a straight-line and corner test pattern at low output in a controlled area.
2. Tune Laser On/Off Delay so line starts and ends are neither clipped nor overexposed.
3. Tune Jump Delay to the lowest value that avoids an unstable start after a Jump.
4. Tune Mark Delay and Polygon Delay to reduce excess energy at line ends and corners between consecutive Mark segments.
5. Change one parameter at a time and inspect repeated marks under magnification or with measurement equipment.

RTC6's laser delay resolution is 1/64 μs and the scanner's move setup is 10 μs interval. Do not confuse the input unit with the actual application resolution.

## 6. Variable Polygon Delay

Variable Polygon Delay adjusts delay according to the angle between consecutive mark segments in one polyline. The normal delay increases exposure at the corner. `EdgeLevel` can end the current polyline and turn the laser off near a reversal. Verify corner geometry and heat accumulation on a controlled test pattern.

## 7. Sky Writing and SCANAhead

Sky Writing adds laser-off run-in and run-out motion so the marked segment can be traversed at the target speed. Configure it in `EntityLayerPen`. Modes 1 and 2 handle vector entry and exit. Mode 3 uses an angular limit. Mode 4 allows supported short list commands to preserve the motion sequence. Mode 4 requires compatible RTC6 software and firmware. The RTC6 Manual revision 1.1.5 specifies DLL 646 and OUT 649 as prerequisites. RTC5 supports modes 1–3. RTC4 has no Sky Writing.

SCANAhead predicts the path for compatible RTC6 and excelliSCAN systems. In Develop mode preview time is converted to 10 µs ticks. Load mode uses controller parameters and ignores entered Preview Time, Vmax and Amax. Verify the SDK, firmware, head and correction data before selecting a mode.

## 8. Wobbel

Set `WobbelShape`, `WobbelFrequency`, `WobbelParallel` and `WobbelPerpendicular` in `EntityPen`. For an ellipse, equal amplitudes give a circle and zero parallel amplitude produces transverse oscillation. Check combination limits with Sky Writing, pixel output and raster operation. The [measurement demo](MeasurementUserManual.md) compares ellipses, two figure-eight directions and Sky Writing using four channels.

## 9. LASER port signals

Laser mode and polarity determine the functions of LASERON, LASER1 and LASER2. For external synchronization check the laser's SYNC OUT against DIGITAL IN1 on the LASER connector, including voltage, polarity, ground and input edge. **Pulse Picking and LASER1 Pulse Synchronization are incompatible.** See the [separate timing modes](UltraShotPulseLaserRtc6.md) before changing settings.

## 10. Field correction and status

Set the overall scale with KFactor, then compensate for lens and scan-head distortion with validated 2D or 3D correction files. At initialization verify the active table, laser mode, scanner readiness, error codes and analog/digital I/O. Await the [marker operation](MarkerUserManual.md) to determine the job outcome.

## 11. RTC6 Ethernet watchdog and waveform telemetry

After initializing `Rtc6Ethernet`, use its `IRtcWatchdog` capability to configure the board watchdog. `CtlWatchdog(timeoutMs, feedIntervalMs)` uses a 100 ms feed interval by default; a nonzero timeout must be at least three times the positive feed interval. A missed feed stops list execution and switches off the laser. Read `CtlWatchdogTriggered` before disabling the watchdog, since a zero timeout clears the triggered state.

Ethernet link-loss response is separate. `IRtcWatchdog.ConnectionLossBehavior` defaults to `Disable` after loading the board program; apply a selected response with `CtlConnectionLossBehavior` and check the return value. The options are `SuppressSignals`, `SwitchOffSignals`, `SimulateExtStop` and `Disable`. Choose the response for the actual equipment and controller configuration.

`IRtcStreamParser` configures asynchronous waveform telemetry after board initialization. `StreamParserWaveFormBufferSize` defaults to 8192 bytes and accepts 256, 512, 1024, 2048, 4096, 8192, 16384 or 32768. Apply it with `CtlStreamParserWaveFormStreaming`; switching streaming off disconnects the StreamParser client. List-dependent recording defaults to true and is selected for later measurement lists with `CtlStreamParserByListDependent`. Telemetry is unsuitable for an interlock or time-critical laser shutdown. `CtlGetTemperature(out double celsius)` reads RTC6 board temperature in °C.

### Configure and observe the watchdog

Apply both timing values with the result-returning capability method after the host initializes its RTC6 Ethernet scanner. For example, 900 ms timeout and 100 ms feed interval satisfy the required ratio:

```csharp
using System;
using SpiralLab.Sirius3.Scanner.Rtc;

// rtc is an initialized Rtc6Ethernet owned by the host.
IRtcWatchdog watchdog = rtc;
if (!watchdog.CtlWatchdog(900, 100))
    throw new InvalidOperationException("Watchdog configuration failed.");
if (!watchdog.CtlWatchdogTriggered(out bool triggered))
    throw new InvalidOperationException("Watchdog state could not be read.");
```

Inspect `IsWatchdogTriggered` and the logs during normal monitoring, and query the board result with `CtlWatchdogTriggered`. A triggered watchdog must be inspected before disabling it, since disabling clears the latched indication. Configure link-loss behavior separately; neither StreamParser telemetry nor a UI polling loop replaces the board watchdog or an independent interlock. A registered-device [MCP client](MCP.md) can inspect these capabilities and request explicitly approved changes through the same interface.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
