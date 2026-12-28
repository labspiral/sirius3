# [User Manual] Processing Route Simulation

> Sirius3 Core/UI 1.18.0 API reference

[English](SimulationUserManual.md) | [한국어](SimulationUserManual.koKR.md) | [All guides](README.md)


## 1. Overview

Simulation visualizes the marking path and scanner motion in the OpenGL View without emitting real laser output.
Processing order, jump routes, processing speed sensation, etc. can be reviewed in advance.



## 2. Start and stop playback

Pass the editor's view, a nonempty `IEntity[]` and the assigned marker to `IDocument.ActSimulateStart`. The editor uses `document.Selected`. An API caller can supply another array. Playback visits entries in array order and skips entries that do not implement `IMarkerable`. Keep the document and targets unchanged during playback.

The returned `Task` covers playback. A second call while `IsSimulationWorking` is true changes the speed of the current run and returns without replacing the targets. The default is `Normal`.

## 3. Editor commands

Use F1 / Ctrl+F1 / Ctrl+Alt+F1 for Fast / Normal / Slow simulation, or the simulation
toolbar button and its speed modifiers. Escape stops the current simulation.
These defaults follow `UI.Config.KeyboardSimulationStart`. The viewport or tree
must own focus; text fields keep their normal editing commands.

Simulation is display-only. It is separate from Marker Preview and Marker Start,
which can move scanners or operate real hardware.

## 4. Check simulation status

`IsSimulationWorking` tracks playback. `OnSimulationStarted` and `OnSimulationEnded` can run on a worker thread. Dispatch UI updates to the owning window. The end event also runs after cancellation or path generation errors. Check the log if playback ends unexpectedly.

Screen-sized path markers, the beam and optional debris effects distinguish jumps from marking moves. Use `Slow` to inspect transitions. Playback speed does not predict job duration.

## 5. Public API example

Call `PlaySelectionAsync` from the start handler and `StopPlayback` from a separate stop handler. Awaiting the start task lets the UI accept a stop request.

```csharp
async Task PlaySelectionAsync()
{
    var targets = document.Selected;
    if (marker == null || marker.IsBusy || view == null ||
        document.IsSimulationWorking || targets == null || targets.Length == 0 ||
        !document.ActRegen())
        return;

    await document.ActSimulateStart(view, targets, marker,
        IDocument.SimulationSpeeds.Normal);
}

void StopPlayback() => document.ActSimulateStop();
```

## 6. Switching documents and closing the host

`ActSimulateStop()` returns `false` when there is no active run to cancel. A `true` result acknowledges a stop request. The worker may still be finishing, so await the original playback task before replacing the document or closing its view. `ActSimulateStop(false)` suppresses the final redraw during shutdown.

The document owns its virtual simulation devices. The host remains responsible for its assigned marker, view and document. See [document lifetime](DocumentUserManual.md).
