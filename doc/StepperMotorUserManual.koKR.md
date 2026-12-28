# RTC Stepper Motor Control User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](StepperMotorUserManual.md) | [한국어](StepperMotorUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 축 설정

시운전이 완료된 STEPPER 포트와 호환 외부 모터 드라이버를 갖춘 RTC5 또는 RTC6를 사용합니다. 두 축을 설정하기 전에 `IRtcStepper` 지원 여부를 확인하십시오. [editor_steppermotor 데모](../demos/editor_steppermotor/Form1.cs)는 두 축을 4,000 steps/mm의 직선축으로 설정합니다. 이 값은 예시입니다.

| 축 설정 | 직선축 | 회전축 |
|---|---|---|
| `StepperScaleUnits` | `StepperUnits.MilliMeter` | `StepperUnits.Degree` |
| `StepperScaleFactors` | 1 mm당 스텝 수 | 1회전(360°)당 스텝 수 |
| 위치 및 이탈 거리 | mm | 도(°) |
| 속도 | mm/s | °/s |

이동 요청 전에 축 방향, 감속비, 마이크로스텝 설정, 가동 범위, 스위치 배선과 브레이크 동작을 확인합니다.

## 2. 원점 검색

탐색 방향, 1·2차 접근 속도, 이탈 거리 및 기준점에 부여할 좌표를 지정합니다. 1차 탐색으로 스위치를 찾고 이탈한 뒤 더 느린 2차 탐색으로 기준점을 정합니다. `CtlStepperReferenceRun`은 `Task<bool>`을 반환하며 제한 시간은 초 단위입니다. 데모는 `SpiralLab.Sirius3.UI.Config.StepperReferenceRunTimeOut`을 사용합니다.

원점 검색 중에는 이동을 차단합니다. 결과를 기다리고 원점이 유효한지 확인한 후 절대 이동을 요청하십시오. 실패, 취소 또는 시간 초과 시에는 원점이 확인되지 않은 상태로 처리합니다. `OnStepperInitialized`는 상태 알림에 사용하고 화면 변경은 폼의 UI 스레드에서 수행합니다.

[스테퍼 데모](../demos/editor_steppermotor/Form1.cs)에서 **Home**을 누르면 1축의 원점 검색이 시작됩니다. 검색을 시작할 때도 `OnStepperInitialized(false)`가 발생할 수 있으므로 데모는 `CtlStepperReferenceRun`의 최종 반환값을 기다립니다. 같은 스캐너에서 검색에 성공한 뒤에만 **Move**가 활성화됩니다.

**Move**는 1축의 속도 설정이 성공하면 절대 위치로 이동을 요청합니다. `CtlStepperMoveWait`가 끝날 때까지 새 요청을 받지 않습니다. **Stop**을 누르거나 동작에 실패하면 다시 원점을 확인해야 합니다. 창을 닫으면 진행 중인 작업이 끝난 다음 장치를 해제합니다. 닫기 요청 자체가 축을 정지시키지는 않습니다.

## 3. 이동과 상태 확인

절대 좌표 또는 상대 이동량을 선택합니다. `CtlStepperVelocity`에 성공한 경우에만 `CtlStepperMove`를 호출합니다. 대기 시간이 0이면 명령은 즉시 반환합니다. 다음 동작으로 넘어가기 전에 Busy, 초기화, 한계 스위치 상태와 표시 위치를 확인합니다. 스텝 위치 표시만으로 탈조를 감지할 수는 없습니다.

WinForms 패널은 축별로 이름을 지정한 이동 항목을 최대 20개까지 저장하고 드래그로 순서를 바꿀 수 있습니다. 드라이버나 기구를 변경하면 복원된 설정을 검토하십시오. 저장값만으로 현재 원점이 확인되지는 않습니다. 데모의 Prepare는 샘플 도형 앞에 이동 및 대기 엔티티를 추가합니다. 이 문서를 실행하면 실제 축이 움직일 수 있습니다.

## 4. 중지와 종료

축별 Stop 버튼을 누르거나 `StepperCombinedAxes`에서 대상 축을 선택해 `CtlStepperMoveStop`을 호출합니다. 가공 리스트 중단만으로 스테퍼 정지를 보장할 수 없습니다. 기구에 접근하기 전에 정지를 확인하십시오. 진행 중인 원점 검색이 끝난 후 애플리케이션을 종료하고 장치 해제 전에 이벤트 구독을 해제합니다.

독립적인 이동 한계 보호 장치와 비상 정지 장치를 갖추십시오. 급격한 속도 변경을 피하고 드라이버의 가감속 설정을 확인합니다. 드라이브 비활성화 시 유지 토크가 사라질 수 있습니다. 수직축이나 중력 하중을 받는 축은 고정한 후 활성화 상태를 변경하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
