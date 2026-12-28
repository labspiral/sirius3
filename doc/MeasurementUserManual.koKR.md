# [사용자 메뉴얼] RTC 실시간 계측 및 데이터 분석 (Measurement & Plot)

> Sirius3 Core/UI 1.18.0 API 기준

[English](MeasurementUserManual.md) | [한국어](MeasurementUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 계측 채널 선택

작업 중 필요한 구간의 컨트롤러 신호를 기록합니다. `SampleX`, `SampleY`, `SampleZ`는 지령 위치입니다. 추종 오차를 확인하려면 지원되는 `StatusAX`, `StatusAY` 등의 피드백과 비교하십시오. `LaserOn`은 제어 신호입니다. 실제 광출력은 별도로 측정해야 합니다.

| 컨트롤러 | 동시 계측 채널 수 | Sky Writing |
|---|---:|---|
| [RTC4](Rtc4UserManual.koKR.md) | 2 | 미지원 |
| [RTC5](Rtc5UserManual.koKR.md) | 4 | 모드 1~3 |
| [RTC6](Rtc6UserManual.koKR.md) | 8 | 호환 소프트웨어와 펌웨어에서 모드 1~4 |

`MeasurementChannels`에는 보정 좌표, 속도, 엔코더 카운트, 아날로그·디지털 출력 등도 있습니다. 컨트롤러와 스캔헤드가 지원하는 신호를 확인하십시오. 계측 채널 수나 샘플링 주파수를 늘리면 한정된 버퍼에 저장할 수 있는 시간이 줄어듭니다.

## 2. 계측 기록

`IRtcMeasurement`를 사용할 때는 계측 대상 명령 앞에 `ListMeasurementBegin(frequency, channels)`를, 뒤에 `ListMeasurementEnd()`를 넣습니다. 주파수 단위는 Hz입니다. 샘플링 간격 10 µs는 100 kHz에 해당합니다. 각 반환값을 확인하고 작성에 실패한 리스트는 폐기하십시오. 실행이 성공적으로 끝난 뒤 결과를 읽습니다.

`MarkerRtc`를 사용할 때는 도형 앞뒤에 `EntityMeasurementBegin`과 `EntityMeasurementEnd`를 추가합니다. 마커가 계측 결과를 `SpiralLab.Sirius3.Config.MeasurementPath` 아래에 저장합니다. `IsMeasurementPlot`은 자동 그래프 표시를 제어합니다. 그래프 유형은 UI 설정의 `MeasurementPlotMode`에서 선택합니다. 그래프 표시 여부와 별도로 [마커 작업 결과](MarkerUserManual.koKR.md)를 확인하십시오.

## 3. 저장과 그래프 표시

`RtcMeasurementHelper.Save`는 시간과 채널 값을 텍스트 파일로 저장합니다. 기본값은 물리 단위로 환산한 값입니다. 원시 데이터가 필요하면 `isRawData: true`를 사용합니다. `TimeChart`는 시간에 따른 채널 값을 표시합니다. `PositionChart`는 XY 궤적을 그리며 `SampleX`, `SampleY`, `LaserOn` 세 채널이 모두 필요합니다. RTC4에서는 한 번에 이 조합을 기록할 수 없습니다.

```csharp
// rtcMeasurement is the initialized IRtcMeasurement used for the completed job.
bool ShowPositionPlot(IRtcMeasurement rtcMeasurement, string fileName)
{
    if (!RtcMeasurementHelper.Save(fileName, rtcMeasurement))
        return false;

    return RtcMeasurementHelper.Plot(fileName, PlotModes.PositionChart, "Laser path");
}
```

화면에 그래프를 직접 배치하는 경우 `RtcMeasurementHelper.TryCreatePlotModel(fileName, plotMode, title, out var model, out var error)`를 호출하고 실패 시 반환된 오류를 표시하십시오.

## 4. Sky Writing과 Wobbel 비교

[editor_measurement_skywriting_wobbel](../demos/editor_measurement_skywriting_wobbel/Form1.cs)은 `LaserOn`, `SampleX`, `SampleY`, `SampleZ`를 10 kHz로 기록합니다. 지원되는 버튼을 누르면 현재 도면을 사각형과 원으로 교체하고 펜을 설정한 뒤 현재 페이지의 가공을 요청합니다. 버튼을 누르기 전에 기존 작업을 저장하십시오.

데모는 스캐너 기능을 확인하며 RTC4에서는 8개 버튼 모두 실행을 거부합니다. 실장비에서 모드 4를 사용하려면 RTC6가 필요합니다. 가상 실행은 소프트웨어 흐름만 확인합니다. 문서 생성, 엔티티 추가, 펜 검색, 문서 재생성 또는 마커 준비가 실패하면 가공을 시작하지 않습니다. 로그에서 원인을 확인하고 해결한 뒤 다시 시도하십시오.
