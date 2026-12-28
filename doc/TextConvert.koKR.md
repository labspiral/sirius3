# TextConverters & ITextConvertible Developer Manual

> Sirius3 Core/UI 1.18.0 API 기준

[English](TextConvert.md) | [한국어](TextConvert.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 개요

`ITextConvertible`은 마킹 직전에 Text나 Barcode 데이터를 바꿀 수 있는 공통 인터페이스입니다. `TextConverters` enum은 원본 `SourceText`를 어떤 방식으로 `ConvertedText`로 만들지 선택합니다.

공개 `demos/editor_barcode_textconvert`는 Data Matrix와 Text를 만든 뒤 Event, SimpleScript, File, Offset, Link를 각각 적용합니다.

## 2. 적용되는 개체

`ITextConvertible`을 구현한 대표 개체는 다음과 같습니다.

- `EntityText`, `EntitySiriusText`와 원형 Text
- `EntityImageText`
- `EntityBarcode1D_v2`
- `EntityQRCode`, `EntityDataMatrix`, `EntityPDF417`, `EntityAztec`

실제 지원 여부는 개체가 `ITextConvertible`로 변환되는지 확인하십시오.

## 3. ITextConvertible 속성

| 속성 | 역할 |
|---|---|
| `IsAllowConvert` | `true`일 때만 동적 변환 실행 |
| `TextConverter` | `Event`, `SimpleScript`, `File`, `Offset`, `Link` 선택 |
| `SourceText` | 원본 문자열, Script 식 또는 기본값 |
| `ConvertedText` | 실제 형상과 마킹에 사용하는 변환 결과 |
| `ExternalFile` | File 방식에서 읽을 Text 파일 |
| `LinkEntity` | Link 방식에서 참조할 Entity Name |

`IsAllowConvert = true`이면 `ConvertedText`를 응용 프로그램이 임의로 덮어쓰지 마십시오. Marker가 선택한 변환 방식에 따라 값을 바꾸고 필요한 형상을 다시 생성합니다.

## 4. 변환 시점과 실패 처리

변환이 활성화되면 마커는 대상을 처리할 때마다 값을 구하고 텍스트나 바코드 형상을 반영한 가공용 복사본을 준비합니다. 임시 복사본은 가공 후 라이브러리가 해제합니다. 결과가 null 또는 빈 문자열이거나 스크립트 평가 실패, 파일 소진, 오프셋 데이터 누락, 잘못된 링크가 발생하면 작업이 중지됩니다. 로그에서 개체 이름과 변환 방식을 확인합니다.

파일 또는 일련번호 변환을 검증할 때는 시험 데이터와 별도로 복사한 입력 큐를 사용하십시오. 마커 미리보기는 실제 장비를 동작시킬 수 있습니다.

## 5. TextConverters.Event

`IMarker.OnTextConvert`에 전달된 마커와 변환 대상 중 대상 개체를 기준으로 반환값을 결정합니다. 변환 방식과 입력을 변경할 때는 변환을 잠시 비활성화합니다. 설정이 끝난 뒤 활성화하면 설정 중인 스크립트가 평가되는 것을 피할 수 있습니다.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode))
    throw new InvalidOperationException("Missing conversion target MyBarcode.");
barcode.IsAllowConvert = false;
barcode.TextConverter = TextConverters.Event;
barcode.IsAllowConvert = true;

marker.OnTextConvert -= Marker_OnTextConvert;
marker.OnTextConvert += Marker_OnTextConvert;

string Marker_OnTextConvert(IMarker activeMarker, ITextConvertible target)
{
    if (target is IEntity entity &&
        (entity.Name == "MyBarcode" || entity.Name == "MyText"))
        return DateTime.Now.ToString("HH:mm:ss");

    return target?.SourceText;
}
```

이 Event는 Marker의 비동기 작업 흐름에서 호출될 수 있습니다. UI Control을 직접 만지지 말고, 하나의 Marker에 여러 Handler를 중복 등록하지 마십시오. 여러 Handler가 있으면 경고가 기록되고 마지막 반환값이 결과가 됩니다.

## 6. TextConverters.SimpleScript

`SourceText`를 `Marker.ScriptInstance`의 C# Script 식으로 평가합니다.

```csharp
if (!document.FindByName("MyText", out IEntity textEntity) ||
    !(textEntity is ITextConvertible text))
    throw new InvalidOperationException("Missing conversion target MyText.");
text.IsAllowConvert = false;
text.TextConverter = TextConverters.SimpleScript;
text.SourceText = @"Time(""HH:mm:ss"")";
text.IsAllowConvert = true;
```

Serial 예:

```csharp
text.SourceText = @"NextSerialNo(1)";
```

여러 줄 예:

```csharp
text.SourceText = @"
string date = Date(""yyMMdd"");
string serial = NextSerialNo(""D5"");
string shift = Shift(""A"", ""B"", ""C"");
return $""{date}-{serial}-{shift}"";
";
```

Script 파일과 `IScript` 구현은 `ScriptUserManual.md` 및 공개 `demos/editor_script`를 참고하십시오.

## 7. TextConverters.File

`ExternalFile`의 첫 줄부터 한 줄씩 읽습니다. 실제 마킹에 사용한 줄은 파일에서 제거되므로 원본 파일과 생산용 Queue 파일을 분리하십시오.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode))
    throw new InvalidOperationException("Missing conversion target MyBarcode.");
barcode.IsAllowConvert = false;
barcode.TextConverter = TextConverters.File;
barcode.ExternalFile = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "test.txt");
barcode.IsAllowConvert = true;
```

File을 두 개체가 동시에 공유하면 각 개체가 줄을 따로 소비합니다. 같은 데이터를 Barcode와 Text에 표시하려면 하나를 Event/File Master로 만들고 다른 하나는 Link를 사용하는 편이 안전합니다.

## 8. TextConverters.Offset

현재 `Marker.WorkingSet.Offset.ExtensionData`를 사용합니다.

단일 값:

```csharp
marker.Offsets = new[]
{
    new Offset(-10, 0) { ExtensionData = "LEFT" },
    new Offset(+10, 0) { ExtensionData = "RIGHT" }
};
```

개체별 값:

```csharp
barcode.Name = "MyBarcode";
text.Name = "MyText";
barcode.TextConverter = TextConverters.Offset;
text.TextConverter = TextConverters.Offset;
barcode.IsAllowConvert = text.IsAllowConvert = true;

marker.Offsets = new[]
{
    new Offset(-10, 0)
    {
        ExtensionData = "MyBarcode|DM-001|MyText|TEXT-001"
    },
    new Offset(+10, 0)
    {
        ExtensionData = "MyBarcode|DM-002|MyText|TEXT-002"
    }
};
```

기본 구분자는 `UI.Config.RemoteSeparator`의 `|`입니다. LayerFirst/OffsetFirst에 따라 변환 순서가 달라질 수 있으므로 WorkingSet의 OffsetIndex로 실제 순서를 확인하십시오.

## 9. TextConverters.Link

`LinkEntity`에는 다른 개체의 이름을 지정합니다. 예제에서 `MyText`는 `MyBarcode`의 현재 `ConvertedText`를 읽습니다. 먼저 5장의 `Marker_OnTextConvert` 핸들러를 정의합니다.

```csharp
if (!document.FindByName("MyBarcode", out IEntity barcodeEntity) ||
    !(barcodeEntity is ITextConvertible barcode) ||
    !document.FindByName("MyText", out IEntity textEntity) ||
    !(textEntity is ITextConvertible text))
    throw new InvalidOperationException("Create MyBarcode and MyText first.");

barcode.IsAllowConvert = text.IsAllowConvert = false;
barcode.TextConverter = TextConverters.Event;
marker.OnTextConvert -= Marker_OnTextConvert;
marker.OnTextConvert += Marker_OnTextConvert;

text.TextConverter = TextConverters.Link;
text.LinkEntity = "MyBarcode";
barcode.IsAllowConvert = true;
text.IsAllowConvert = true;
```

빈 값이나 이전 값이 사용되지 않도록 바코드를 연결된 텍스트보다 먼저 처리합니다. 연결 대상도 `Link` 방식이면 오류를 기록하고 가공을 중지합니다. 여러 마커가 한 문서를 공유하면 조회 시점에 원본의 최신 값을 읽습니다. 이후 값이 바뀌어도 이미 준비한 가공용 복사본은 유지됩니다.

## 10. 데모 실행 흐름

1. [editor_barcode_textconvert](../demos/editor_barcode_textconvert/Form1.cs)의 장치 초기화와 마커 준비가 끝날 때까지 기다립니다. **Create**를 누르기 전에 작업 중인 도면을 저장합니다. `ActNew()`로 문서를 초기화한 뒤 `MyBarcode`(Data Matrix)와 `MyText`(Windows 텍스트)를 함께 추가합니다.
2. 두 개체를 생성하거나 같은 구성의 샘플을 다시 열면 변환 버튼을 사용할 수 있습니다. 활성 레이어에서 두 이름이 각각 하나씩만 존재하도록 합니다. 대상이 없거나 이름·형식이 다르거나 중복되면 먼저 원래 구성을 복원합니다. 가공·시뮬레이션·종료 중이거나 편집이 잠겨 있으면 변경하지 않습니다.
3. **Event Handler**는 각 대상에 현재 시각을 제공합니다. **Link**는 바코드를 먼저 처리한 뒤 텍스트에 같은 값을 사용합니다. 레이어에서 바코드가 텍스트보다 앞에 있어야 합니다. **Simple Script**는 바코드에 `NextSerialNo(1)`, 텍스트에 `Time("HH:mm:ss")`를 설정합니다.
4. **External File**은 실행 파일 옆의 `test.txt`를 사용합니다. 파일이 없으면 기존 변환 모드를 유지합니다. 두 개체가 각각 한 줄씩 소비하므로 시험 데이터를 따로 준비합니다.
5. **Offset with Extension Data**는 X = −10 mm와 +10 mm 두 위치에 대상별로 다른 값을 설정합니다. 모드를 전환하거나 새 문서를 만들거나 파일을 열면 데모의 오프셋 배열이 그대로 연결된 경우에만 이전 배열을 복원합니다.
6. 종료할 때 `DisposeDevices()` 완료를 기다립니다. 콜백을 분리하고 호스트 소유 문서를 해제한 뒤 `Core.Cleanup()`을 호출합니다.

## 관련 기능

[Offset 좌표와 문자열 파싱](OffsetUserManual.koKR.md), [텍스트](TextUserManual.koKR.md), [바코드](BarcodeUserManual.koKR.md), [해치](HatchUserManual.koKR.md), [전체 EntityFactory](EntityUserManual.koKR.md)를 함께 참고합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
