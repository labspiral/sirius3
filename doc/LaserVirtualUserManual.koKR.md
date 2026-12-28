# Laser Power Control & RTC Integration User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](LaserVirtualUserManual.md) | [한국어](LaserVirtualUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. LaserVirtual의 제어 범위

`LaserVirtual`은 연결된 스캐너를 통해 레이저 기능을 구현합니다. **가상 레이저를 실제 RTC에 연결하면 물리 출력이 변경될 수 있습니다.** 소프트웨어만 시험할 때는 스캐너도 가상 장치인지 확인하십시오. `Initialize()`는 어댑터의 상태를 설정합니다. 배선, 실제 광출력이나 레이저의 응답은 별도로 검증해야 합니다.

## 2. 데모 설정

[공통 헬퍼](../demos/helper.cs)는 [config.ini](../demos/config.ini)를 읽습니다. `[LASER0]`에서 `TYPE = Virtual`로 지정하고 편집기를 실행하기 전에 다음 키를 확인하십시오.

| 키 | 의미 |
|---|---|
| `MAXPOWER` | 정격 최대 출력(W)입니다. 소스에 맞는 양수의 정격값을 설정합니다. |
| `DEFAULT_POWER` | 장치 생성 중 `CtlPower`로 요청하는 초기 출력(W)입니다. 생략하면 정격 출력의 5%를 사용합니다. |
| `POWERCONTROL` | 아래 표의 제어 방식입니다. |
| `POWERCONTROL_DELAY` | 출력 변경 후 안정화 대기 시간(ms)입니다. |
| `POWERMAP_ENABLE`, `POWERMAP_FILE` | 선택 사항인 [파워맵](PowermapUserManual.koKR.md) 설정입니다. 보정을 적용하기 전에 보정값과 카테고리를 확인합니다. |

| 방식 | 범위 설정 키 | 동작 |
|---|---|---|
| `Analog1`, `Analog2` | `POWERCONTROL_VOLTAGE_MIN`, `POWERCONTROL_VOLTAGE_MAX` | 선택한 아날로그 포트의 전압(V)으로 변환합니다. |
| `Frequency` | `POWERCONTROL_FREQUENCY_MIN`, `POWERCONTROL_FREQUENCY_MAX` | 펄스 폭을 유지하고 주파수(Hz)를 변경합니다. |
| `DutyCycle` | `POWERCONTROL_DUTYCYCLE_MIN`, `POWERCONTROL_DUTYCYCLE_MAX` | 현재 주파수에서 펄스 폭을 조절해 듀티비(%)를 변경합니다. |
| `DigitalBits8`, `DigitalBits16` | `POWERCONTROL_DO8_MIN` / `POWERCONTROL_DO8_MAX` 또는 `POWERCONTROL_DO16_MIN` / `POWERCONTROL_DO16_MAX` | 출력 요청을 8비트 또는 16비트 디지털 값으로 변환합니다. |
| `Unknown` | 없음 | 출력 제어 방식을 선택하지 않은 상태입니다. 호출 성공만으로 발진 여부를 확인할 수 없습니다. |

어댑터는 호환되는 `IRtcSerialComm`과 `Rs232StringFormat`을 이용한 `PowerControlMethods.Rs232`도 지원합니다. 공통 데모의 위 설정 분기에는 이 방식이 없으므로 애플리케이션 코드에서 구성합니다. [시리얼 통신](SerialCommUserManual.koKR.md)을 참조하십시오.

## 3. 즉시 제어와 리스트 제어

`CtlPower(targetWatt, category)`는 즉시 제어를 요청하고 `ListPower(targetWatt, category)`는 현재 리스트에 출력 변경을 기록합니다. 맵과 카테고리를 전달하면 어댑터가 보정 출력을 조회합니다. 조회에 실패하면 명령을 실행하지 않습니다. 어댑터는 전력을 `MaxPowerWatt` 대비 백분율로 환산하고 0~100으로 제한한 후 선택한 범위에 적용합니다.

지원되는 리스트 방식에서는 명령 뒤에 `PowerControlDelayTime`에 따른 대기가 추가됩니다. 같은 카테고리에서 출력 차이가 0.001 W 미만인 요청을 반복하면 명령과 대기를 건너뛸 수 있습니다. 공정에 필요한 대기는 출력 명령 반복과 별도로 지정하십시오. 반환값을 확인하고 실패한 리스트의 작성을 중단합니다.

## 4. 운전 전 확인

포트 할당을 점검하고 AOM 등 다른 장치가 사용하는 채널과 겹치지 않게 하십시오. 실제 시스템에서 출력 곡선, 안정화 시간, 대기 상태와 가이드 동작을 검증합니다. 소유권과 초기화는 [사용자 레이저 연동](LaserUsermanual.koKR.md)을 참조하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
