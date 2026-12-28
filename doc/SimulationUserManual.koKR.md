# [사용자 메뉴얼] 가공 경로 시뮬레이션 (Simulation)

> Sirius3 Core/UI 1.18.0 API 기준

[English](SimulationUserManual.md) | [한국어](SimulationUserManual.koKR.md) | [전체 안내서](README.koKR.md)


## 1. 개요

  시뮬레이션 기능은 실제 레이저 출력을 하지 않고, 소프트웨어 화면(OpenGL View) 상에서 가공 경로와 스캐너의 움직임을 시각적으로 확인하기 위한 기능입니다. 
  가공 순서, 점프 경로, 가공 속도감 등을 사전에 검토할 수 있습니다.



## 2. 재생 시작과 중지

`IDocument.ActSimulateStart`에 편집기 뷰, 비어 있지 않은 `IEntity[]` 배열, 연결된 마커를 전달합니다. 편집기에서는 `document.Selected`를 사용합니다. API를 직접 호출할 때는 다른 대상 배열도 지정할 수 있습니다. 배열 순서대로 재생하며 `IMarkerable`을 구현하지 않은 항목은 건너뜁니다. 재생 중에는 문서와 대상을 변경하지 마십시오.

반환된 `Task`는 재생이 끝날 때 완료됩니다. `IsSimulationWorking`이 참인 동안 다시 호출하면 현재 대상은 유지하고 속도만 바꾼 뒤 반환합니다. 기본 속도는 `Normal`입니다.

## 3. 편집기 명령

F1 / Ctrl+F1 / Ctrl+Alt+F1은 빠른 / 보통 / 느린 시뮬레이션입니다. 시뮬레이션
도구 모음 버튼과 속도 보조 키도 사용할 수 있으며 Escape로 중지합니다. 시작 키는
`UI.Config.KeyboardSimulationStart` 설정을 따릅니다. 뷰포트 또는 트리에 포커스를
두십시오. 텍스트 입력 칸은 일반 편집 명령을 사용합니다.

시뮬레이션은 화면 표시용입니다. 스캐너 이동·실제 장비 동작이 가능한 Marker 미리보기와
Marker Start 명령과 구분하십시오.

## 4. 시뮬레이션 상태 확인

`IsSimulationWorking`으로 재생 상태를 확인합니다. `OnSimulationStarted`와 `OnSimulationEnded`가 작업 스레드에서 호출될 수 있으므로 화면 갱신은 해당 창의 UI 스레드에서 처리합니다. 취소되거나 경로 생성이 실패해도 종료 이벤트가 발생합니다. 예상보다 일찍 끝나면 로그를 확인합니다.

경로 마커는 화면에서 일정한 크기로 표시됩니다. 빔과 선택형 파편 효과로 점프와 가공 이동을 구분할 수 있습니다. 전환 구간은 `Slow`로 확인합니다. 재생 속도로 실제 작업 시간을 예측할 수는 없습니다.

## 5. 공개 API 예제

시작 이벤트에서 `PlaySelectionAsync`를 호출하고 별도의 중지 이벤트에서 `StopPlayback`을 호출합니다. 시작 작업을 `await`하는 동안 UI에서 중지 요청을 받을 수 있습니다.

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

## 6. 문서 전환과 호스트 종료

`ActSimulateStop()`은 취소할 작업이 없으면 `false`를 반환합니다. `true`는 중지 요청이 접수되었다는 뜻입니다. 작업이 마무리 중일 수 있으므로 처음 시작한 재생 작업의 완료를 기다린 뒤 문서를 교체하거나 뷰를 닫습니다. 종료 시 `ActSimulateStop(false)`를 사용하면 마지막 화면 갱신을 생략합니다.

가상 시뮬레이션 장치는 문서가 관리합니다. 호스트가 연결한 마커와 뷰, 문서는 호스트에서 각 소유권에 따라 정리합니다. [문서 수명 관리](DocumentUserManual.koKR.md)를 참고하십시오.
