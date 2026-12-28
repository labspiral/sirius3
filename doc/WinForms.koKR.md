# Sirius3 WinForms 통합 가이드

> Sirius3 Core/UI 1.18.0 API 기준

[English](WinForms.md) | [한국어](WinForms.koKR.md) | [WPF](WPF.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 패키지와 데모 프로젝트

호환되는 `SpiralLab.Sirius3`, `SpiralLab.Sirius3.UI`, `SpiralLab.Sirius3.Dependencies` NuGet 패키지를 사용합니다. Dependencies의 런타임 파일을 응용 프로그램과 함께 배치합니다. 현재 [공용 데모 헬퍼](../demos/helper.cs)는 직접 MQTT 연결에 쓰는 두 오버로드를 호출합니다. 이 파일을 컴파일하는 프로젝트는 `config.ini`에서 다른 프로토콜을 선택해도 Core/UI 1.18.0 이상이 필요합니다. [MQTT 설정](Remote/README.koKR.md)을 참고하십시오.

공개 데모는 Visual Studio 2022 이상과 `net481;net8.0-windows;net9.0-windows`를 사용합니다. 라이브러리는 `net10.0-windows`도 지원하지만 현재 공개 데모의 대상에는 포함되지 않습니다.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFrameworks>net481;net8.0-windows;net9.0-windows</TargetFrameworks>
    <UseWindowsForms>true</UseWindowsForms>
    <LangVersion>latest</LangVersion>
    <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="SpiralLab.Sirius3" Version="1.*" />
    <PackageReference Include="SpiralLab.Sirius3.UI" Version="1.*" />
    <PackageReference Include="SpiralLab.Sirius3.Dependencies" Version="1.*" />
  </ItemGroup>
</Project>
```

| 데모 | 진입 파일과 용도 |
|---|---|
| [beginner](../demos/beginner/Form1.cs) | `Program.cs`, `Form1.cs`, `Form1.Designer.cs`: 기본 편집기와 명시적 장치 생성. 실행 전 Scanner Factory를 확인합니다. |
| [editor_ui](../demos/editor_ui/Form1.cs) | 단일 장치용 `Form1`, 다중 장치용 `Form2`, `Demos` 네임스페이스의 편집 가능한 컨트롤 소스 |
| [editor_multiple2](../demos/editor_multiple2/Form1.cs) | 인덱스별 장치 등록과 전환 |
| [editor_viewer](../demos/editor_viewer/Form1.cs) | Document를 공유하는 별도 Viewer 창 |
| [editor_fieldcorrection_3d](../demos/editor_fieldcorrection_3d/Form1.cs) | 공용 `config.ini`로 지정한 3D RTC가 준비되면 [3D 보정 창](Correction3dUserManual.koKR.md)을 엽니다. |
| [editor_remote_mcp](../demos/editor_remote_mcp/MainForm.cs) | 인증된 HTTP MCP 서버와 비동기 종료 |

패키지 컨트롤의 네임스페이스는 `SpiralLab.Sirius3.UI.WinForms`입니다. `editor_ui`의 소스 예제는 `Demos`를 사용하며 계속 NuGet 패키지를 참조합니다.

공개 API는 SVG 벡터와 3MF 메쉬 가져오기, `IDocument.ActClip` 클리핑, 전역 `Config.PowerMapInterpolationMode`의 Linear/PCHIP 보간을 제공합니다. 공개 데모는 `Version="1.*"` 참조를 유지하므로 업데이트 후 NuGet을 다시 복원하고 실제 해석된 버전을 확인합니다. 자세한 사용법은 [문서 가져오기](DocumentUserManual.koKR.md), [클리핑](ClippingUserManual.koKR.md), [PowerMap](PowermapUserManual.koKR.md)을 참고합니다.

`editor_ui` 소스를 복사할 때 단일·멀티 컨트롤의 `.cs`, `.Designer.cs`, `.resx`, 공통 `EditorControlSupport.cs`와 사용한 Resources를 함께 유지합니다. 공개 소스는 `Demos` 네임스페이스와 NuGet 참조를 유지하며 라이브러리의 내부 메서드 대신 공개 API를 사용합니다.

### 언어 리소스와 네이티브 파일

공개 데모의 `SatelliteResourceLanguages`에는
`ko-KR;zh-CN;ja-JP;de-DE;vi-VN;es-ES`를 유지합니다. 기본 리소스는 미국 영어입니다.
베트남어·스페인어는 복원한 패키지에 해당 리소스가 있고, 컨트롤 생성 전에 호스트가
`vi-VN` 또는 `es-ES`를 선택해야 표시됩니다. 자체 프로젝트에 언어 목록을 지정했다면
필요한 언어를 포함하십시오. 이 설정만으로 데모 자체의 문구가 번역되지는 않습니다.

Sirius3 1.18.0을 직접 또는 간접 참조하면 Windows 빌드·게시 출력에서 불필요한 SkiaSharp,
HarfBuzzSharp, PDFium 네이티브 파일이 제외됩니다. `x32`·`x64`로 제공되는 Windows
x86/x64 파일은 유지하며, ARM64를 명시적으로 선택하면 세 라이브러리의 ARM64
파일을 보존합니다. 이는 공급사 장치의 ARM64 지원을 의미하지 않습니다.
`Sirius3FilterNativeAssets=false`로 필터를 끌 수 있습니다. 이전 빌드의 파일은
삭제하지 않으므로 새 출력 폴더에서 확인하십시오.

## 2. 폼 생성 전 DPI 설정

.NET 8/9는 `ApplicationHighDpiMode=PerMonitorV2`를 생성된 `ApplicationConfiguration.Initialize()`에서 적용합니다. Form이나 Control을 만들기 전에 호출합니다. 지역화된 컨트롤을 만들기 전에 UI Culture도 선택합니다.

```csharp
[STAThread]
static void Main()
{
#if NET8_0_OR_GREATER
    ApplicationConfiguration.Initialize();
#else
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
#endif
    bool licensed = SpiralLab.Sirius3.Core.Initialize();
    try
    {
        if (!licensed)
            return;

        using (var form = new MainForm())
            Application.Run(form);
    }
    finally
    {
        SpiralLab.Sirius3.Core.Cleanup();
    }
}
```

이 예제는 유효한 라이선스가 있을 때만 계속 실행합니다. `Core.Initialize()`가 `false`를 반환하면 평가 모드로 초기화된 상태이므로 종료 전에 `Core.Cleanup()`을 한 번 호출합니다.

이 진입점은 Core 초기화와 정리를 소유합니다. Form은 종료를 허용하기 전에 비동기 장치 해제를 완료해야 합니다. Form에서 Core 초기화나 정리를 중복 호출하지 않습니다.

`net481` 실행 파일의 `App.config`에는 다음 섹션을 추가합니다.

```xml
<configuration>
  <System.Windows.Forms.ApplicationConfigurationSection>
    <add key="DpiAwareness" value="PerMonitorV2" />
  </System.Windows.Forms.ApplicationConfigurationSection>
</configuration>
```

실행 파일 manifest에는 `supportedOS` ID `{8e0f7a12-bfb3-4fe8-b9a5-48fd50a15a9a}`로 Windows 10 호환성을 선언합니다. Framework DPI 설정은 app.config에서 선택하고 manifest에 경쟁하는 DPI 선언을 추가하지 않습니다. 일반적인 서명되지 않은 데모는 `uiAccess="false"`를 사용합니다.

공개 데모에는 [Directory.Build.targets](../demos/Directory.Build.targets), [WinForms.App.net481.config](../demos/WinForms.App.net481.config), [WinForms.app.manifest](../demos/WinForms.app.manifest)가 공통 Framework 설정을 적용합니다. 기존 개별 manifest는 유지합니다. 데모 하나를 다른 디렉터리로 복사한다면 이 설정도 복사하거나 재구성합니다. Framework 전용 설정 섹션을 modern .NET의 config에 넣지 않습니다. [Microsoft Framework HiDPI 설정](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/high-dpi-support-in-windows-forms)을 참고하십시오.

## 3. 메인 폼 디자인과 사용자 레이아웃

메인 폼의 디자인 파일은 96 DPI를 설계 기준으로 사용합니다.

```csharp
this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
```

두 값을 함께 변경합니다. `(6F, 13F)`는 이전 글꼴 기반 설계 기준입니다. 추가 Form과 동적으로 여는 Viewer 창에도 같은 DPI 기준을 적용합니다. 크기를 조절할 편집기 패널에는 `Dock`과 `Anchor`를 지정하고, 사용자 버튼과 입력 영역에는 `TableLayoutPanel`이나 `FlowLayoutPanel`을 사용합니다. 선택 대화상자는 내용에 맞춰 크기를 정하고 크기 조절이 가능한 창에는 사용할 수 있는 최소 크기를 지정합니다.

글꼴 크기는 논리적인 포인트 단위로 유지합니다. Sirius3가 소유한 도구 모음 이미지, 탭, TreeView 행, PropertyGrid 설명 영역과 값 편집기는 DPI에 맞게 처리하므로 화면 배율을 다시 곱하지 않습니다. 사용자 정의 그리기 영역은 현재 DPI로 직접 측정해야 합니다.

프로세스 DPI 모드는 실행 파일이 결정합니다. UI DLL을 참조하는 것만으로 호스트의 DPI 모드가 설정되지는 않습니다. 기존 Font 기반 제품은 설계 기준을 변경하기 전에 자체 레이아웃을 확인합니다.

### syncAXIS 셋업과 중첩 컨트롤 폰트

1.17.1은 초기화한 `IRtcSyncAxis` 장치를 할당하면 ScannerControl에 syncAXIS 셋업 탭을 표시합니다. 통합 에디터는 문서와 마커를 전달하며 ScannerControl을 별도로 호스팅한다면 같은 `Document`·`Scanner`·`Marker`를 지정해야 합니다. 이 객체들의 소유자는 호스트 하나로 유지합니다. [셋업 단계·Create 문서 초기화·Run](Rtc6SyncaxisUserManual.koKR.md#syncaxis-setup)을 참고합니다.

중첩 사용자 컨트롤의 폰트는 논리 포인트 단위로 유지하고 DPI 배율을 한 번만 적용합니다. Scanner·셋업, Font Editor, PowerMap 미리보기와 시리얼 컨트롤은 공통 WinForms 폰트·DPI 처리를 따릅니다. 각 하위 폰트를 다시 확대하거나 96 DPI 호스트에 과거 Font 기준 배율을 섞지 않습니다. 대상 화면 배율에서 창 크기 변경·모니터 이동·숫자 입력과 설명 줄바꿈을 확인합니다.

## 4. Document와 장치 등록

편집기를 만들기 전에 Core를 초기화합니다. `config*.ini`를 읽고 [helper.cs](../demos/helper.cs)의 데모 Factory로 Scanner, Laser, PowerMeter, DIO와 Marker를 생성하고 초기화합니다. `beginner`는 장치를 직접 생성합니다. 장비 없이 UI를 확인할 때는 가상 장치 Factory를 사용합니다.

시작 오류를 처리하는 코드 안에서 컨트롤을 소유한 UI 스레드로 다음 초기화 단계를 실행합니다. 데모 헬퍼는 실패할 경우 생성한 장치를 해제하고 출력값을 모두 null로 설정합니다. 생성에 성공한 세트만 등록합니다. 사용하지 않는 포트나 파워 미터는 null일 수 있습니다.

```csharp
if (!EditorHelper.CreateDevices(out var rtc, out var laser,
    out var diExt1, out var diLaserPort, out var doExt1, out var doExt2,
    out var doLaserPort, out var powerMeter, out var marker))
    throw new InvalidOperationException("Device initialization failed.");

editor.RegisterDevices(rtc, laser, powerMeter,
    diExt1, diLaserPort, doExt1, doExt2, doLaserPort, marker);
if (!marker.Ready(editor.Document, editor.View, rtc, laser, powerMeter))
    throw new InvalidOperationException("Marker preparation failed.");
```

`RegisterDevices`는 반환 형식이 `void`이고 내부에서 호출하는 `Ready`의 결과를 전달하지 않습니다. [editor_ui](../demos/editor_ui/Form1.cs) 데모는 `Ready`를 명시적으로 호출해 반환값을 확인한 뒤 다음 단계로 진행합니다. `IsReady`에는 현재 문서와 장치 상태도 반영됩니다. 마커 준비에 실패하면 시작 절차를 중단하고 정상 종료 때와 같은 비동기 절차로 등록한 장치를 해제합니다. [다중 장치 세트](SiriusMultiEditorUserManual.koKR.md)도 참고하십시오.

편집기나 TreeView에서 개체를 선택한 뒤 PropertyGrid를 편집합니다. Document Action을 사용해 Undo/Redo와 형상 재생성을 유지합니다. 공유 Document는 하나의 소유자가 해제하며 다른 Viewer가 사용하는 동안 해제하지 않습니다.

## 5. MCP와 비동기 종료

장치와 마커를 준비한 후 `MCPFactory.CreateServer`로 MCP 서버를 만듭니다. `AccessMode`를 설정한 뒤 `await server.Start()`의 결과를 확인합니다. [직접 MQTT 연결 데모](Remote/README.koKR.md)는 먼저 `editor.Remote = remote`로 등록한 다음 `remote.Start()`를 한 번 호출하고 완료를 기다립니다. 두 기능 모두 Remote 라이선스 옵션이 필요합니다. [MCP 설정](MCP.koKR.md)과 [원격 프로토콜](RemoteProtocolManual.koKR.md)을 참고하십시오.

1.15.0의 `DisposeDevices()`는 `Task`를 반환합니다. 편집기나 Document를 해제하기 전에 소유 UI 스레드에서 호출하고 완료를 기다립니다. 등록된 MCP 서버와 Remote를 먼저 비동기로 해제한 뒤 나머지 장치를 해제합니다. Control의 일반 `Dispose()`는 장치 해제를 대신하지 않습니다.

연결한 데모의 `FormClosing` 패턴을 사용합니다. 첫 종료를 취소하고 반복 요청을 막은 뒤 이벤트 루프로 제어를 돌려줍니다. 비동기 해제가 끝나면 두 번째 `Close()`를 허용합니다. `.Wait()`나 `.Result`로 UI 스레드를 막지 않습니다. 해제 실패를 로그에 기록하고 호스트가 소유한 다른 자원도 정리합니다.

| 소유 대상 | 해제 방법 |
|---|---|
| 편집기에 등록한 MCP/Remote | `await editor.DisposeDevices()`에 포함 |
| 별도로 소유한 MCP/Remote | 연결된 편집기나 Marker보다 먼저 `DisposeAsync()` 완료 대기 |
| Editor Control | 장치 해제 후 Dispose |
| 호스트 소유 Document | 모든 Viewer에서 연결을 해제한 뒤 한 번만 Dispose |
| Core | UI와 장치 수명이 끝난 후 `Core.Cleanup()` 한 번 호출 |

`await DisposeDevices()`에서 CS4008이 발생하면 컴파일러가 이전 `void` 시그니처를 참조한 것입니다. 복원된 UI 패키지와 실제 Assembly를 확인하고 해당 패키지·버전 캐시를 갱신합니다. 1.15.0을 사용할 때는 `await`를 유지합니다.

## 6. 완성된 애플리케이션 확인

100%, 150%, 200%의 시작 화면, 모니터 간 이동, DPI 변경 후 처음 여는 페이지를 확인합니다. ComboBox, 대화상자 최소 크기, 도구 모음 이미지, TreeView 행, PropertyGrid 설명과 편집기 화면을 확인합니다. 컴파일 성공만으로 DPI 레이아웃이나 GPU 렌더링을 검증할 수는 없습니다. 실행 전에 설정된 장치를 확인하고 장치를 소유하는 Sirius3 프로세스는 한 번에 하나만 실행합니다.

관련 문서: [통합 편집기](SiriusEditorUserManual.koKR.md), [다중 편집기](SiriusMultiEditorUserManual.koKR.md), [UI Config](Sirius3UIConfigUserManual.koKR.md), [WPF](WPF.koKR.md).

## 개체 Grip과 Font Editor

뷰포트에서 Tab/Shift+Tab로 Move·Vertex·Size을 순환하고 V/Shift+V으로 Grip을
탐색합니다. Move는 개체 전체 이동·지원 축 회전, Size는 치수·모델 배율을 편집합니다. G는 자석 스냅, F/Ctrl+F는 화면 맞춤이며 편집은 Undo/Redo로 복원합니다.
포커스와 격자 규칙은 [편집기](EditorUserManual.koKR.md)를 참고하십시오. 우클릭 메뉴의
**Font Edit**는 별도의 폰트 파일 편집을 엽니다. [Font Editor](FontEditorUserManual.koKR.md)를 참고하십시오.

최신 Grip 모드·중심점 편집과 키보드 사용법은 [편집기 안내서](EditorUserManual.koKR.md)를 참고합니다. 폰트 변환은 [Font Editor](FontEditorUserManual.koKR.md), PDF 페이지와 페이지 전환은 [문서](DocumentUserManual.koKR.md)에서 설명합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
