# IRtcMultiBeam Developer Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](MultibeamDeveloperManual.md) | [한국어](MultibeamDeveloperManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 편집기 구성 선택

두 컨트롤러가 한 레이저 소스를 공유합니다. 광로별 음향광학 변조기(AOM)와 교차 연결한 디지털 토큰 신호로 사용 권한을 조정합니다. 편집기 구성과 광원 공유 방식은 따로 선택합니다.

- [editor_multibeam](../demos/editor_multibeam/Form1.cs)은 두 편집기가 각각 문서와 마커를 가집니다.
- [editor_multibeam2](../demos/editor_multibeam2/Form1.cs)는 하나의 `SiriusMultiEditorControl`에서 문서를 공유하고 두 마커 슬롯을 사용합니다.
- [editor_multiple2](../demos/editor_multiple2/Form1.cs)는 독립 장치 세트의 예제입니다.

## 2. 설정과 단위

[multibeamhelper.cs](../demos/multibeamhelper.cs)는 [config_multibeam.ini](../demos/config_multibeam.ini)를 읽습니다. 페어 0의 `MultiBeamIndex`는 0과 1입니다. 라이선스에서 RTC 인스턴스 두 개와 멀티빔 옵션을 지원하는지 확인합니다.

| 섹션 또는 키 | 의미 |
|---|---|
| `[RTC0]`, `[RTC1]` | 헤드별 컨트롤러, 보정과 광로 설정입니다. 데모는 `RtcVirtualMultiBeam`, `Rtc5MultiBeam`, `Rtc6MultiBeam`, `Rtc6EthernetMultiBeam`을 지원합니다. |
| `TOKEN_BIT`, `AOM_BIT` | 각 컨트롤러에서 서로 다른 0~15의 비트 위치를 지정합니다. 헬퍼는 `1 << position`으로 마스크를 만들고 범위를 벗어난 값을 거부합니다. |
| `AOM_CHANNEL` | 아날로그 출력 채널입니다. 레이저 출력 제어와 분리해 할당합니다. |
| `AOM_0_ODR_V`, `AOM_1_ODR_V` | 0차 및 1차 회절에 맞춰 보정한 전압입니다. |
| `AOM_HOLD_MSEC` | 리스트에서 AOM 변경 후 안정화를 기다리는 시간(ms)입니다. |
| `[LASER0]` | `CreateLaser(0, out laser)`가 사용하는 공용 레이저입니다. 장치 생성 시 인덱스별 파워맵과 기본 출력 설정도 확인합니다. |

## 3. 소유권

각 팩토리와 초기화 결과를 확인합니다. 두 번의 `CreateDevices` 호출에 같은 레이저를 전달합니다. 호출에 실패하면 해당 호출에서 만든 장치를 해제하며 전달받은 레이저는 기존 소유자가 관리합니다. 첫 등록 전에 실패하면 그 레이저를 해제하십시오. 첫 헤드가 등록되어 있으면 편집기의 정리 경로를 사용합니다. 두 예제 모두 공용 레이저를 한 번만 해제하도록 구성합니다. `DisposeDevices()`가 끝난 후 문서를 해제하십시오.

## 4. 페어 준비

1. 각 마커의 장치 연결을 `Ready`로 확인합니다. 승인된 시운전 조건에서 `RtcMultiBeamHelper.CheckPins(pairIndex)`로 교차 연결한 토큰 신호를 점검합니다. 이 검사는 **실제 출력을 변경합니다.**
2. 두 컨트롤러가 대기 상태일 때 `SetMode(pairIndex, mode, side)`를 호출하고 결과를 확인합니다. 변경에 성공하면 양쪽 준비 플래그가 해제됩니다.
3. `ReadyMode(pairIndex)`와 `IsReady(pairIndex)`의 결과를 확인합니다. Both 모드 준비 시 두 광로 모두 0차 상태로 설정하고 우선 헤드에 초기 토큰을 할당합니다.

## 5. 시작과 완료

폼은 모드, 우선 헤드, 마커와 문서를 기억합니다. 사용자 확인 후 대상이 그대로인지 점검하고 선택된 헤드를 모두 준비합니다. 마커가 없거나 사용 중인 경우, 문서 시뮬레이션이 진행 중인 경우, 재생성이나 준비가 실패한 경우에는 그룹 가공을 시작하지 않습니다. 인자가 없는 `Start()`는 Page1을 요청합니다.

Both에서는 두 작업을 동시에 요청합니다. 둘 다 끝날 때까지 기다리고 하나라도 실패하면 실패로 처리합니다. 요청을 보낸 뒤 한쪽이 실패해도 **다른 헤드를 자동으로 중지하지 않습니다.** 장비의 중지 절차를 따르고 양쪽 컨트롤러를 확인한 뒤 복구하십시오.

## 6. 토큰 인계

인계 과정에서 현재 헤드는 AOM을 닫고 토큰을 해제합니다. 다음 헤드는 상대 토큰 입력을 확인한 뒤 자기 토큰을 설정하고 광로를 엽니다. `ListAOM`은 활성화 비트, 아날로그 전압과 안정화 대기 명령을 기록합니다. 구현에 따라 토큰 해제 대기 일부가 점프와 겹칠 수 있습니다. 컨트롤러별 순서를 유지하십시오.

## 7. 중지와 리셋

Stop은 선택한 마커에 중지를 요청합니다. 한쪽 마커가 없거나 실패해도 선택된 다른 마커에 중지를 요청합니다. Reset 버튼은 선택한 마커를 리셋합니다. `RtcMultiBeamHelper.ResetMode`는 **현재 모드**의 `ReadyMode`를 다시 적용하므로 출력이 활성화될 수 있습니다. `None`을 선택하고 준비에 성공해야 두 활성화 비트와 토큰을 내리고 0차 상태를 요청합니다. 실제 출력과 [장비 안전 대책](MultibeamSystemManual.koKR.md)은 별도로 확인하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
