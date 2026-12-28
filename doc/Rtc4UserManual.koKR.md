# SCANLAB RTC4 Controller User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](Rtc4UserManual.md) | [한국어](Rtc4UserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. RTC4와 RTC4e

RTC4는 16비트 XY/Z 좌표계를 사용합니다. 기능을 선택하기 전에 장착된 보드, 펌웨어와 옵션을 확인하십시오. 후속 세대와 명령 이름이 같더라도 단위와 사용 조건이 다를 수 있습니다.

## 2. 용량과 시간 단위

- Sirius3 단일 리스트 용량은 명령 8,000개입니다. 이동 외에도 레이저, 지연, I/O, 종료 명령에 필요한 공간을 남기십시오. 큰 작업에는 `ListBufferTypes.Auto`를 사용합니다.
- 보정 테이블 2개, 동시 계측 채널 최대 2개를 지원하며 스캐너 시간 단위는 10 µs입니다.

## 3. 지원 기능

Jump, Mark, Arc, Raster, Timed Marking, Classic MoF, 가변 Jump/Polygon 지연, 타원형 Wobbel, 계측, 조건부 I/O 및 인터럽트를 지원합니다. 두 번째 헤드와 3D 사용 시에는 장착 옵션을 확인하십시오.

**RTC4는 Sky Writing을 지원하지 않습니다.** Sirius3 RTC4 드라이버는 `IRtcAutoLaserControl`, `IRtcSerialComm`, `IRtcStepper`, `IRtcSCANAhead`도 제공하지 않습니다. [계측 데모](MeasurementUserManual.koKR.md)는 4개 채널을 사용하므로 Sky Writing을 끈 경우에도 문서를 변경하기 전에 RTC4 실행을 거부합니다.

## 4. KFactor와 보정

위치(mm)에 `KFactor`(bits/mm)를 곱하면 컨트롤러 좌표(bit)가 됩니다. KFactor는 전체 축척을 맞추며 `.ctb` 보정 테이블은 필드 위치에 따라 달라지는 렌즈와 스캐너의 왜곡을 보정합니다.

## 5. 레이저 포트

레이저 모드와 보드 설정에 따라 `LASER1`, `LASER2`, `LASERON`의 기능과 극성이 달라집니다. 발진을 허용하기 전에 해당 RTC4 하드웨어 매뉴얼에서 핀 배치, 배선과 전압 레벨을 확인하고 오실로스코프로 신호를 점검하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
