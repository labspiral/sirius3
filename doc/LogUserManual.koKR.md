# System Log Monitoring & Logger Events User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](LogUserManual.md) | [한국어](LogUserManual.koKR.md) | [전체 안내서](README.koKR.md)


## 1. 개요 (Overview)

WinForms와 WPF의 `LogControl`은 `SpiralLab.Sirius3.Config.OnLogged`를 통해 전달받은 로그를 표시합니다. 화면에서 필터를 바꾸어도 파일 기록 설정은 유지됩니다.

## 2. 메시지 확인과 필터링

- 표에는 현지 시각(`HH:mm:ss.fff`), 로그 수준, 메시지가 표시됩니다.
- 처음에는 Information, Warning, Error, Critical이 선택됩니다. 진단에 필요하면 Debug 또는 Trace를 추가합니다.
- 메시지 검색은 두 글자부터 적용됩니다. 대소문자를 구분하지 않으며 선택한 로그 수준과 검색 조건을 함께 적용합니다.
- 검색 지우기는 검색어만 지웁니다. 전체 지우기는 화면과 대기 중인 메시지를 비우며 디스크의 로그 파일은 유지합니다.
- 폴더 열기로 `Config.LogPath`를 열고 Ctrl+C로 선택한 행을 탭으로 구분한 텍스트로 복사합니다.

## 3. 로거 이벤트 구조 (Logger Event Architecture)

`Config.OnLogged`의 형식은 `Action<Microsoft.Extensions.Logging.LogLevel, string>`입니다. 작업 스레드에서도 이벤트가 발생할 수 있습니다. 핸들러는 짧게 유지하고 UI 갱신은 WinForms의 `BeginInvoke` 또는 WPF Dispatcher로 전달합니다. 두 컨트롤은 활성 상태에서 100ms 주기로 대기 메시지를 화면에 반영합니다.

WinForms는 로드 시점에, WPF는 런타임 컨트롤 생성 시점에 이벤트를 구독합니다. WPF의 `Unloaded`에서는 갱신 타이머가 일시 정지됩니다. 독립 컨트롤은 최종 종료 시 `Dispose()`로 구독을 해제합니다. 호스트에서 직접 구독한 핸들러도 `-=`로 제거합니다. [Core 설정 예제](Sirius3ConfigUserManual.koKR.md)를 참고하십시오.

## 4. 로그 수준과 표시

WinForms는 Trace와 Debug를 회색, Information을 기본 스타일, Warning을 노란색 배경, Error와 Critical을 적갈색 배경의 흰색 글자로 표시합니다. 두 프레임워크 모두 수준 열에서 심각도를 확인합니다. 초기화 실패를 분석할 때는 오류 직전의 경고와 정보 메시지도 함께 보관합니다.

## 5. 설정

| Core 설정 | 기본값 | 적용 내용 |
|---|---|---|
| `Config.MaxLogItems` | 10,000 | 화면의 로그 항목 수 제한입니다. 양수로 지정합니다. |
| `Config.LogPath` | 응용 프로그램 폴더 아래 `siriuslogs` | 로그 파일 경로 |
| `Config.IsLogEnable` | `true` | Sirius3 로그 기록과 이벤트 전달 활성화 |
| `Core.Initialize(minLogLevel: "Debug", maxLogArchiveDays: 90)` | Debug, 90일 | 시작 시 최소 로그 수준과 보관 기간 설정 |

## 6. 문제 해결

메시지가 보이지 않으면 검색어를 지우고 필요한 수준을 선택한 후 응용 프로그램의 최소 로그 수준을 확인합니다. 평상시에는 각 점이나 프레임마다 반복적으로 기록하는 로그를 피합니다. 호스트의 시작과 정리 순서는 [WinForms](WinForms.koKR.md)와 [WPF](WPF.koKR.md)를 참고하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
