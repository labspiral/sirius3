# RTC real-time measurement and data analysis (Measurement & Plot)

> Sirius3 Core/UI 1.18.0 API reference

[English](MeasurementUserManual.md) | [한국어](MeasurementUserManual.koKR.md) | [All guides](README.md)

## 1. Choose the channels

Record controller signals during a defined part of a job. `SampleX`, `SampleY` and `SampleZ` are commanded positions. Compare them with available feedback such as `StatusAX` and `StatusAY` when checking following error. `LaserOn` represents a control signal. Optical power requires independent measurement.

| Controller | Simultaneous channels | Sky Writing |
|---|---:|---|
| [RTC4](Rtc4UserManual.md) | 2 | Unsupported |
| [RTC5](Rtc5UserManual.md) | 4 | Modes 1–3 |
| [RTC6](Rtc6UserManual.md) | 8 | Modes 1–4 with compatible software and firmware |

Other `MeasurementChannels` include corrected positions, speed, encoder counts and analog or digital outputs. Check the specific controller and scan head for supported signals. Sampling more channels or increasing the sampling frequency reduces the recording time available in a finite buffer.

## 2. Record a measurement

With `IRtcMeasurement`, add `ListMeasurementBegin(frequency, channels)` before the commands of interest and `ListMeasurementEnd()` after them. Frequency is in Hz. A 10 µs interval corresponds to 100 kHz. Check every return value and discard an incomplete list. Wait for successful execution before reading the results.

With `MarkerRtc`, insert `EntityMeasurementBegin` and `EntityMeasurementEnd` around the geometry. The marker saves completed measurements under `SpiralLab.Sirius3.Config.MeasurementPath`. `IsMeasurementPlot` controls automatic plotting. Set the UI configuration's `MeasurementPlotMode` to choose the chart. Check the [marker task result](MarkerUserManual.md) separately from the availability of a plot.

## 3. Save and plot

`RtcMeasurementHelper.Save` writes time and channel values to a text file. The default converts samples to engineering units. Set `isRawData: true` to retain raw values. `TimeChart` plots selected channels against time. `PositionChart` plots X against Y and requires all three headers `SampleX`, `SampleY` and `LaserOn`. RTC4 cannot record that combination in a single capture.

```csharp
// rtcMeasurement is the initialized IRtcMeasurement used for the completed job.
bool ShowPositionPlot(IRtcMeasurement rtcMeasurement, string fileName)
{
    if (!RtcMeasurementHelper.Save(fileName, rtcMeasurement))
        return false;

    return RtcMeasurementHelper.Plot(fileName, PlotModes.PositionChart, "Laser path");
}
```

For an embedded view, call `RtcMeasurementHelper.TryCreatePlotModel(fileName, plotMode, title, out var model, out var error)`. Report the returned error when it fails.

## 4. Compare Sky Writing and Wobbel

[editor_measurement_skywriting_wobbel](../demos/editor_measurement_skywriting_wobbel/Form1.cs) records `LaserOn`, `SampleX`, `SampleY` and `SampleZ` at 10 kHz. Each supported button replaces the current drawing with a rectangle and a circle, configures the pens and requests marking on the current page. Save your work before choosing a button.

The demo checks scanner capabilities and rejects RTC4 for all eight buttons. For physical controllers, Mode 4 requires RTC6. Virtual operation tests software flow only. If creating the document, adding an entity, finding a pen, regenerating the document or preparing the marker fails, the demo skips marking. Inspect the log and correct the cause before retrying.
