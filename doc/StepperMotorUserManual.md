# RTC Stepper Motor Control User Manual

> Sirius3 Core/UI 1.18.0 API reference

[English](StepperMotorUserManual.md) | [한국어](StepperMotorUserManual.koKR.md) | [All guides](README.md)

## 1. Axis setup

Use an RTC5 or RTC6 with a commissioned STEPPER port and a compatible external motor driver. Check `IRtcStepper` support before configuring the two axes. The [editor_steppermotor demo](../demos/editor_steppermotor/Form1.cs) uses two linear axes at 4,000 steps/mm. These values are examples.

| Axis setting | Linear axis | Rotary axis |
|---|---|---|
| `StepperScaleUnits` | `StepperUnits.MilliMeter` | `StepperUnits.Degree` |
| `StepperScaleFactors` | Steps per mm | Steps per full revolution (360°) |
| Position and tolerance | mm | degrees |
| Velocity | mm/s | degrees/s |

Check axis direction, gear ratio, microstepping, available travel, switch wiring and brake behavior before requesting motion.

## 2. Homing

Choose direction, first and second approach speeds, back-off distances and the coordinate assigned at the reference point. The first pass finds the switch. After backing away, a slower second pass refines the reference. `CtlStepperReferenceRun` returns `Task<bool>` and takes its timeout in seconds. The demo uses `SpiralLab.Sirius3.UI.Config.StepperReferenceRunTimeOut`.

Keep Move disabled while homing. Await the result and confirm a valid reference before requesting an absolute move. Treat failure, cancellation and timeout as an unconfirmed home. Use `OnStepperInitialized` for notifications and marshal UI changes to the form's thread.

In the [stepper demo](../demos/editor_steppermotor/Form1.cs), **Home** starts a reference run on axis 1. `OnStepperInitialized(false)` can also fire at the start of a run. The demo awaits the result of `CtlStepperReferenceRun` and enables **Move** only after successful homing on the same scanner.

**Move** requests an absolute position only after the velocity setting succeeds. The demo waits for `CtlStepperMoveWait` before accepting another move. Home the axis again after **Stop** or a failed operation. Closing the window waits for the operation to finish before releasing the devices. A close request does not stop the axis.

## 3. Movement and monitoring

Select an absolute coordinate or a relative displacement. Check `CtlStepperVelocity` before calling `CtlStepperMove`. Skip the move if speed setup fails. With a zero wait time the command returns immediately. Monitor Busy, initialization, limit state and reported position before advancing. The reported step position alone cannot detect lost motion.

The WinForms panel stores up to 20 named moves per axis and supports drag-and-drop ordering. Review restored settings after changing drivers or mechanics. Saved values do not establish a current reference. The demo's Prepare action adds move and wait entities before the sample geometry. Running that document can move real axes.

## 4. Stop and close

Use the axis Stop button or `CtlStepperMoveStop` with the intended `StepperCombinedAxes` selection. A marking-list abort alone cannot be relied upon to stop the stepper. Verify standstill before handling the mechanism. Close the application only after any pending homing request has settled and detach event handlers before releasing devices.

Provide independent travel limits and an emergency stop. Avoid abrupt speed changes and check driver ramp settings. Disabling a drive can remove holding torque. Secure vertical or gravity-loaded axes before changing the enable state.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
