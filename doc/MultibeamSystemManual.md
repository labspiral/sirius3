# SIRIUS3 Multi-Beam Laser Control System User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](MultibeamSystemManual.md) | [한국어](MultibeamSystemManual.koKR.md) | [All guides](README.md)

## 1. Shared-source operation

Two RTC controllers and scan heads share one laser. Each head controls an AOM and signals its token through digital output to the other controller’s input. Provide independent shutters, interlocks and emergency stops. Token logic coordinates normal processing only.

## 2. Before enabling the system

Verify the optical paths and beam dump, AOM enable polarity, analog channel, zero/first-order voltages and settling time. Check both controllers, the shared laser and the assigned documents. The pin test drives outputs. Run it only under approved commissioning conditions with emission inhibited.

## 3. Select and prepare a mode

| Mode | Requested state after successful preparation |
|---|---|
| None | Both AOMs at zero order, enable bits and tokens low. |
| Head1 / Head2 | Select the corresponding path and token. |
| Both | Start with both paths at zero order and give the initial token to the preferred head. The heads exchange permission during processing. |

Changing the mode or preferred head clears readiness. Prepare again and verify actual signals. **Reset reuses the current mode when the application calls `ResetMode`.** Never rely on Reset to block both paths.

## 4. Start, stop and recover

Confirm the displayed mode, preferred side and documents. Both mode requests jobs for two markers and coordinates their optical access. The preferred head receives initial priority. Completion order depends on each job.

If one head fails after launch, the other may remain active. Follow the machine stop procedure and check both heads. For a stalled handoff inspect the peer's Busy/Error, crossed token lines and bit assignments. For an unexpected beam path or suspected simultaneous emission use the machine emergency procedure. Resolve the fault before preparing again.

See [developer setup and demos](MultibeamDeveloperManual.md) for configuration, ownership, marker checks and task results.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
