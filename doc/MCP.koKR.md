# Sirius3 MCP Editor 데모: AI 클라이언트 연결 방법

> Sirius3 Core/UI 1.18.0 API 기준

[English](MCP.md) | [한국어](MCP.koKR.md) | [전체 안내서](README.koKR.md)

[editor_remote_mcp](../demos/editor_remote_mcp/MainForm.cs)는 WinForms 편집기와 MCP 클라이언트를 연결합니다. 데모는 장치 생성과 마커 준비 결과를 확인한 뒤 HTTP 서버를 시작합니다. 상태가 `Device initialization failed` 또는 `Marker preparation failed`라면 클라이언트 연결을 점검하기 전에 장치 설정과 [로그](LogUserManual.koKR.md)를 확인하십시오. 시작에 성공하면 주소와 토큰이 표시됩니다. JSON 명령을 주고받는 [직접 MQTT 연결](Remote/README.koKR.md)은 별도 기능입니다.

`net481`을 포함한 모든 지원 타깃은 인증된 Streamable HTTP를 사용합니다. endpoint, 접근 모드와 문서 루트는 `config.ini`의 `[MCP0]`에서 읽습니다. `SIRIUS3_MCP_TOKEN`으로 고정 토큰을 전달하지 않으면 실행마다 새 토큰을 생성합니다. 기본 수신 주소는 `http://0.0.0.0:3712/mcp`입니다. 같은 PC의 클라이언트는 `http://127.0.0.1:3712/mcp`, 다른 PC는 서버의 실제 IP를 사용합니다. STDIO는 지원하지 않습니다. 실행 중인 데모 하나는 편집기 하나와 MCP 서버 하나를 나타냅니다.

파일 열기·가져오기·저장과 파일 기반 엔티티 팩터리의 기본값은 `AllowedFileRoots = { "*" }`이며 호스트 프로세스가 접근할 수 있는 로컬·네트워크 경로를 허용합니다. 호스트는 서버 생성 전에 `AllowedFileRoots`를 비우거나 교체할 수 있으며, 빈 목록은 파일 접근을 비활성화합니다. `[MCP0]`은 파일 루트를 설정하지 않습니다.

클라이언트 취소는 편집기 UI에서 아직 대기 중인 요청만 취소합니다. 이미 시작한 가공을 중단하거나 작업을 되돌리지는 않습니다. 중단을 명시적으로 요청한 뒤 결과 상태를 확인하십시오.

바코드 셀 설정은 나머지 값과 Undo/Redo를 유지하면서 개별 변경할 수 있습니다. 예: “이 DataMatrix의 원형 셀 반지름 비율을 0.65로 바꾸고 다른 셀 설정은 유지해 줘.” 잘못된 자료형, 범위를 벗어난 숫자, 지원하지 않는 설정은 해당 속성을 변경하지 않고 검증 오류로 반환합니다.

엔티티 편집은 현재 활성 레이어를 대상으로 합니다. 없거나 오래된 엔티티 ID, 펜·레이어·장치 ID 및 변경할 수 없는 속성은 문서를 변경하지 않고 검증 오류로 반환합니다. 다시 시도하기 전에 엔티티 목록을 갱신하십시오.

## 데모 서버 설정

`config.ini`의 `[MCP0]`에서 HTTP endpoint, 접근 모드와 SCANLAB 문서 루트를 설정합니다. 현재 `MCPDemoHelper`는 `ENABLE`을 읽지 않고 서버를 시작하므로 해당 키로 이 데모 서버를 비활성화할 수 없습니다. 데모는 환경 변수를 먼저 적용하며 `[MCP0] URI`가 지정되면 환경 변수의 endpoint보다 우선합니다. 고정 서버 토큰은 `SIRIUS3_MCP_TOKEN`으로 전달할 수 있습니다. 클라이언트의 `bearer_token_env_var = "SIRIUS3_MCP_TOKEN"`은 클라이언트 프로세스에서 토큰을 읽으며 실행 중인 서버를 설정하지 않습니다. 서버와 클라이언트의 인증 값이 같아야 합니다.

권한과 문서 루트는 `config.ini`에서 설정하며 이 데모에서는 파일 루트를 설정할 수 없습니다. 데모는 환경 변수의 비밀 값을 저장하지 않습니다.

공식 설정과 필드 정의: [MCP](https://learn.chatgpt.com/docs/extend/mcp), [구성 참조](https://learn.chatgpt.com/docs/config-file/config-reference).

## 공개 데모 준비

공개 `demos/editor_remote_mcp` 프로젝트에서 생성한 실행 파일이나 배포된 릴리스 패키지를 사용합니다. 실행 파일, `config.ini`, 함께 제공된 런타임 및 종속 파일을 같은 배포 구조에 유지하십시오. 아래 연결 절차에는 공개 데모 출력만 필요하며 별도의 라이브러리 소스 저장소를 사용하지 않습니다.

시작 전에 `config.ini`를 확인하십시오. 이 파일에 따라 데모가 등록할 스캐너, 레이저, 마커, 디지털 I/O, 파워미터 구현이 결정됩니다. 서버는 다음과 같이 설정합니다.

```ini
[MCP0]
URI=http://0.0.0.0:3712/mcp
ACCESS=All
DocumentationRoot=..\..\..\doc\SCANLAB
```

`DocumentationRoot`의 상대 경로는 데모의 `config.ini`가 있는 폴더를 기준으로 해석합니다. 절대 경로도 사용할 수 있습니다. `URI`를 생략하면 `SIRIUS3_MCP_HTTP_ENDPOINT`로 주소를 지정할 수 있습니다. 자격 증명, 쿼리와 프래그먼트가 없는 `http://` 절대 URI를 사용하십시오. INI에서 HTTPS 주소를 읽더라도 서버가 HTTP 주소인지 다시 검사합니다.

같은 PC에서만 접속하려면 `URI=http://127.0.0.1:3712/mcp`를 명시하십시오. 데모의 “loopback HTTP” 상태 문구와 별도로 실제 적용된 주소를 확인합니다. `0.0.0.0`은 모든 IPv4 인터페이스에서 수신합니다.

`ACCESS`에는 `ReadOnly`, `DocumentControl`, `DeviceControl`, `All` 중 하나를 지정합니다. 서버 실행 중에도 편집기의 MCP PropertyGrid에서 접근 모드를 변경할 수 있으며 이후 요청부터 적용됩니다.

이 문서는 WinForms `editor_remote_mcp` 데모를 Claude, Codex, Gemini, GitHub Copilot에 연결하는 방법을 설명합니다. HTTP 설정 필드는 2026-10-19에 각 클라이언트의 공식 문서와 대조했습니다. 화면 명칭은 설치한 클라이언트 버전에 따라 다를 수 있습니다.

## HiDPI, WPF 호스팅과 종료

WinForms 데모는 Per-Monitor V2와 96 DPI의 `AutoScaleMode.Dpi` 메인 폼을 사용합니다. modern .NET 시작 속성과 별도 `net481` config·manifest 설정은 [WinForms](WinForms.koKR.md)를 참고합니다. WPF 애플리케이션은 WPF용 `MCPFactory.CreateServer` 오버로드로 같은 인증 HTTP API를 사용합니다. [WPF](WPF.koKR.md)를 참고합니다.

서버마다 해제 책임을 하나로 정합니다. 편집기가 관리할 서버는 `editor.MCPServer`에 등록하고 편집기와 문서를 해제하기 전에 `await editor.DisposeDevices()`를 실행합니다. [데모](../demos/editor_remote_mcp/MainForm.cs)는 서버 등록을 해제한 뒤 `await server.DisposeAsync()`를 실행하고, 이어서 `await editorControl.DisposeDevices()`로 나머지 장치를 정리합니다. 첫 닫기 요청을 취소하고 정리가 끝날 때까지 UI 이벤트 루프를 유지합니다. UI 스레드를 차단하거나 두 경로에서 같은 서버를 중복 해제하지 마십시오.

### 종료 후 HTTP 주소 재사용

같은 서버를 동일 주소로 다시 시작하려면 `server.Stop()` 완료를 기다립니다. 새 서버 인스턴스로 교체한다면 `DisposeAsync()` 완료를 기다립니다. Stop은 HTTP 리스너를 해제하며 에디터를 해제하거나 가공 작업을 중지하지 않습니다. 종료 중에도 UI 이벤트 루프를 유지합니다.

동시에 실행하는 두 서버에는 서로 다른 포트가 필요합니다. `/mcp` 경로만 바꾸어도 TCP 주소는 분리되지 않습니다. 지정한 포트가 사용 중이면 시작 오류로 유지하며 임의 포트로 자동 전환하지 않습니다. net481은 충돌한 주소와 소켓 오류를 로그로 기록하고 Windows SO_REUSEADDR로 실행 중인 포트를 공유하는 대신 독점 리스너를 사용합니다. 이전 호스트를 종료하거나 다른 포트를 설정한 뒤 재시도합니다.

## 먼저 확인할 안전 사항

이 데모는 `[MCP0] ACCESS`에 따라 문서 편집과 등록된 장치 제어를 허용할 수 있습니다. 열린 문서를 변경하고 설정된 스캐너, 레이저, 디지털 I/O, 파워미터, 파워맵을 동작시킬 수 있습니다. 파일 기반 작업에는 호스트가 별도로 지정한 허용 루트도 필요합니다. 쓰기 또는 장치 요청은 승인 전에 매번 검토하십시오.

Sirius3 프로세스는 한 번에 하나만 실행해야 합니다. 다른 대상 프레임워크나 클라이언트를 시작하기 전에 이전 Sirius3 데모, 클라이언트가 실행한 `editor_remote_mcp.exe`, 디버깅 세션을 모두 종료하십시오.

## 모든 타깃의 HTTP

`net481`, .NET 8 또는 .NET 9 실행 파일을 모두 같은 방식의 Streamable HTTP로 연결합니다. 데모를 직접 시작하고, AI 클라이언트를 연결하기 전에 실행 상태를 확인합니다.

```powershell
Start-Process '<editor_remote_mcp 경로>\editor_remote_mcp.exe'
```

- 기본 수신 endpoint: `http://0.0.0.0:3712/mcp`
- 같은 PC의 클라이언트 endpoint: `http://127.0.0.1:3712/mcp`
- 인증: 데모 창에 표시되는 Bearer token

endpoint를 변경하려면 데모를 시작하기 전에 `[MCP0] URI`를 수정합니다. 고정 토큰을 사용하려면 `SIRIUS3_MCP_TOKEN`을 설정합니다. 같은 PC에서 여러 편집기를 연결할 때는 하나의 애플리케이션에 편집기·서버 인스턴스를 구성하고 서로 다른 HTTP 포트를 사용합니다.

## 연결 요약

| 대상 | 전송 방식 | 데모 실행 주체 | 인증 |
|---|---|---|---|
| 모든 타깃 (`net481`, `net8.0-windows7.0`, `net9.0-windows7.0`) | Streamable HTTP | 데모를 먼저 실행한 후 AI 클라이언트 실행 | `SIRIUS3_MCP_TOKEN`의 Bearer 토큰 |

모든 타깃에서 같은 HTTP 설정을 사용합니다.

## HTTP endpoint와 토큰 준비

HTTP 데모를 시작하고 표시된 endpoint/token을 클라이언트에 설정합니다. 아래 변수는 클라이언트 설정용이며 변경해도 이미 실행 중인 서버에는 반영되지 않습니다.

endpoint와 접근 모드는 `config.ini`에서 정하고, 토큰은 자동 생성 값을 사용하거나 `SIRIUS3_MCP_TOKEN`으로 전달할 수 있습니다. 하나의 Sirius3 애플리케이션에서 여러 서버를 구성할 때는 서로 다른 수신 포트를 사용합니다.

선택한 데모를 시작하고 실행 상태를 확인합니다. 창에 표시된 endpoint와 token을 클라이언트 설정에 복사합니다. 표시된 호스트가 `0.0.0.0`이면 같은 PC에서는 `127.0.0.1`, 다른 PC에서는 서버의 실제 IP로 바꿉니다. 아래 변수를 클라이언트 프로세스에 설정해도 실행 중인 서버는 바뀌지 않습니다. 데모도 시작 시 `ApplyEnvironment()`를 통해 자신의 환경에서 `SIRIUS3_MCP_TOKEN`을 읽습니다.

```powershell
$endpoint = 'http://127.0.0.1:3712/mcp'
$token = Read-Host 'Token from the demo window'
$env:SIRIUS3_MCP_TOKEN = $token
```

새 옵션 인스턴스는 새 토큰을 생성합니다. 재시작 후 같은 토큰을 사용하려면 호출자가 보관한 값을 `HttpToken`에 대입합니다. 그렇지 않으면 데모 재시작 후 클라이언트 토큰을 갱신합니다. 토큰에는 공백이나 제어 문자를 포함할 수 없습니다. endpoint를 바꾸면 실제 표시된 URL을 사용하며, 포트 0을 명시하면 사용 가능한 포트를 선택합니다.

## 1. Claude (Claude Code)

Claude Code는 프로젝트의 `.mcp.json`에서 MCP 설정을 읽습니다. `claude`를 실행할 디렉터리에 다음 설정을 넣으십시오.

### HTTP

데모를 먼저 실행하고 위 환경 변수 준비 명령을 수행한 뒤 다음 설정을 사용합니다.

```json
{
  "mcpServers": {
    "editor_remote_mcp": {
      "type": "http",
      "url": "http://127.0.0.1:3712/mcp",
      "headers": {
        "Authorization": "Bearer ${SIRIUS3_MCP_TOKEN}"
      }
    }
  }
}
```

Claude Code에서 `/mcp`를 실행해 `editor_remote_mcp`가 연결되었는지 확인하십시오. 이 서버에는 `bypassPermissions`를 사용하지 마십시오.

## 2. ChatGPT 데스크톱 앱 / Codex

Windows용 ChatGPT 데스크톱 앱, Codex CLI, Codex IDE 확장은 같은 호스트에서 `%USERPROFILE%\.codex\config.toml`을 공유합니다. 이 문서에서는 앱 버전에 따라 달라질 수 있는 설정 화면 대신 해당 파일을 직접 편집합니다.

같은 Codex 호스트의 공유 설정은 [OpenAI Docs](https://learn.chatgpt.com/docs/extend/mcp)에서도 안내합니다. Codex의 HTTP 필드와 공유 설정 위치는 2026-10-19에 다시 확인했습니다.

1. ChatGPT 데스크톱 앱을 완전히 종료합니다.
2. `%USERPROFILE%\.codex\config.toml`을 엽니다. 파일이 없으면 `.codex` 폴더와 `config.toml` 파일을 만듭니다.
3. 기존 `[mcp_servers.editor_remote_mcp]` 정의가 있으면 제거하거나 비활성화합니다.
4. 아래 HTTP 설정을 추가하고 파일을 저장합니다.
5. ChatGPT 데스크톱 앱을 다시 시작하고 새 대화에서 `/mcp`를 입력해 연결을 확인합니다.

### HTTP

먼저 HTTP 데모를 실행하고 창에 표시된 토큰을 복사합니다. ChatGPT 데스크톱 앱이 재시작 후 읽을 수 있도록 토큰을 Windows 사용자 환경 변수에 저장합니다.

```powershell
[Environment]::SetEnvironmentVariable(
  'SIRIUS3_MCP_TOKEN',
  '<데모 창에 표시된 토큰>',
  'User')
```

그런 다음 `%USERPROFILE%\.codex\config.toml`에 다음 설정을 추가합니다. 데모 창에 다른 endpoint가 표시되면 URL을 바꿉니다.

```toml
[mcp_servers.editor_remote_mcp]
url = "http://127.0.0.1:3712/mcp"
bearer_token_env_var = "SIRIUS3_MCP_TOKEN"
default_tools_approval_mode = "writes"
```

파일이나 사용자 환경 변수를 변경한 뒤 ChatGPT 데스크톱 앱을 완전히 종료하고 다시 시작합니다. 토큰은 Windows 사용자 환경 변수에 남으므로 더 이상 필요하지 않으면 `[Environment]::SetEnvironmentVariable('SIRIUS3_MCP_TOKEN', $null, 'User')`로 제거합니다. Codex CLI 사용자는 `codex.cmd mcp list`로 공유 설정을 추가 확인할 수 있습니다.

## 3. Gemini (Gemini CLI)

Gemini CLI는 MCP 정의를 `settings.json`에 저장합니다. 이 서버에는 `--trust`를 전달하지 말고 도구 확인을 유지하십시오. PowerShell이 npm PowerShell shim을 차단하면 `gemini` 대신 `gemini.cmd`를 사용합니다.

### HTTP

데모를 실행하고 PowerShell 준비 블록을 먼저 수행한 뒤 다음 명령을 실행합니다.

```powershell
gemini.cmd mcp add --scope user --transport http `
  --header "Authorization: Bearer $token" `
  editor_remote_mcp $endpoint
```

Gemini는 확장된 헤더 값을 사용자 설정에 저장합니다. `~/.gemini/settings.json`을 보호하고 토큰이 바뀌면 서버를 제거한 뒤 다시 추가하십시오. `gemini.cmd mcp list`를 실행하고 새 Gemini 세션에서 `/mcp list`로 확인합니다. `trust`는 기본값 `false`로 유지하십시오.

## 4. GitHub Copilot

기본 예제는 VS Code의 GitHub Copilot Agent 모드입니다. 명령 팔레트에서 `MCP: Open User Configuration`을 실행하고 다음 서버 정의를 유지하십시오.

### HTTP

데모를 먼저 실행하십시오. 다음 설정은 Bearer 토큰을 한 번 물어보고 VS Code의 보호된 입력값으로 저장합니다.

```json
{
  "inputs": [
    {
      "type": "promptString",
      "id": "sirius3-mcp-token",
      "description": "Sirius3 MCP bearer token",
      "password": true
    }
  ],
  "servers": {
    "editor_remote_mcp": {
      "type": "http",
      "url": "http://127.0.0.1:3712/mcp",
      "headers": {
        "Authorization": "Bearer ${input:sirius3-mcp-token}"
      }
    }
  }
}
```

데모에 표시된 토큰 값만 붙여 넣고 `Bearer `는 넣지 마십시오. `MCP: List Servers`에서 `editor_remote_mcp`를 시작한 뒤 Copilot Chat을 Agent 모드로 사용합니다. Sirius3 도구를 선택하되 문서 쓰기는 매번 승인하고 장치 도구를 영구 자동 승인하지 마십시오.

Visual Studio 2022 17.14 이상도 GitHub Copilot MCP를 지원합니다. Copilot Chat의 Agent 모드에서 Tools, `+`, **Add custom MCP server**를 차례로 선택하고 화면에 표시된 HTTP URL을 사용하십시오. Visual Studio는 `%USERPROFILE%\.mcp.json`의 사용자 설정도 검색합니다. 각 도구 승인을 검토해야 하며 Bearer 헤더 입력이 필요할 때는 위 VS Code JSON을 기준으로 사용할 수 있습니다.

## 지원되는 문서 및 장치 작업

연결된 AI 클라이언트는 편집기 상태 확인, 문서 열기·가져오기·편집·저장, 개체 생성과 수정, 가공 경로 Preview, 등록된 장치 제어를 수행할 수 있습니다. 사용자는 원하는 결과를 일반적인 말로 요청하면 되고, 클라이언트가 연결된 데모에서 사용할 수 있는 도구와 인자를 확인합니다.

특정 `AllowedFileRoots`를 지정하면 열기·가져오기 파일이 허용 루트 아래에 실제로 있어야 합니다. 기본 `"*"`는 그 밖의 호스트가 접근 가능한 로컬·네트워크 경로도 허용하고, 빈 목록은 파일 접근을 차단합니다. 저장 파일은 허용된 기존 폴더에 `.sirius3` 확장자로 지정해야 합니다. 저장하지 않은 변경을 버리거나 기존 파일을 덮어쓰려면 명시적인 확인이 필요합니다.

장치 상태를 변경하는 작업에는 위험 작업에 대한 명시적인 확인이 필요합니다. 일반 장치 제어 기능은 설정된 스캐너, 레이저, 디지털 I/O, 파워미터, 파워맵에 접근할 수 있으므로 영구 자동 승인하지 마십시오.

## 바로 사용할 수 있는 프롬프트 예제 10가지

아래 예제는 사용자가 원하는 작업만 일반적인 말로 설명합니다. AI 클라이언트가 연결된 편집기를 확인하고 필요한 Sirius3 도구와 인자를 스스로 선택하므로, 사용자는 내부 도구명이나 편집기 ID를 알 필요가 없습니다. 문서 변경 요청과 장치 작업은 실행 전에 내용을 검토하십시오. 특히 Preview와 실제 가공을 실행하기 전에는 등록된 장치와 실제 시스템의 안전 상태를 사용자가 직접 확인해야 합니다. AI 답변은 장비 안전을 보증하지 않습니다.

1. 연결된 편집기의 현재 상태 확인

   ```text
   연결된 편집기의 현재 상태를 알려줘. 활성 페이지, 열린 파일 이름, 저장하지 않은 변경 여부, 개체 수, 연결된 스캐너·레이저·마커 종류를 요약하고 아무것도 변경하지 마.
   ```

2. Sirius3 문서 열기

   ```text
   연결된 편집기에서 <허용된-경로>\sample.sirius3 파일을 열어줘. 저장하지 않은 변경이 있으면 기존 내용을 버리지 말고 먼저 나에게 확인해. 완료되면 열린 파일 이름과 문서 상태를 알려줘.
   ```

3. 외부 도면 가져오기

   ```text
   현재 문서의 활성 레이어로 <허용된-경로>\sample.dxf 파일을 가져와줘. 기존 문서 내용은 유지하고, 완료되면 새로 추가된 개체와 가져오기 결과를 알려줘.
   ```

4. 사각형 개체 추가

   ```text
   활성 레이어에 중심이 X=0 mm, Y=0 mm이고 크기가 10 mm x 10 mm인 사각형을 하나 추가해줘. 이름은 MCP Rectangle로 지정하고, 추가된 개체의 정보를 알려줘.
   ```

5. 원과 텍스트 개체 추가

   ```text
   활성 레이어에 중심이 X=15 mm, Y=0 mm이고 반지름이 5 mm인 원을 추가해줘. 그 아래에는 "Sirius3 MCP"라는 텍스트도 추가하고, 생성된 개체들을 요약해줘.
   ```

6. 개체 이름 변경

   ```text
   활성 레이어에서 이름이 MCP Rectangle인 개체를 찾아 이름을 Main Rectangle로 변경해줘. 변경 전후 값을 확인해서 알려줘.
   ```

7. 문서 저장

   ```text
   현재 문서를 <허용된-경로>\mcp-result.sirius3 파일로 저장해줘. 같은 이름의 파일이 이미 있으면 덮어쓰기 전에 먼저 나에게 확인하고, 완료되면 저장된 파일 이름과 문서 상태를 알려줘.
   ```

8. 가공 경로 Preview

   ```text
   연결된 장치와 현재 가공 상태를 먼저 확인해줘. 안전하게 Preview할 준비가 되었으면 어떤 장치를 사용할지 알려주고 내 승인을 기다린 다음, 가공 경로 Preview를 한 번 실행하고 결과를 보고해.
   ```

9. Page1 가공 시작

   ```text
   Page1 가공을 시작할 준비가 되었는지 연결된 레이저, 스캐너와 현재 가공 상태를 확인해줘. 실제 장비가 동작할 수 있으므로 내 명시적인 승인을 기다린 다음 한 번만 시작하고, 자동으로 재시도하지 말고 결과를 알려줘.
   ```

10. 진행 중인 가공 중지

    ```text
    연결된 편집기에서 진행 중인 가공을 즉시 한 번만 중지해줘. 다른 장치 명령은 실행하지 말고, 중지 후 가공이 완전히 종료되었는지 상태를 확인해서 알려줘.
    ```

개체 삭제, 그룹/그룹 해제, 변환, 해치 편집, hit-test, point/grid cloud, Editor 시뮬레이션 시작/종료도 사용할 수 있습니다. Preview는 가공 경로 작업이며 Editor 시뮬레이션과 별개입니다. 반환 결과와 후속 상태 확인 없이 AI 응답만으로 성공했다고 판단하지 마십시오.

## Grip과 원본 정점 편집

Move는 위치와 지원하는 X/Y/Z 회전, Vertex는 원본 정점·제어점, Size는 치수·모델
배율과 배율 초기화를 제공합니다.
개체의 Move·Vertex·Size Grip을 확인하고 원본 정점·치수·회전을 Undo/Redo로
편집합니다. 지원 도형·바코드·래스터 개체는 원본 Width/Height·반지름을 변경하며
기존 모델 배율을 유지합니다. 좌표는 개체의 변환 전 로컬 공간을 사용하고,
월드 위치에는 개체와 부모 변환이 반영됩니다. 화면 선택이나 카메라 기반
자석·격자 스냅을 재현하지 않고 명시적인 좌표를 적용합니다.

Polyline2D·Polyline3D와 스플라인은 인덱스로 원본 정점을 추가·삭제할 수 있습니다.
추가는 원본 구간 또는 제어 다각형 구간의 내부 비율로 지정합니다. 폴리라인 호의
Bulge를 유지하며 스플라인 제어점 추가는 곡선 모양을 바꿀 수 있습니다.
최소 정점 수와 관련 스플라인 데이터를 유지하고, 성공한 편집은 Undo/Redo 한 건입니다.
잠금·가공·시뮬레이션 중에는 변경을 거부합니다. 대기 중인 문자·이미지 원본 변경은
편집기에서 재생성한 뒤 Grip을 사용하십시오.

```text
이 개체의 편집 Grip을 확인해줘. 모델 배율과 반대쪽 변을 유지하면서 원본 너비를 25% 늘려줘. 치수를 확인하고 실행 취소한 뒤 원래 값이 복원됐는지 확인해줘.
```

```text
이 폴리라인의 첫 원본 구간 중간에 정점을 추가해줘. 원호와 가공 순서를 확인하고 실행 취소하여 원래 정점이 복원되는지 확인해줘.
```

## 선택한 객체 클리핑

클리핑은 각 개체가 지원하는 형상을 따릅니다. 공간 메쉬·스티치 이미지는 부분
클리핑을 지원하지 않습니다. 해당 원본과 영역이 교차하는 레이어 요청은 전체가
실패하고 원래 문서를 유지하므로, 지원하는 원본을 선택하십시오.

바코드, 텍스트, 나선, 블록 삽입 등 `IClippable`을 구현한 객체의 경로 또는 폐영역을 잘라냅니다. 기존 HatchLine/HatchPolygon 가공 경로는 포함하거나 제외할 수 있습니다. 결과는 Undo/Redo를 지원하는 문서 작업으로 추가되며 원본 삭제 여부를 선택합니다.

EntityLayer의 자식 데이터를 자를 때는 해당 레이어 하나만 단독으로 선택합니다. 레이어와 자식·다른 엔티티·다른 레이어를 함께 전달하면 거부합니다.

```text
선택한 객체를 월드 좌표 (-5, -5)부터 (5, 5)까지의 사각형 영역으로 잘라줘. EvenOdd 채움, 외곽 반시계·구멍 시계 방향으로 폐영역을 생성하고 기존 해치 경로도 포함해. 원본은 유지하고 결과 객체를 확인해줘.
```

## 새 가져오기·컨투어·PDF 기능 요청

SVG, 3MF, PDF와 오프라인 G-code는 파일을 백그라운드에서 준비한 뒤 활성 레이어에 Undo/Redo 작업으로 추가합니다. 파일 작업에는 호스트가 설정한 허용 경로가 필요합니다. 가져오기 설정과 PowerMap 보간 방식은 프로세스의 모든 편집기가 공유하며 문서 Undo/Redo에 포함되지 않습니다. 가져오기 설정 변경은 기존 경로를 바꾸지 않습니다.

- SVG: “현재 가져오기 설정을 확인하고, 새 SVG의 자동 선 해치를 켜고 간격을 0.1 mm로 설정해줘. <허용된-경로>\logo.svg를 편집 가능한 벡터로 가져와줘. 기존 문서 내용은 유지하고 결과를 확인해줘.”
- 3MF: “<허용된-경로>\part.3mf를 활성 레이어로 가져와줘. mm 단위와 컴포넌트 상대 배치를 확인하고, 지원하지 않는 재질이나 비메쉬 데이터가 있으면 알려줘.”
- G-code: “새 가져오기의 해석 규칙을 Laser로, 헬리컬 원호 허용 오차를 0.001 mm로 설정하고 <허용된-경로>\path.gcode를 오프라인 경로로 가져와줘. 원본 줄 범위와 F/S/T 정보를 보고해줘. 실제 장치에는 명령을 보내지 마.”
- PDF: “<허용된-경로>\label.pdf의 2페이지를 높이 20 mm, 150 DPI 이미지로 추가해줘. 페이지 수와 실제 적용값을 확인해줘. 이어서 3페이지로 바꾼 뒤 실행 취소하여 이전 이미지와 페이지 번호가 복원되는지 확인해줘.”
- 컨투어: “(0, 0)에서 (10, 0), 이어서 (10, 10)으로 연결되는 두 직선을 독립 원본으로 가진 열린 컨투어를 추가해줘. 기존 개체는 유지하고 연결 상태를 확인해줘.”
- PowerMap: “현재 출력 맵 보간 방식을 확인하고 프로세스 공통 설정을 Pchip으로 바꿔줘. 가공·측정·장치 출력은 실행하지 말고 적용된 설정만 확인해줘.”

PDF 페이지 번호는 1부터 시작하고 해상도는 36~600 DPI입니다. 페이지 변경에는 허용 경로에 있는 원본 PDF가 필요하며 실패하면 이전 이미지가 유지됩니다. 원본 전체 경로는 반환하거나 변경하지 않습니다. SVG는 지원되는 단색 채움·선 윤곽을 가져오며 텍스트·이미지·마스크·필터는 지원하지 않습니다. G-code의 F/S/T는 원본 메타데이터이며 펜·장치 설정이 아닙니다. `.nc`/`.tap`은 기존 PCB 가져오기 경로를 유지합니다.

Font Editor의 공개 API 설명은 조회할 수 있습니다. 별도 폰트 편집기의 글리프 편집·TTF 변환·파일 저장 세션은 현재 MCP 연결 대상에 포함되지 않습니다.

## 문제 해결

- `Connection refused` 또는 `error sending request`: HTTP 데모가 실행되지 않았거나, 포트가 URL과 다르거나, 다른 프로세스가 포트를 사용 중입니다.
- `401 Unauthorized`: 클라이언트가 `SIRIUS3_MCP_TOKEN`을 상속하지 못했거나 헤더 형식이 잘못되었거나 저장된 토큰이 오래된 값입니다. 인증 거부는 Warning, 인증 성공은 Information으로 원격 주소·메서드·경로와 함께 기록됩니다. 수정 후 클라이언트를 다시 시작하십시오.
- `--url <URL> ... none was supplied`: `$endpoint`가 비어 있거나 일반 URL 대신 Markdown으로 설정되었습니다. 위 PowerShell 준비 블록을 그대로 다시 실행하십시오.
- `Transport closed`: 남아 있는 `editor_remote_mcp.exe`를 종료하고 Sirius3 프로세스가 하나뿐인지 확인한 뒤 새 AI 세션을 여십시오.
- Copilot에서 도구가 보이지 않음: Agent 모드를 사용하고 `MCP: List Servers`에서 서버를 시작/재시작한 뒤 MCP 출력을 확인하십시오.

대상 프레임워크나 AI 클라이언트를 바꾸기 전에 AI 연결과 데모 창을 모두 종료하십시오.

## 공식 클라이언트 문서

- [Claude Code: MCP 도구 연결](https://code.claude.com/docs/en/mcp)
- [OpenAI Codex: Model Context Protocol](https://learn.chatgpt.com/docs/extend/mcp)
- [Gemini CLI: MCP 서버](https://geminicli.com/docs/tools/mcp-server/)
- [VS Code: MCP 설정 참조](https://code.visualstudio.com/docs/agents/reference/mcp-configuration)
- [Visual Studio: GitHub Copilot에서 MCP 서버 사용](https://learn.microsoft.com/en-us/visualstudio/ide/mcp-servers?view=visualstudio)

## 문서 구조와 폰트 갱신

페이지·레이어 구조, 가공 펜 설정과 이름 있는 블록을 확인한 뒤 공개 속성을 변경하도록 요청합니다. 펜 변경은 문서 작업과 Undo/Redo로 처리하며 장치 명령을 전송하지 않습니다.

위치·bulge·ramp factor로 폴리라인을 만들거나 HitTest 좌표와 정점 번호를 조회하도록 요청합니다. 정점 위치는 mm이며 ramp factor는 0~4, 기본값은 1입니다.

사용 가능한 Sirius 폰트 파일을 조회하고 외부에서 편집한 폰트 하나를 다시 로딩하도록 요청합니다. 폰트 작업에는 DocumentControl 권한과 같은 파일 접근 정책이 적용됩니다. 특정 루트를 지정했다면 폰트 폴더를 포함해야 합니다. 재로딩은 프로세스의 모든 편집기에서 같은 파일을 사용하는 텍스트에 적용되며 문서 Undo/Redo와 별개입니다. Font Editor 저장은 자동으로 갱신합니다.

## 파일 접근과 Font Editor

| `AllowedFileRoots` | 파일 접근 |
|---|---|
| 기본 `"*"` | 네트워크 공유를 포함한 호스트 프로세스가 접근 가능한 경로 |
| 특정 폴더 | 해당 폴더와 하위 경로 |
| 빈 목록 | 비활성화 |

접근 모드·파일 존재·확장자·저장 위치·덮어쓰기 검사는 계속 적용됩니다. 호스트는 서버
생성 전에 정책을 설정하며 Windows 권한을 넘어서 접근하지 않습니다. 대화형 문자 편집과
TTF 변환은 [Font Editor](FontEditorUserManual.koKR.md)를 사용하며 MCP 편집기 연결 대상과 구분합니다.

## 등록 장치의 기능과 Script 데이터

연결된 스캐너·레이저·마커가 실제 지원하는 기능을 확인하거나 장치를 시작하지 않고
캐시된 출력계 측정값, 보정점, 마커 진행 상태를 조회하도록 요청할 수 있습니다.
엔티티의 준비된 정점·해치 설정·변환된 텍스트·윤곽선과 모델 좌표의 슬라이스도 제한된
페이지로 조회합니다. Slice Z는 부모 변환을 제외한 개체 모델 변환 이후의 mm 값입니다.

RTC6 Ethernet 스캐너를 등록하면 scanner 기능 카탈로그에서 `IRtcWatchdog`와 `IRtcStreamParser`를 확인할 수 있습니다. `CtlWatchdog(0)`으로 끄면 작동 상태가 지워지므로 먼저 상태를 읽습니다. Ethernet 링크 손실 대응에는 `CtlConnectionLossBehavior`, 파형 원격 측정에는 `CtlStreamParserWaveFormStreaming`을 사용하며 둘 다 와치독 대기 시간과 별개입니다. 장치 변경에는 `DeviceControl`, 마커 유휴 상태와 `confirmDestructive=true`가 필요합니다. 보드의 적용 결과를 확인할 수 있도록 해당 제어 속성의 직접 변경은 거부됩니다. StreamParser 패킷 크기는 256, 512, 1024, 2048, 4096, 8192, 16384, 32768바이트 중 하나를 사용합니다.

등록된 Script의 LOT·작업자 정보, 스칼라 변수, 시리얼 카운터를 변경할 수 있습니다.
문서 Undo/Redo와 별도로 적용되며 이후 텍스트 변환이나 가공에서 사용합니다.
시리얼 도우미는 해당 Script의 증감 정책을 유지합니다. C# 평가·소스 편집과 .cs/.dll
로드는 지원하지 않습니다.

장치 변경에는 DeviceControl과 작업자 확인이 필요하며 busy 검사를 유지합니다.
보정 데이터는 허용 폴더에서만 저장·열기하며 기존 데이터 교체·파일 덮어쓰기를 먼저
확인합니다. 명령 접수만으로 실제 동작 완료를 판단하지 말고 장치 상태·이벤트를 확인하십시오.

<a id="syncaxis-setup"></a>

## syncAXIS 셋업

등록된 `IRtcSyncAxis` 스캐너와 `MarkerSyncAxis`에 대해 여섯 단계의 목표 조회, 문서 패턴 준비, 설정된 스캐너의 초기화, 시뮬레이션·하드웨어 모드 전환, 준비한 단계 실행 및 외부 CT5 보정 참조 선택을 요청할 수 있습니다. [ScannerControl 셋업 안내](Rtc6SyncaxisUserManual.koKR.md#syncaxis-setup)에 형상·동작 모드·기본값과 측정 목표를 설명합니다.

패턴 준비를 승인하기 전에 레시피를 저장하십시오. 준비는 `IDocument.ActNew()`로 모든 Page와 펜을 초기화한 뒤 선택한 패턴을 만듭니다. 레이저 지연 준비는 `Marker.Offsets`를 즉시 설정하고 다른 단계는 비웁니다. H 경로의 레이어 펜이 지연·속도의 시작값입니다. X/오른쪽 열마다 스위치 오프셋, Y/위쪽 행마다 사전 트리거가 증가하며 매 실행은 이 시작값에서 다시 시작합니다.

보정 격자의 행·열은 3~99의 홀수입니다. 정적 정밀도는 3~31의 홀수, 복합 정밀도는 3~31, 레이저 지연 배열은 1~21을 사용하며 MCP는 잘못된 개수를 거부합니다. 격자 크기는 mm 단위의 직경이고 중심 간격은 직경보다 커야 합니다. StageOnly·ScannerOnly 기준은 각각 준비한 뒤 필요한 StageAndScanner 복합 패턴을 준비합니다. 매 준비 동작은 이전 문서를 교체합니다.

| 동작 | 필요한 권한과 확인 |
|---|---|
| 단계 상태 조회 | 등록된 스캐너와 문서가 필요하며 가공·재초기화를 수행하지 않습니다. |
| 패턴 준비·재생성 | DocumentControl과 현재 문서를 초기화해도 된다는 확인이 필요합니다. |
| 셋업 XML 조회·변경, CT5 선택 | DeviceControl과 파일 접근 정책 검사를 적용하며 파일 선택은 XML만 변경합니다. |
| 초기화·모드 전환·실행 | DeviceControl과 등록 장치의 유휴 상태가 필요합니다. 하드웨어 모드로 초기화·전환하거나 실제 가공할 때 명시적 승인이 필요합니다. |

호스트가 접근 루트를 제한한다면 XML과 참조 작업·프로그램 디렉터리, 시뮬레이션 출력 폴더, 선택할 CT5를 허용 범위에 포함합니다. 준비·시뮬레이션 검증 상태는 이 서버의 등록 장치 세션에 속합니다. UI에서 생성한 패턴은 MCP의 준비 상태로 자동 등록되지 않으므로 준비와 실행에 같은 흐름을 사용합니다. 문서나 XML을 변경하면 하드웨어 가공 전 다시 시뮬레이션하고 검토합니다.

MCP Run은 완료 여부와 생성된 시뮬레이션 파일명을 반환하며 Viewer를 직접 열지는 않습니다. 호스트의 syncAXIS Viewer로 해당 결과를 열어 위치와 동적 제한을 확인합니다. ScannerControl UI의 Run은 성공한 시뮬레이션이 끝나면 Viewer를 자동으로 엽니다. 시뮬레이션은 실제 기계 정렬을 입증하거나 레이저 사용을 승인하지 않습니다.

외부 보정 소프트웨어에서 신규 CT5를 만들고 설정된 스캔 헤드와 파일을 선택한 뒤 유휴 스캐너를 명시적으로 초기화하여 XML 참조를 적용합니다. 보정 파일 선택만을 위해 등록된 스캐너를 다시 만들 필요는 없습니다. 초기화는 XML에 저장된 모드를 복원하므로 현재 모드를 다시 확인합니다. 동기화의 크기 100·선 44개 패턴은 약 ±45.833 mm 범위이며 전체 양방향 CHECK_SYSTEMDELAYS 절차를 대체하지 않습니다.

```text
syncAXIS 셋업 순서와 현재 모드를 보여줘. 내가 문서를 저장하고 초기화를 확인한 뒤 지정한 행·열·간격과 지연 증가량으로 H 패턴을 준비해. 시뮬레이션하고 Viewer에서 확인할 출력 파일을 알려줘. 내가 레이어 펜 시작값을 조정하면 그 값부터 다시 반복해. 하드웨어 모드 전환과 실제 장치 동작은 내가 명시적으로 승인하기 전까지 하지 마.
```

## 스캐너 필드 보정

먼저 연결된 RTC의 2D/3D 필드 보정 형식, 단위와 변환기 사용 가능 여부를 조회하십시오. EditorControl과 같은 CSV/탭 형식으로 측정값을 제공하고 검증·내보내기를 요청합니다. 2D는 설정된 correXion Pro를 사용합니다. 3D는 CalibrationLibrary의 빔 기울기, XY, Z=0 초점, 초점 계수 A/B/C, Z 볼륨 스트레치 다섯 단계를 지원하며 일반 공급사 라이선스가 필요합니다. 좌표는 스캐너 원시 mm이며 초점 L/A는 RTC의 부호 있는 Z 비트에서 원본 CTB/CT5 기준으로 한 번만 변환합니다.

DeviceControl 권한과 RTC·모든 마커·시뮬레이션의 정지 상태가 필요합니다. 입력·출력·로그·생성 README는 AllowedFileRoots를 따르며 기존 파일 덮어쓰기는 확인이 필요합니다. 변환은 별도 파일을 생성합니다. 검토한 파일의 적용은 준비된 RTC에 별도로 명시적 확인 후 요청하며 보정 테이블의 로드·선택만 수행합니다. 측정 마킹·이동·레이저 출력은 시작하지 않습니다. 파일과 장치 설정은 문서 Undo/Redo의 대상이 아니며, 측정값 검증은 원본 보정 파일의 네이티브 유효성이나 보정 정확도를 보증하지 않습니다.

“스캐너 필드 보정 형식을 조회하고 측정 XY CSV를 검증하여 허용 폴더로 내보내 줘. 일반 공급사 라이브러리로 별도 보정 파일을 준비하고 결과를 알려줘. 장치 적용은 별도의 명시적 확인 요청으로 남겨 둬.”

OBJ의 참조 MTL·텍스처 파일도 허용 폴더 안에 있어야 합니다. 이 정책으로 거부된 가져오기는 문서와 실행 취소 이력을 유지합니다. 페이지 변경 시 이전 선택을 해제하며, 같은 페이지를 다시 지정하면 선택을 유지합니다. 페이지 선택 자체는 실행 취소 이력을 추가하지 않습니다.
