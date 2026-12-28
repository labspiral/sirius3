# ULTRA SHORT PULSE LASER with PULSE PICKING AND SYNCHRONIZATION

> Sirius3 Core/UI 1.18.0 API 기준

[English](UltraShotPulseLaserRtc6.md) | [한국어](UltraShotPulseLaserRtc6.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 타이밍 모드 선택

**RTC6의 Pulse Picking과 LASER1 Pulse Synchronization은 병용할 수 없습니다.** 신호 설정 전에 레이저 소스가 지원하는 방식을 선택하십시오. 설치된 RTC6 매뉴얼과 펌웨어를 확인합니다. 이 안내서는 RTC6 Manual 개정판 1.1.5의 7.4.8절 및 7.4.11절을 기준으로 합니다.

| 목적 | 모드 | 신호 경로 |
|---|---|---|
| LASER1의 매 N번째 펄스를 LASER2에 출력 | Pulse Picking | RTC6가 LASER1과 LASER2 출력을 생성합니다. |
| LASER1을 외부 레이저 클록에 동기화 | Pulse Synchronization | 레이저가 RTC6 LASER 커넥터의 DIGITAL IN1에 클록을 공급합니다. |

발진을 차단한 상태에서 레이저 소스의 입력 사양, 전압 레벨, 접지, 극성, 인터록 및 대기 동작을 확인하십시오. 실제 결선은 레이저 모델별 사양에서 확인해야 합니다.

## 2. Pulse Picking

레이저 활성 구간에는 LASERON이 활성화되고 LASER1에서 변조 펄스를 출력합니다. `CtlPulsePickingMode(no)`는 0~63을 허용합니다. 1~63을 지정하면 LASER2에서 LASER1의 매 N번째 펄스를 출력합니다. 0이면 LASER2가 LASERON 신호를 따릅니다. 펄스 피킹 모드를 종료하려면 `CtlLaserMode`로 필요한 일반 레이저 모드를 다시 지정하십시오.

기본적으로 추출한 펄스 폭은 LASER1과 같습니다. `CtlPulsePickingConstantLength(true, pulseWidth)`로 LASER2의 폭을 µs 단위로 별도 지정할 수 있습니다. 컨트롤러의 표현 범위는 틱당 1/64 µs로 0~65,535틱입니다. 표현 범위와 레이저 요구 사항을 모두 확인하십시오. 다음 예제는 0.5 µs(500 ns)로 설정하며 구성 명령만 실행합니다.

```csharp
using SpiralLab.Sirius3.Scanner.Rtc;

// The caller supplies an initialized, idle RTC6 with pulse synchronization disabled.
bool ConfigurePicking(Rtc6 rtc, uint divider)
{
    if (rtc == null || rtc.IsBusy || divider < 1 || divider > 63)
        return false;

    if (!rtc.CtlPulsePickingMode(divider))
        return false;

    return rtc.CtlPulsePickingConstantLength(true, 0.5);
}
```

일부 단계가 실패해도 이전 설정이 남을 수 있습니다. 발진을 차단하고 상태를 확인한 뒤 승인된 설정으로 복구하십시오. 이 모드에서는 Q-switch 지연이 적용되며 First Pulse Killer 신호는 출력되지 않습니다. 대기 중에는 두 출력에 같은 위상의 대기 펄스가 나타나고 피킹은 적용되지 않습니다. `CtlStandBy` 설정도 별도로 확인하십시오.

## 3. 외부 LASER1 동기화

`CtlLASER1Synchronization(enable, delayTime)`은 호환되는 레이저 모드에서만 사용합니다. LASER1에만 영향을 줍니다. Pulse Picking, CO₂ 모드, 레이저 모드 4 및 6과 함께 사용할 수 없습니다. 클록 주기 동기화와 병용하지 마십시오. 외부 TTL 신호와 `Rtc6LaserControlSignal.Bit.ExtSignalPulseRisingEdge`에서 선택한 에지를 확인합니다.

지연 단위는 µs입니다. 후속 펄스 누락을 피하기 위해 0 이상이고 설정한 펄스 주기보다 짧은 값을 사용하십시오. 주파수를 변경하면 이 한계를 다시 확인합니다. 별도의 RTC6 동기화 분기는 [editor_points_sync_pulses_count](../demos/editor_points_sync_pulses_count/Form1.cs)를 참조하십시오. 작업에 적용되는 `EntityPen.PixelPulses` 값을 확인하십시오. `IsPixelPulsesExit`는 대기 종료 조건을 제어하며 펄스 수를 지정하지 않습니다.

## 4. 검증

작업을 승인하기 전에 실제 출력 신호, 컨트롤러 오류 상태, 입력 에지와 동작 모드를 확인하십시오. 각 명령의 결과를 점검합니다. 관련 설정은 [RTC6 컨트롤러 안내서](Rtc6UserManual.koKR.md)를 참조하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
