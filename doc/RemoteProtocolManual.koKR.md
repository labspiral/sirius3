# Sirius3 원격 제어 프로토콜 사용자 매뉴얼 (Remote Control Protocol Manual)

> API 기준: Sirius3 Core/UI 1.18.0 (공개 기능)

[English](RemoteProtocolManual.md) | [한국어](RemoteProtocolManual.koKR.md) | [전체 안내서](README.koKR.md)

## 1. 연결 방식 선택하기

| 연결 방식 | 데이터 형식 | 시작할 곳 |
| --- | --- | --- |
| MQTT 5 | UTF-8 JSON 객체 한 개를 토픽에 발행 | [MQTT 직접 연결과 editor_remote 예제](Remote/README.koKR.md) |
| TCP/IP 서버 · RS-232 · WebSocket | 구분자를 사용한 텍스트 명령 | 아래 2~6절 |
| HTTP MCP | 인증된 클라이언트에서 도구 호출 | [MCP 안내서](MCP.koKR.md) |

### MQTT 5로 상태 확인하기

접두사 또는 네 토픽을 받는 `CreateMqtt`는 Core/UI 1.18.0 이상에서 사용합니다. 1.17.2의 두 토픽 서명은 [현재 데모 헬퍼](../demos/helper.cs)와 호환되지 않습니다. [이전 및 설정 절차](Remote/README.koKR.md)를 참고하십시오. [config.ini](../demos/config.ini)의 `[REMOTE0]`에 `PROTOCOL=MQTT`와 `TOPIC_PREFIX=equipment/laser01`을 설정합니다. 편집기와 HMI를 같은 브로커에 연결하고 `equipment/laser01/result`, `equipment/laser01/state`, `equipment/laser01/event`를 구독합니다. Retain을 끄고 `equipment/laser01/command`에 다음 요청을 발행합니다.

```json
{"id":"q1","command":"Status"}
```

`result`에서 요청 ID와 `Snapshot`을 확인하고 `state`에서 모드와 상태를 읽으세요. 가공은 `event`에서 같은 시작 ID의 `Ended`와 `success`를 확인합니다. MQTT의 JSON 명령에는 2~6절의 텍스트 구분자, 종료자, `RegisterCommandHandler`가 적용되지 않습니다.

### TCP/IP · 시리얼 · WebSocket 텍스트 프로토콜

- [config.ini](../demos/config.ini)의 TCP 서버 예제 포트는 `50001`입니다.
- 기본 인자 구분자는 `|`이고 종료자는 `;`입니다. 명령 끝에 종료자를 붙이세요.
- 기본 성공 응답은 `OK;`, 실패 응답은 `NG;`입니다.
- WebSocket을 사용하면 [테스트 페이지](Remote_WebSocket_Demo.html)에서 명령을 보낼 수 있습니다.

## 2. 제어 모드

Local 모드에서는 기본 명령 중 마커 제어, 레시피 변경, 오프셋·텍스트 갱신과 속성 쓰기가 차단됩니다. 변경을 요청하기 전에 상태와 제어 모드를 확인하십시오. Remote 모드에서도 마커 상태와 명령 인수에 따라 처리 결과가 달라집니다.


## 3. 자동 알림 기능 (Push Notification)

편집기는 마킹 시작과 종료 시 알림을 보냅니다.

- `Status|Started;`는 마킹이 시작되었음을 나타냅니다.
- `Status|Ended|{Result}|{Elapsed};`는 `OK` 또는 `NG`와 경과 시간을 초 단위 소수점 세 자리로 전달합니다. 경과 시간을 알 수 없으면 마지막 필드는 `0`입니다.


## 4. 주요 명령어 목록


## 4.1 마커 제어 (Marker)

- `marker|start;`의 기본 대상은 1페이지입니다. 다른 페이지를 지정하려면 `marker|start|2;`처럼 1~4의 페이지 번호를 전달합니다. 숫자로 변환되지 않는 값은 1페이지로 처리될 수 있으므로 송신 측에서 정수 범위를 검사합니다.
- `OK;`는 시작 요청 전달을 뜻합니다. 실제 진행 및 완료 여부는 `Status|Started;`와 `Status|Ended|...;` 알림으로 확인합니다.
- `marker|stop;`는 정지를 요청합니다. 응답을 받은 후 마커가 유휴 상태가 되는지 확인합니다.
- `marker|reset;`은 마커가 유휴 상태일 때 사용합니다. Local 모드에서는 위 마커 명령이 차단됩니다. 요청이 거부되면 `NG;`가 반환될 수 있습니다.

## 4.2 제어 모드 조회 (ControlMode)

`controlmode;`를 보내면 별도의 `OK;` 없이 `ControlMode|Local;` 또는 `ControlMode|Remote;`로 응답합니다.
  
## 4.3 상태 조회 (Status)

`status;`를 보내면 `Status|{State};`로 응답합니다. 상태 기본값은 우선순위가 높은 순으로 `Error`, `Busy`, `Ready`, `NotReady`입니다.

## 4.4 레시피 제어 (Recipe)

- Remote 모드에서 마커가 유휴 상태일 때 `recipe|ProductA.sirius3;` 또는 `recipe|10;`으로 레시피를 엽니다. 편집기는 전달된 경로를 먼저 확인한 뒤 `SpiralLab.Sirius3.Config.RecipePath` 기준 상대 경로를 확인합니다. 숫자를 전달하면 이 폴더 아래 `10/laser.sirius3`을 찾을 수 있습니다. 응답은 `OK;` 또는 `NG;`입니다.
- `recipe;`는 `OK;` 다음에 `Recipe|{FileName};`을 반환합니다. MQTT의 `Open` 명령은 양의 레시피 번호만 받습니다.

## 4.5 오프셋 제어 (Offset)

- `offset|{Count}|{X1}|{Y1}|{Z1}|{Angle1}|...;`은 오프셋 배열 전체를 교체합니다. 개수는 양의 정수이고 각 오프셋의 필드 수가 같아야 합니다. 각 그룹은 X, Y, Z, Z축 회전각 순서이며 뒤에 확장 데이터를 추가할 수 있습니다.
- 설정에 성공하면 `OK;`를 반환하고 기존 `ExtensionData`를 교체합니다. 필요한 확장 데이터는 새 오프셋에 다시 포함하거나 뒤이어 `text` 명령으로 설정합니다. 잘못된 설정에는 `NG;`를 반환합니다.
- `offset;`는 `OK;` 다음에 `Offset|{Count}|{X1}|{Y1}|{Z1}|{Angle1}|...;`을 반환합니다. 확장 데이터는 `text;`로 조회합니다.

## 4.6 동적 텍스트 데이터 제어 (Text)

`TextConverters.Offset`을 사용하는 개체에는 현재 오프셋의 문자열 하나 또는 개체명과 값의 쌍이 전달됩니다. 적용 규칙은 [텍스트 변환](TextConvert.koKR.md)을 참고하십시오.

- `text|{Count}|{Name1}|{Value1}|...;`은 오프셋 위치를 바꾸지 않고 확장 데이터만 갱신합니다. 양의 정수로 지정한 개수가 현재 오프셋 수와 같아야 합니다. 편집기는 필드를 오프셋별로 같은 수만큼 나누어 `ExtensionData`에 저장합니다.
- 이름으로 변환할 때는 `Name|Value` 쌍을 사용합니다. 개수가 맞지 않거나 필드가 균등하게 나뉘지 않으면 `NG;`, 설정에 성공하면 `OK;`를 반환합니다.
- `text;`는 `OK;` 다음에 `Text|{Count}|{Text1}|...;`을 반환합니다.

1. `offset|1|10|20|0|0;`으로 오프셋 하나를 설정한 뒤 `text|1|EntityName|Hello;`를 전송합니다.
2. 오프셋이 두 개라면 `offset|2|0|0|0|0|10|10|0|0;` 다음에 `text|2|EntityName|Text1|EntityName|Text2;`를 전송합니다.
3. 두 번째 예시 실행 후 `text;`를 보내면 `OK;` 다음에 `Text|2|EntityName|Text1|EntityName|Text2;`가 반환됩니다.

## 4.7 개체 선택 및 해제 (Select/Deselect)

- `select|2|Circle_1|Rect_1;`은 지정한 두 개체를 선택하고 `OK;` 또는 `NG;`를 반환합니다.
- `deselect;`은 선택을 해제하고 `OK;`를 반환합니다.
- `select;`는 `OK;` 다음에 `Select|{Count}|{Name1}|...;`을 반환합니다.

## 4.8 레이어/개체/개체펜 속성 제어 (Layer/Entity/EntityPen/LayerPen)

첫 필드는 `layer`, `entity`, `entitypen` 또는 `layerypen`입니다. 1.18.0 텍스트 프로토콜에서 레이어 펜의 명령 철자는 `layerypen`입니다. 속성명은 대소문자를 구분합니다. 속성 변경에는 Remote 모드가 필요합니다.

- `entity|Circle_1|Radius;`로 값을 조회하면 `OK;` 다음에 `Entity|Circle_1|Radius|{Value};`가 반환됩니다.
- `entity|Circle_1|Radius|20.0;`처럼 속성명 뒤에 값을 추가하면 속성을 변경합니다. `OK;` 또는 `NG;` 응답을 확인합니다.
- `entitypen|White|properties;`로 속성 목록을 조회합니다. `OK;` 다음에 `{propertyName}|{currentValue};` 항목이 줄바꿈으로 구분되어 전송됩니다.

## 4.9 스캐너 필드 보정 (Field Correction)

Remote 모드에서 마커가 유휴 상태일 때 `fieldcorrection|{Rows}|{Cols}|{Interval}|{ErrX1}|{ErrY1}|...;`을 전송합니다. 행과 열은 각각 3 이상의 홀수로 지정하고 좌측 상단에서 시작해 행 순서대로 각 지점의 X/Y 오차 쌍을 전달합니다. [2D 보정 창](Correction2dUserManual.koKR.md)이 닫힐 때까지 기다린 후 `OK;` 또는 `NG;` 응답을 확인합니다.


## 5. 공통 응답 요약

명령 키워드는 대소문자를 구분하지 않습니다. 속성명의 대소문자와 개체명의 철자를 유지합니다. [설정된 종료 문자](Sirius3UIConfigUserManual.koKR.md)를 기준으로 완전한 프레임을 해석합니다. 상태 알림과 명령 응답을 구분하고 별도 알림으로 마킹 완료를 확인합니다.


## 6. 개발자 확장 가이드 (Developer Extension Guide)

`IRemote.RegisterCommandHandler`로 텍스트 명령을 추가하거나 기본 텍스트 명령의 동작을 바꿀 수 있습니다.

6.1 명령 핸들러 등록 및 우선순위
- 등록 방식: `remote.RegisterCommandHandler("command_keyword", handler_delegate);`
- 키워드는 대소문자를 구분하지 않습니다. 등록한 핸들러가 우선하며 응답도 직접 보내야 합니다. `false`를 반환하면 실패로 처리되며 기본 핸들러를 이어서 실행하지 않습니다. `remote.UnregisterCommandHandler("recipe")`로 기본 처리를 복원합니다.
- 기본 명령을 재정의하면 내장 검사도 대체됩니다. 문서나 장치를 변경하기 전에 인수, 제어 모드와 장치 상태를 확인하십시오.

6.2 코드 예제 (C#)

첫 핸들러는 `MyCmd|Param1|Param2;` 형식을 검사합니다. 두 번째 핸들러는 레시피 조회와 변경을 모두 거부하는 예입니다. 텍스트 통신을 시작하기 전에 핸들러를 등록합니다.

```csharp
using UIConfig = SpiralLab.Sirius3.UI.Config;
using SpiralLab.Sirius3.Remote;

static void RegisterHandlers(IRemote remote)
{
    // 예제 1
    remote.RegisterCommandHandler("MyCmd", async (r, tokens) =>
    {
        bool valid = tokens.Length == 3
            && !string.IsNullOrWhiteSpace(tokens[1])
            && !string.IsNullOrWhiteSpace(tokens[2]);
        string reply = valid ? UIConfig.RemoteOk : UIConfig.RemoteNG;
        return await r.Send(reply + UIConfig.RemoteTerminator);
    });

    // 예제 2
    remote.RegisterCommandHandler("recipe", async (r, tokens) =>
    {
        return await r.Send(UIConfig.RemoteNG + UIConfig.RemoteTerminator);
    });
}
```

6.3 기본 명령 예시

재정의한 핸들러가 없는 상태에서 조회 명령부터 확인합니다.

- `recipe;`로 현재 레시피를, `select;`로 현재 선택 상태를 확인합니다.
- `entity|Circle_1|properties;`로 원의 속성을 조회합니다.
- `offset|1|0|0|0|0|Text_1|Value_1;`로 오프셋 하나와 확장 데이터를 설정합니다.
- `text|1|Text_1|NewValue;`로 해당 오프셋의 확장 데이터를 갱신합니다.
- `select|2|Circle_1|Rect_1;`로 개체 두 개를 선택하고 `deselect;`로 선택을 해제합니다.


## 7. MCP와 비동기 해제

Remote 라이선스 옵션은 AI 클라이언트를 위한 인증된 HTTP MCP도 포함합니다. MCP는 이 문서의 파이프 구분 명령 대신 Document·Entity·장치 Tool을 사용합니다. [MCP](MCP.koKR.md)를 참고합니다.

`IRemote`와 `IMCPServer`는 `IAsyncDisposable`을 지원합니다. 연결된 Marker·편집기를 해제하기 전에 `remote.DisposeAsync()` 또는 `server.DisposeAsync()`를 호출하고 기다립니다. Sirius 편집기에 등록했다면 `await editor.DisposeDevices()`가 Remote/MCP와 장치의 순서 있는 해제를 담당합니다. 완료될 때까지 UI 스레드·Dispatcher를 유지합니다. 종료 패턴은 [WinForms](WinForms.koKR.md)와 [WPF](WPF.koKR.md)를 참고합니다.

---
2026 Copyright (c) SpiralLAB. All rights reserved.
