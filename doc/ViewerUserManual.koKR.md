# ViewerControl 사용 설명서

> Sirius3 Core/UI 1.18.0 API 기준

[English](ViewerUserManual.md) | [한국어](ViewerUserManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 문서 보기

ViewerControl은 뷰포트에서 형상을 편집하지 않고 도면이나 가공 경로를 확인하는
컨트롤입니다. 호스트의 `IDocument`를 `Document`에 연결합니다. 편집기와 여러 Viewer가
문서를 공유하면 다른 화면의 변경도 반영됩니다. Viewer 자체가 장비 인터록이나
외부 문서 변경을 잠그는 기능은 아닙니다.

## 2. 카메라와 외관

휠은 포인터 기준 확대·축소, 가운데 드래그는 평행 이동, 오른쪽 드래그는 원근 카메라
회전입니다. 화면 맞춤으로 확인할 영역을 표시합니다. 여러 창에서 서로 다른 카메라로
상면·측면을 확인할 수 있습니다. 메시 색·텍스처는 화면 외관이며 실제 가공은 준비한
경로와 Pen을 따릅니다.

## 3. 연결과 종료

[editor_viewer](../demos/editor_viewer/Form1.cs)는 각 WinForms 뷰어에 편집기의 `Document`를 지정합니다. 호스트가 `Show(this)`로 소유 창을 관리하고 `FormClosed`에서 `viewerControl.Document = null`로 문서 연결을 해제합니다. 뷰어 하나를 닫아도 편집기와 다른 뷰어가 문서를 계속 사용할 수 있습니다.

응용 프로그램 종료 시 편집기의 `DisposeDevices()` 완료를 기다리고 소유한 뷰어 창을 닫습니다. 편집기에서 문서 연결을 해제한 후 문서를 한 번만 해제합니다. WPF 뷰어는 `Unloaded` 이후 다시 로드될 수 있습니다. 최종 종료 시 `Dispose()`를 호출해 뷰 자원을 해제합니다. [WinForms](WinForms.koKR.md)와 [WPF](WPF.koKR.md)를 참고하십시오.

편집은 [EditorControl](EditorUserManual.koKR.md)을 사용합니다.
[화면·카메라](ViewUserManual.koKR.md), [시뮬레이션](SimulationUserManual.koKR.md),
[Font Editor](FontEditorUserManual.koKR.md)에서 관련 작업을 확인하십시오.


---
2026 Copyright (c) SpiralLAB. All rights reserved.
