# RTC RS-232 Serial Communication User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](SerialCommUserManual.md) | [한국어](SerialCommUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. RTC 포트 설정

RTC5와 RTC6의 `IRtcSerialComm` 구현은 컨트롤러의 RS-232 포트를 사용합니다. RTC4는 이 인터페이스를 제공하지 않습니다. 커넥터 핀 배치, 전압 레벨과 주변 장치의 프로토콜을 확인합니다. 프레임은 데이터 8비트, 패리티 없음, 정지 1비트(8-N-1)로 고정됩니다.

`CtlSerialConfig(baudRate)`의 기본값은 9,600 baud입니다. RTC5/6 어댑터는 설정 중에 기존 수신 데이터를 읽어서 비웁니다. 응답을 기다리기 전에 통신 속도를 설정하고 반환값을 확인하십시오.

## 2. 송신 방식 선택

| 메서드 | 동작 |
|---|---|
| `CtlSerialWrite(byte[])` | 대기 상태에서 바이트를 즉시 출력합니다. 사용 중에는 쓰기를 거부합니다. |
| `CtlSerialWrite(string)` | 문자열을 UTF-8로 변환한 후 즉시 출력합니다. |
| `ListSerialWrite(string)` | RTC 리스트의 지정 위치에 텍스트 명령을 기록합니다. 리스트를 완성하기 전에 성공 여부를 확인합니다. |
| `ListSerialWrite(byte[])` | RTC5/6 어댑터에서 바이트를 ASCII 텍스트로 변환합니다. 임의 바이트를 보존해야 한다면 해당 프로토콜에 맞는 바이너리 전송 방식을 사용하십시오. |

리스트 명령은 송신 시점을 지정합니다. 실제 전송 시간은 통신 속도, 프레임 구성과 메시지 길이에 따라 달라집니다. `OnSerialSent`는 명령을 리스트에 넣는 중에도 발생할 수 있습니다. 외부 장치가 명령을 실행했는지는 프로토콜 응답이나 별도의 확인 신호로 판단하십시오.

## 3. 수신 처리

256문자 링 버퍼를 읽는 경로를 **한 곳**으로 정합니다. `OnSerialReceived` 구독자가 있으면 어댑터가 주기적으로 데이터를 읽어 바이트를 전달합니다. 구독자가 없으면 `CtlSerialRead(out byte[] bytes)`를 주기적으로 호출하고 반환값과 바이트 수를 확인합니다. 한 번에 메시지 일부만 오거나 여러 메시지가 들어올 수 있습니다. 종료 문자나 예상 프레임 길이가 확인될 때까지 데이터를 모으십시오. 오버런은 데이터 손실로 처리합니다.

## 4. SerialCommControl

WinForms 패널은 송수신 이벤트를 구독합니다. ASCII 입력은 ASCII로 인코딩합니다. HEX 입력은 16진수 문자를 모아 바이트로 변환하고 자릿수가 홀수이면 앞에 0을 붙입니다. 바이트 경계를 확인하고 수신 장치에 맞춰 None, CR, LF 또는 CRLF를 선택합니다. 변환한 데이터 뒤에 선택한 종료 문자가 추가됩니다.

시간이 오래 걸리는 처리는 UI 스레드에서 분리합니다. 컨트롤러 해제 전에 애플리케이션에서 등록한 이벤트 구독을 해제하십시오. 레이저에서 사용하는 시리얼 리스트 명령은 [레이저 출력 제어](LaserVirtualUserManual.koKR.md)를 참조하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
