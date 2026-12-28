# SCANLAB RTC5 Controller User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](Rtc5UserManual.md) | [한국어](Rtc5UserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. RTC5와 RTC5e

RTC5는 20비트 XY 좌표와 16비트 Z 좌표를 사용합니다. 장착된 컨트롤러, 펌웨어와 라이선스에서 지원하는 기능을 확인하십시오.

## 2. 용량과 시간 단위

- Sirius3 단일 리스트 용량은 최대 명령 2<sup>20</sup>개입니다. 펜, 레이저, I/O, 대기 및 종료 명령도 포함됩니다. 큰 작업에는 `ListBufferTypes.Auto`를 사용하고 전송과 별도로 작업 완료 상태를 확인하십시오.
- 보정 테이블 4개와 동시 계측 채널 최대 4개를 지원합니다.
- 스캐너 설정점 시간 단위는 10 µs이고 레이저 지연 분해능은 0.5 µs입니다.

## 3. 지원 기능

Jump, Mark, Arc, Raster, Timed Marking, Classic MoF, 가변 Jump/Polygon 지연, Jump 모드, Wobbel, 자동 레이저 제어(ALC), 문자 집합, 계측, 자유 변수와 인터럽트를 지원합니다. 두 번째 헤드와 3D 기능은 장착 옵션에 따라 달라집니다.

`IRtcSkyWriting`에서 **Sky Writing 모드 1~3**을 지원합니다. 모드 4는 호환되는 [RTC6](Rtc6UserManual.koKR.md) 시스템에서 사용할 수 있습니다. RTC5는 `IRtcSCANAhead`, `IRtcMoFExtension`을 구현하지 않습니다. [계측 데모](MeasurementUserManual.koKR.md)는 RTC5의 4개 계측 채널을 모두 사용합니다.

## 4. KFactor와 보정

위치(mm)에 `KFactor`(bits/mm)를 곱하면 컨트롤러 좌표(bit)가 됩니다. KFactor는 전체 축척을 맞추고 `.ct5` 또는 호환되는 `.ctb` 보정 테이블은 위치별 왜곡을 보정합니다.

## 5. 지연과 고급 기능

레이저 켜짐·꺼짐, Jump, Mark와 Polygon 지연을 스캔헤드와 레이저 응답에 맞춰 조정하십시오. Wobbel은 엔티티 펜에서 설정합니다. Sky Writing과 ALC의 전제 조건 및 조합 제한을 확인하고 장비의 시운전 절차에 따라 한 번에 한 항목씩 검증하십시오.

## 6. 인터페이스와 포트

LASER, 확장 I/O, 스캔헤드 및 엔코더 포트의 전압, 극성, 접지와 배선을 확인하십시오. RTC의 통신과 모션 제어 조건은 [시리얼 통신](SerialCommUserManual.koKR.md) 및 [스테퍼](StepperMotorUserManual.koKR.md) 안내서를 참조하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
