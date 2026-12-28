# SCANLAB RTC6 Controller User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](Rtc6UserManual.md) | [한국어](Rtc6UserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. RTC6의 역할

RTC6는 Windows에서 준비한 형상과 가공 조건을 스캐너·레이저·I/O 명령으로 바꾸고, 일반적인 Windows 스케줄링과 분리된 실시간 시간축에서 실행하는 컨트롤러입니다. Sirius3에서는 RTC6/RTC6e를 기본 기준으로 설명합니다.

리스트 전송 성공은 RTC가 명령을 받아 실행을 시작했다는 뜻입니다. 실제 완료 여부는 `Ready`, `Busy`, `Error`, Job 상태와 장치 로그를 함께 확인해야 합니다.

Sirius3 1.16.0의 Dependencies 패키지는 SCANLAB RTC6 Software Package 1.25.1 런타임 파일을 포함합니다. DLL이 존재해도 컨트롤러의 펌웨어·설치 옵션과 라이선스 적합성을 대신 확인하지는 않습니다. 장치 초기화 로그에서 실제 DLL과 컨트롤러 상태를 확인합니다.

## 2. 좌표와 KFactor

- RTC6는 스캔 필드를 고해상도 Controller Bit 좌표로 처리합니다.
- `KFactor`의 단위는 **bits/mm**입니다.
- 변환식은 **Controller 위치(bit) = 사용자 입력 위치(mm) × KFactor(bits/mm)** 입니다.
- 예를 들어 KFactor가 10,000 bits/mm이면 12.5 mm는 필드 보정 전에 125,000 bit로 변환됩니다.
- `2<sup>20</sup> ÷ FOV`는 축척을 이해하기 위한 예일 뿐입니다. 실제 값은 RTC 세대, 좌표 범위, 보정 파일, 광학 필드와 축 방향에 맞춰 정해야 합니다.

KFactor는 전체 축척을 맞추는 값입니다. 렌즈와 스캐너에서 생기는 배럴·핀쿠션·기울어짐·국부 왜곡은 2D 또는 3D 보정 파일로 따로 보정합니다.

## 3. Jump, Mark, Arc와 Microstep

- `Jump`: 레이저 활성 신호를 끈 상태로 다음 시작점까지 이동합니다.
- `Mark`: `LASERON`을 활성화하고 직선 경로를 가공합니다.
- `Arc`: 현재 위치에서 중심과 각도를 사용해 원호를 가공합니다.

RTC6는 Jump, Mark, Arc를 **10 µs 간격의 위치 설정값(Microstep)** 으로 나누어 스캔헤드에 출력합니다. 일정 속도 `v`에서 설정점 간 거리는 `Δs = v × 10 µs`입니다. 여기서 Microstep은 RTC의 이동 시간 단위이며 Sirius3의 `MicroVector` 래스터 방식이나 레이저 펄스 폭과는 다른 개념입니다.

## 4. 리스트 버퍼

Sirius3에서 사용하는 RTC6 Single List 용량은 **2<sup>23</sup>개 명령**입니다. 형상 명령뿐 아니라 펜, 지연, 레이저, I/O, 대기와 종료 명령도 같은 용량을 사용하므로 최대치까지 채우지 말고 여유를 남겨야 합니다.

- `Single`: 하나의 유한한 RTC 리스트를 작성하고 실행합니다.
- `Auto`: Sirius3가 네이티브 리스트를 교대로 채우고 실행해 긴 논리 작업을 이어 갑니다.
- `Ctl*`: RTC 상태를 즉시 바꾸는 제어 명령입니다.
- `List*`: `ListBegin`과 `ListEnd` 사이에 기록되며 RTC 리스트 버퍼에서 순서대로 실행됩니다.

## 5. 레이저 지연과 스캐너 지연

스캐너 미러와 레이저 소스는 명령을 받은 즉시 이상적으로 반응하지 않습니다. 레이저 지연은 실제 출사 시작·종료를 이동점과 맞추고, 스캐너 지연은 미러가 목표 위치와 속도를 따라갈 시간을 제공합니다.

1. 낮은 출력과 안전한 시험편으로 직선·모서리 시험 패턴을 준비합니다.
2. 레이저 On/Off Delay를 조정해 선의 시작과 끝이 잘리거나 늘어나지 않게 합니다.
3. Jump Delay는 점프 뒤 선 시작점이 흔들리지 않는 최소값을 찾습니다.
4. Mark Delay와 Polygon Delay는 선 끝과 연속 Mark 모서리의 과다 출사를 줄이는 방향으로 조정합니다.
5. 한 번에 한 항목만 바꾸고, 확대 사진이나 계측기로 반복 확인합니다.

RTC6의 레이저 지연 분해능은 1/64 µs이며 스캐너 이동 설정점은 10 µs 간격입니다. 입력 단위와 실제 적용 해상도를 혼동하지 마십시오.

## 6. Variable Polygon Delay

Variable Polygon Delay는 한 폴리라인에서 연속한 Mark 선분 사이의 각도에 따라 지연을 조정합니다. 일반적인 지연은 모서리에서 노출 시간을 늘립니다. `EdgeLevel`을 사용하면 반전에 가까운 모서리에서 현재 폴리라인을 종료하고 레이저를 끌 수 있습니다. 검증용 시험 패턴으로 모서리 형상과 열 누적을 확인하십시오.

## 7. Sky Writing과 SCANAhead

Sky Writing은 목표 속도로 가공 구간을 통과할 수 있도록 앞뒤에 레이저를 끈 진입·이탈 운동을 추가합니다. `EntityLayerPen`에서 설정합니다. 모드 1과 2는 벡터 진입과 이탈을 처리하고 모드 3은 각도 제한을 사용합니다. 모드 4는 지원되는 짧은 리스트 명령이 있어도 모션 흐름을 유지합니다. 모드 4에는 호환되는 RTC6 소프트웨어와 펌웨어가 필요합니다. RTC6 Manual 개정판 1.1.5에서 명시한 전제 조건은 DLL 646과 OUT 649입니다. RTC5는 모드 1~3을 지원하며 RTC4는 Sky Writing을 지원하지 않습니다.

SCANAhead는 호환되는 RTC6와 excelliSCAN 시스템에서 경로를 예측합니다. Develop 모드에서는 미리보기 시간을 10 µs 틱으로 변환합니다. Load 모드는 컨트롤러의 파라미터를 사용하고 입력한 Preview Time, Vmax, Amax는 적용하지 않습니다. SDK, 펌웨어, 헤드와 보정 데이터를 확인한 후 모드를 선택하십시오.

## 8. Wobbel

`EntityPen`에서 `WobbelShape`, `WobbelFrequency`, `WobbelParallel`, `WobbelPerpendicular`를 설정합니다. 타원에서 두 진폭이 같으면 원형이 되고 평행 진폭이 0이면 진행 방향에 수직인 진동이 됩니다. Sky Writing, 픽셀 출력 및 래스터와의 조합 제한을 확인하십시오. [계측 데모](MeasurementUserManual.koKR.md)에서는 4개 채널을 사용해 타원, 두 방향의 8자 모양과 Sky Writing을 비교할 수 있습니다.

## 9. LASER 포트 신호

레이저 모드와 극성에 따라 LASERON, LASER1, LASER2의 기능이 달라집니다. 외부 동기화 시 레이저의 SYNC OUT과 LASER 커넥터 DIGITAL IN1의 전압, 극성, 접지와 입력 에지를 확인합니다. **Pulse Picking과 LASER1 Pulse Synchronization은 병용할 수 없습니다.** 설정을 바꾸기 전에 [두 타이밍 모드의 차이](UltraShotPulseLaserRtc6.koKR.md)를 확인하십시오.

## 10. 필드 보정과 상태

KFactor로 전체 축척을 조정하고 검증된 2D 또는 3D 보정 파일로 렌즈와 스캔헤드 왜곡을 보정합니다. 초기화 시 선택한 테이블, 레이저 모드, 스캐너 준비, 오류 코드 및 아날로그·디지털 I/O를 확인합니다. [마커 작업](MarkerUserManual.koKR.md)이 끝날 때까지 기다린 뒤 결과를 판단하십시오.

## 11. RTC6 Ethernet 와치독과 파형 원격 측정

`Rtc6Ethernet` 초기화 후 `IRtcWatchdog`로 보드 와치독을 설정합니다. `CtlWatchdog(timeoutMs, feedIntervalMs)`의 기본 갱신 간격은 100 ms이며 0이 아닌 대기 시간은 양수 갱신 간격의 세 배 이상이어야 합니다. 갱신을 놓치면 리스트 실행이 멈추고 레이저가 꺼집니다. 0 ms로 끄면 작동 상태가 지워지므로 먼저 `CtlWatchdogTriggered`를 읽습니다.

Ethernet 링크 손실 대응은 와치독과 별개입니다. 보드 프로그램 로드 후 `IRtcWatchdog.ConnectionLossBehavior`의 기본값은 `Disable`이며, 선택한 동작을 `CtlConnectionLossBehavior`로 적용하고 반환값을 확인합니다. 선택지는 `SuppressSignals`, `SwitchOffSignals`, `SimulateExtStop`, `Disable`입니다. 실제 장비와 컨트롤러 구성에 맞게 선택합니다.

`IRtcStreamParser`는 보드 초기화 후 비동기 파형 원격 측정을 설정합니다. `StreamParserWaveFormBufferSize`의 기본값은 8192바이트이며 256, 512, 1024, 2048, 4096, 8192, 16384, 32768 중 하나를 사용합니다. `CtlStreamParserWaveFormStreaming`으로 적용하며 끄면 StreamParser 클라이언트 연결이 즉시 해제됩니다. 리스트 의존 기록의 기본값은 true이고 `CtlStreamParserByListDependent`로 이후 측정 리스트의 모드를 선택합니다. 원격 측정은 인터록이나 즉각적인 레이저 정지에 사용하지 않습니다. `CtlGetTemperature(out double celsius)`는 RTC6 보드 온도(°C)를 읽습니다.

### 와치독 설정과 상태 확인

호스트가 RTC6 Ethernet 스캐너를 초기화한 뒤 반환값을 제공하는 기능 메서드로 두 시간 값을 함께 적용합니다. 다음의 대기 시간 900 ms와 갱신 간격 100 ms는 필요한 비율을 만족합니다.

```csharp
using System;
using SpiralLab.Sirius3.Scanner.Rtc;

// rtc는 호스트가 소유하고 초기화한 Rtc6Ethernet입니다.
IRtcWatchdog watchdog = rtc;
if (!watchdog.CtlWatchdog(900, 100))
    throw new InvalidOperationException("Watchdog configuration failed.");
if (!watchdog.CtlWatchdogTriggered(out bool triggered))
    throw new InvalidOperationException("Watchdog state could not be read.");
```

일반 모니터링에서는 `IsWatchdogTriggered`와 로그를 확인하고 `CtlWatchdogTriggered`로 보드 상태를 조회합니다. 와치독을 끄면 기록된 작동 표시가 지워지므로 먼저 원인을 확인합니다. 링크 손실 동작은 별도로 설정하며 StreamParser 원격 측정이나 UI 폴링 루프는 보드 와치독 또는 독립 인터록을 대체하지 않습니다. 등록 장치의 [MCP 클라이언트](MCP.koKR.md)에서도 같은 기능을 조회하고 명시적으로 승인한 변경을 요청할 수 있습니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
