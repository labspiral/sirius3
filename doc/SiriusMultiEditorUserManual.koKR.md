# SiriusMultiEditorControl User Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](SiriusMultiEditorUserManual.md) | [한국어](SiriusMultiEditorUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 용도

`SiriusMultiEditorControl`은 하나의 `IDocument`와 편집 화면을 공유하면서 1~4개의 Scanner/Laser/Marker 장치 세트를 인덱스로 전환하는 WinForms/WPF 컨트롤입니다. 여러 개의 레시피를 동시에 편집하는 컨트롤이 아니라, 같은 레시피를 여러 장치 구성에 연결해 상태를 확인하고 실행할 때 사용합니다.

문서 하나에 여러 장치 세트를 등록하는 예는 [WinForms](../demos/editor_multiple2/Form1.cs)와 [WPF](../demos/wpf_editor_multiple2/MainWindow.xaml.cs)를 참고하십시오. 별도 편집기와 문서를 열려면 [editor_multiple](../demos/editor_multiple/Form1.cs)과 [wpf_editor_multiple](../demos/wpf_editor_multiple/MainWindow.xaml.cs)을 참고하십시오. 컨트롤 소스는 `editor_ui`와 `wpf_editor_ui`에 있습니다.

## 2. 초기화 순서

1. 편집기를 만들기 전에 `Core.Initialize()`를 호출합니다. 반환값이 `false`이면 평가 모드입니다. 라이선스가 필요한 응용 프로그램은 이때 `Core.Cleanup()`을 호출하고 편집기를 만들지 않고 종료합니다.
2. `MaxDeviceCounts`를 1~4로 지정합니다. 인덱스는 0부터 `MaxDeviceCounts - 1`까지입니다.
3. 인덱스별로 `EditorHelper.CreateDevices`를 호출합니다. 헬퍼는 `config.ini`에서 해당 번호의 설정을 읽습니다. 원격 연결은 별도로 생성합니다.
4. 생성에 성공한 세트를 `RegisterDevices(index, ...)`로 등록한 뒤 마커 준비 결과를 확인합니다.
5. `SwitchDevices(index)`를 호출하고 선택된 장치를 확인합니다.
6. 실패하면 추가 등록을 중단합니다. 이미 등록된 세트는 정상 종료와 같은 절차로 해제합니다.

## 3. RegisterDevices

`RegisterDevices`에는 인덱스 뒤에 스캐너, 레이저, 파워 미터, I/O 포트, 마커와 선택형 Remote 및 MCP 서버를 순서대로 전달합니다. Remote는 세트별로 등록하며 편집기의 `MCPServer`는 하나입니다. 등록 메서드의 반환 형식은 `void`입니다. 데모는 등록 직후 `marker.Ready(editor.Document, editor.View, rtc, laser, powerMeter)`의 결과를 명시적으로 확인합니다. `marker.IsReady`에는 현재 문서와 장치 상태도 반영됩니다.

같은 세트의 배열 요소에 동일한 인덱스를 사용합니다.

- `Scanners[index]`
- `Lasers[index]`
- `PowerMeters[index]`
- `Markers[index]`
- `DIExt1s[index]`, `DILaserPorts[index]`, `DOExt1s[index]`, `DOExt2s[index]`, `DOLaserPorts[index]`
- `Remotes[index]`

## 4. SwitchDevices

`SwitchDevices(index)`는 활성 Scanner/Laser/Marker를 하위 UI 컨트롤과 PropertyGrid에 다시 연결합니다. Document와 선택 개체는 유지되지만, 활성 장치가 지원하는 PropertyGrid 항목과 상태 표시는 달라질 수 있습니다.

모든 마커가 유휴 상태일 때 등록한 세트 사이에서만 전환합니다. WPF에서는 일부 장치가 없거나 마커가 동작 중이면 `false`를 반환할 수 있습니다. WinForms에서는 장치 누락을 기록한 뒤에도 `true`를 반환할 수 있습니다. 반환값과 `CurrentDeviceIndex`, 선택된 스캐너·레이저·마커를 확인합니다. 전환 성공만으로 가공 준비가 완료됐다고 판단하지 마십시오.

## 5. 안전과 종료

- 여러 장치가 같은 Document를 공유하므로 한 Marker가 Busy일 때 공정 데이터를 바꾸지 마십시오.
- 각 세트의 KFactor, 보정 파일, Laser Mode, PowerMax와 PowerMap이 올바른지 인덱스별로 확인하십시오.
- 문서 참조를 보관합니다. UI 스레드에서 `await editor.DisposeDevices()`를 한 번 실행하여 등록한 MCP 서버, Remote, 장치를 해제합니다. 컨트롤을 해제하고 모든 뷰어의 연결이 해제되면 호스트가 소유한 문서를 해제합니다. 초기화에 성공한 응용 프로그램은 종료 시 `Core.Cleanup()`을 한 번 호출합니다.
- 실제 Marker Start 단축키는 선택된 활성 장치를 동작시킬 수 있습니다.

## 6. Multi-Beam과의 차이

전환하는 세트마다 별도의 스캐너와 레이저를 사용할 수 있습니다. [멀티빔 시스템](MultibeamDeveloperManual.koKR.md)에서는 두 RTC가 AOM과 토큰 제어로 레이저 하나를 공유합니다. 모든 사용이 끝난 뒤 공유 레이저의 소유자가 한 번만 해제합니다.

## 7. WinForms와 WPF 호스트

두 프레임워크는 인덱스별 장치 등록과 비동기 해제 계약을 공유하며 컨트롤 형식과 레이아웃 방식은 다릅니다. WinForms 데모 Form은 96 DPI의 `AutoScaleMode.Dpi`, WPF Window는 장치 독립 레이아웃과 Per-Monitor V2 manifest를 사용합니다. [WinForms](WinForms.koKR.md)와 [WPF](WPF.koKR.md)를 참고합니다. 다중 편집기의 `MCPServer`에 서버를 지정하면 `DisposeDevices()`가 장치 세트보다 먼저 서버를 해제합니다.

## 개체 Grip과 Font Editor

뷰포트에서 Tab/Shift+Tab로 Move·Vertex·Size을 순환하고 V/Shift+V으로 Grip을
탐색합니다. Move는 개체 전체 이동·지원 축 회전, Size는 치수·모델 배율을 편집합니다. G는 자석 스냅, F/Ctrl+F는 화면 맞춤이며 편집은 Undo/Redo로 복원합니다.
포커스와 격자 규칙은 [편집기](EditorUserManual.koKR.md)를 참고하십시오. 우클릭 메뉴의
**Font Edit**는 별도의 폰트 파일 편집을 엽니다. [Font Editor](FontEditorUserManual.koKR.md)를 참고하십시오.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
