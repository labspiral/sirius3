# RTC Laser Marker Control User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](MarkerUserManual.md) | [한국어](MarkerUserManual.koKR.md) | [전체 안내서](README.koKR.md)


## 1. 개요 (Overview)

본 매뉴얼은 SCANLAB RTC 제어기를 사용하여 레이저 가공(마킹)을 수행하는 Sirius3 MarkerRtc 및 MarkerRtcControl의 사용 방법을 설명합니다. 이 시스템은 도면에 배치된 엔티티(도형)들을 실제 가공 리스트로 변환하여 RTC 카드로 전송하고 실행하는 역할을 합니다.

## 2. 가공 대상

**All**은 요청한 페이지의 가공 가능한 엔티티를 처리하고 **Selected**는 선택한 엔티티만 처리합니다.

## 3. 가공 순서

- **LayerFirst**는 한 오프셋 위치에서 모든 레이어를 처리한 후 다음 위치로 이동합니다.
- **OffsetFirst**는 한 레이어를 모든 오프셋 위치에서 처리한 후 다음 레이어로 넘어갑니다.

## 4. 장비 점검

설치한 스캔헤드가 지원하는 온도, 전원과 위치 응답 검사를 활성화합니다. 광로, 방호 장치와 인터록은 별도로 확인하십시오.

## 5. 가공 시작

스캐너, 레이저와 마커를 초기화하고 편집기에 등록한 동일한 장치로 `Ready(document, view, scanner, laser, powerMeter)`의 결과를 확인합니다. 단축형 `Ready(document)`는 기존 장치 연결을 사용해 문서를 준비합니다. 마커가 사용 중이거나 문서 재생성에 실패하면 준비가 거부될 수 있습니다. 다음 예제는 장치 연결과 작업자 승인이 끝난 경우에 사용하십시오.

```csharp
using SpiralLab.Sirius3.Document;
using SpiralLab.Sirius3.Marker;
using System.Threading.Tasks;

async Task<bool> MarkPageAsync(IMarker marker, IDocument document, DocumentPages page)
{
    if (marker == null || document == null || marker.IsBusy || document.IsSimulationWorking)
        return false;
    if (!marker.Ready(document) || !object.ReferenceEquals(marker.Document, document)
        || !document.IsReady || document.IsSimulationWorking || !marker.IsReady
        || marker.IsBusy || marker.IsError)
        return false;

    return await marker.Start(page);
}
```

`Start()`의 기본 페이지는 `DocumentPages.Page1`입니다. 현재 페이지를 가공하려면 `document.Page`를 명시적으로 전달합니다. 확인 대화상자를 닫은 후 대상을 다시 확인하십시오. 호출부에서 예외를 처리하고 작업을 기다리는 동안 중지 기능을 사용할 수 있도록 합니다.

## 6. 버퍼와 계측

모든 명령이 버퍼에 들어갈 때만 `Single`을 사용합니다. `Auto`는 명령을 나누어 전송할 수 있습니다. 그래프가 필요하면 가공할 도형 앞뒤에 계측 엔티티를 배치하고 `IsMeasurementPlot`을 활성화합니다. [계측 안내서](MeasurementUserManual.koKR.md)를 참조하십시오.

## 7. 상태와 완료 판단

`IsReady`, `IsBusy`, `IsError`는 현재 상태를 나타냅니다. `Start(page)`를 기다린 후 반환된 성공 여부를 확인하십시오. 시작이 거부되면 `OnStarted`와 `OnEnded`가 발생하지 않고 `false`가 반환될 수 있습니다. 화면 변경은 UI 스레드에서 수행하고 임시 이벤트 구독은 `finally`에서 해제합니다.

## 8. 중지, 리셋과 미리보기

취소할 때는 `marker.Stop()`을 기다립니다. 실패하거나 제한 시간을 넘기면 스캐너와 레이저 상태를 점검하십시오. 중지 후 원점 복귀는 보장되지 않으므로 재개 전에 실제 위치를 확인합니다. 문제를 해결하고 리셋이 필요한 경우 같은 마커가 대기 상태인지 확인한 뒤 `Reset()`을 호출하고 결과를 확인합니다. 가이드 미리보기로 선택 영역의 경계를 확인하고 장비 이동 범위는 별도로 점검하십시오.

## 9. 스크립트 (Script)

- ScriptingInstance: 'ScriptFactory.Create' 를 이용해 외부 스크립트 객체를 생성하여 지정가능합니다.
- 텍스트 및 바코드 개체들에 대해 TextConverters.SimpleScript 를 사용할 경우 이 스크립트를 이용해 문자열 변환이 자동 지원됩니다.
- 편집기(EditorControl) 에서 단축키(F2)를 통해 ScriptingInstance 의 속성값 확인 및 편집이 가능합니다.

## 10. MarkerFactory와 구현 선택

`MarkerFactory`는 인스턴스를 생성합니다. 장치 초기화, Scanner 소유권 인수나 가공 시작은 수행하지 않습니다. 초기화한 Scanner에 맞는 Marker를 선택하고 Editor의 `RegisterDevices`·Marker `Ready` 흐름에서 같은 Document/View/Scanner/Laser/PowerMeter를 연결합니다.

| 팩토리 / 인스턴스 | 가공 구조 | 용도와 차이 |
|---|---|---|
| CreateVirtual → MarkerVirtual | 물리 RTC 실행 없는 소프트웨어 처리 | 장치 없는 순회·호스트 개발용이며 하드웨어 타이밍 검증은 아닙니다. |
| CreateRtc → MarkerRtc | 레이어·Offset 경계에서 RTC 목록 시작·종료·실행 | 일반 RTC4/5/6 흐름이며 레이어별 ALC 처리를 제공합니다. |
| CreateRtcFast → MarkerRtcFast | 레이어마다 ListBegin·ListEnd를 호출하지 않고 하나의 연속된 논리 목록으로 처리 | 제출 비용을 줄이며 MoF처럼 EntityLayer 하나를 사용하는 작업에 적합합니다. Auto 버퍼는 실제 전송을 나눌 수 있습니다. 레이어별 ALC 설정은 제공하지 않습니다. |
| CreateSyncAxis → MarkerSyncAxis | IRtcSyncAxis의 레이어 Motion Type별 Job과 Laser 목록 결합 | Scanner·Stage 동기 가공용이며 호환 컨트롤러·Job 설정이 필요합니다. |
| CreateAuto(IRtc) | IRtcSyncAxis → SyncAxis, RtcVirtual → Virtual, 그 밖에는 Rtc | RtcFast를 자동 선택하지 않습니다. |

```csharp
using SpiralLab.Sirius3.Marker;

// 생성만 수행합니다. 시작 전에 초기화한 장치를 연결합니다.
IMarker marker = MarkerFactory.CreateRtc(0);
IMarker fastMarker = MarkerFactory.CreateRtcFast(0);
IMarker syncMarker = MarkerFactory.CreateSyncAxis(0);
```

Fast는 제출 방식의 차이이며 물리 스캔이 반드시 빨라진다는 보장은 아닙니다. 구현을 바꿀 때 필요한 레이어별 설정과 컨트롤러 capability를 확인합니다. 일반 RTC Marker를 syncAXIS Job Marker 대신 사용하지 않습니다. 팩토리 선택만으로 Scanner·Stage·Laser 운전 준비가 끝나지는 않습니다.

새 마커는 등록 전에 `Initialize()`의 결과를 확인하십시오. 사용자 마커로 교체할 때는 사용하지 않는 팩토리 인스턴스를 해제합니다. 등록 후에는 편집기의 `DisposeDevices()` 완료를 기다린 뒤 문서를 해제하고 Core를 정리합니다.

## 11. 공개 Marker 소스

공개 [editor_marker](../demos/editor_marker/editor_marker.csproj)는 [Form1.cs](../demos/editor_marker/Form1.cs)와 MyMarkerRtc, MyMarkerRtcFast, MyMarkerSyncAxis 사용자 구현 소스를 제공합니다. Demos 네임스페이스의 NuGet 소비 프로젝트입니다. 호스트는 일반 RTC에 MyMarkerRtc, syncAXIS에 MyMarkerSyncAxis, RtcVirtual에 내장 Virtual Marker를 선택합니다. MyMarkerRtcFast 소스도 제공하지만 기본 선택은 아닙니다.

이 소스로 순회, 목록·Job 경계와 Hook을 확인합니다. 수정할 때 초기화, capability 검사, 실패·중단 처리와 장치 소유권을 유지합니다. 복사한 구현은 설치 SDK와 현재 라이브러리 버전에 맞춰 검토합니다.

## 12. Offset 위치와 위치별 데이터

`Offsets`는 Translate.X/Y/Z(mm), AngleZ(도, 양수는 반시계 방향), Scale로 위치를 지정합니다. ExtensionData는 위치별 문자열 정보이며 좌표를 바꾸지 않습니다. Z는 좌표 이동량이며 자동 Stage 이동 요청이 아닙니다. 대기 상태에서 Offset을 준비하고 개체 배치 변환을 중복 적용하지 않습니다.

`TextConverters.Offset`에서 일반 ExtensionData 문자열은 모든 변환 개체에 같은 값을 제공합니다. `MyBarcode|A|MyText|B`는 개체 Name별 값을 지정하고 구분자를 포함한 값은 JSON으로 표현할 수 있습니다. 구분자 이름은 대소문자를 무시하며 JSON 키는 구분합니다. 구분자 방식의 반복 이름은 마지막 쌍을 사용합니다. 파싱·좌표 예제와 변환 순서는 [Offset](OffsetUserManual.koKR.md)을 참고합니다.

관련 문서: [syncAXIS](MarkerSyncaxisUserManual.koKR.md), [Laser 확장](LaserUsermanual.koKR.md), [디지털 I/O](DigitalIOUserManual.koKR.md).

## 13. 위치별 처리 콜백

`OnBeforeOffset`과 `OnAfterOffset`은 현재 인덱스·Offset을 전달하고 bool로 처리 계속 여부를 받습니다. 위치별 가공 조건이나 모니터링에 사용하며 UI 전달과 최종 상태 복원은 호스트에서 처리합니다. 호출 시점은 마커의 버퍼 구성과 LayerFirst·OffsetFirst 절차에 따라 달라지고 After가 실제 가공 완료를 의미하지 않을 수 있습니다. [콜백 형식과 수명](OffsetUserManual.koKR.md#offset-callbacks), [syncAXIS 레이저 지연 예](Rtc6SyncaxisUserManual.koKR.md#syncaxis-setup)를 참고합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
