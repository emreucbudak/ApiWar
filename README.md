<div align="center">

# ApiWar

### A modular command-line toolkit for API and web application testing

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![CSharp](https://img.shields.io/badge/Language-C%23-512BD4)
![CLI](https://img.shields.io/badge/Interface-Spectre.Console-00A4EF)
![Architecture](https://img.shields.io/badge/Architecture-Layered-2496ED)
![Status](https://img.shields.io/badge/Status-Early_Development-orange)
![Playwright](https://img.shields.io/badge/Playwright-1.66.1-2EAD33)

[Getting started](#getting-started) · [Usage](#usage) · [Test categories](#test-categories) · [Reporting](#reporting) · [Architecture](#architecture) · [Roadmap](#roadmap)

</div>

## Overview

ApiWar is a .NET 10 console application for testing APIs and web applications that you own or are allowed to test. You type slash commands at an interactive prompt. Help texts and messages are in Turkish. Reports appear in the console by default. Set a [report path](#session-report-folder) with `/dosyayolu` to also save each report as a new TXT file for the rest of the session.

**Nine of the ten categories can produce reports with results.** Only SQL Injection Form still returns a placeholder. SQL Injection URL provides a preliminary assessment that cannot confirm or rule out a vulnerability. The project is in early development.

## Project status

ApiWar recognizes **10 test categories** across four API commands and six Web commands.

| Current behavior | Report content | Categories |
|---|---|---|
| Sends an HTTP request and measures the response | Formatted Turkish endpoint report | Endpoint |
| Sends the given number of GET requests at the same time and measures success and response times | Formatted Turkish load report | Load |
| Sends the given number of GET requests at the same time and checks for throttling | Formatted Turkish rate limit report | Rate Limit |
| Fills form fields in headless Chromium, submits the form, and checks the page | Formatted Turkish input report | Input |
| Evaluates the login response and the configured application's access decision | Authentication and authorization outcomes, HTTP status codes, and timing | Authentication and Authorization |
| Produces a preliminary assessment | Test name, completion status, and assessment message | SQL Injection URL |
| Starts an in-memory JWT session after access is confirmed | Login response, outcome, timing, and any error message | Login |
| Checks the current session | Activity, expiry, access, start time, and duration | Session |
| Clears the local session and requests sign-out | Sign-out outcome, session termination status, and timing | Logout |
| Starts and closes Chromium without collecting results | Placeholder report | SQL Injection Form |

- **Each test prints its report to the console** and saves the same text to a new TXT file in the [session report folder](#session-report-folder), if one is set.
- **Test errors return you to the prompt.** If an exception stops a test before it produces a report, ApiWar prints the error in the console. [Endpoint reports](#endpoint-response) include HTTP 4xx and 5xx responses.
- **The SQL Injection Form placeholder** contains the Turkish title and `Henüz sonuç verisi yok.`
- **The repository has no automated tests and no CI pipeline yet.**

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git, and an interactive terminal
- PowerShell (`pwsh`) for the optional Chromium installation used by browser-based commands

### Clone and build

```bash
git clone https://github.com/emreucbudak/ApiWar.git
cd ApiWar
dotnet restore ApiWar.slnx
dotnet build ApiWar.slnx --no-restore
```

### Install Chromium for Web tests

Only Input, SQL Injection URL, and SQL Injection Form launch Chromium. The JWT commands use HTTP. The build places a Playwright script in the console output directory. From the repository root, run it to install the Chromium version that matches the Playwright package.

```powershell
pwsh ./ApiWar.Console/bin/Debug/net10.0/playwright.ps1 install chromium
```

If you built in Release mode, replace `Debug` with `Release`. Repeat this step after a Playwright upgrade. See the [Playwright .NET browser installation guide](https://playwright.dev/dotnet/docs/browsers#install-browsers).

### Run the application

```bash
dotnet run --project ApiWar.Console/ApiWar.Console.csproj
```

ApiWar shows a banner and the `ApiWar =>` prompt. Press **Ctrl+C** to exit.

## Usage

### Command rules

- Every command starts with `/`. Other input returns `Geçersiz giriş. Komutlar / ile başlamalıdır.`
- Command names are not case-sensitive. Arguments are passed as typed.
- Separate commands and arguments with spaces. Each test argument must be a single token, even when quoted.
- `/dosyayolu` and `/proxyyukle` treat the rest of the line as one path. Paths can contain spaces, with or without surrounding double quotes. For example, `/dosyayolu "Test Reports"` selects the folder `Test Reports`.
- Replace each placeholder in this document, including its angle brackets, with a value.
- An unknown command returns `Geçersiz komut. Komutları görmek için /yardim yazın.`

### Console commands

| Command | Behavior |
|---|---|
| `/yardim` | Show the help menu. |
| `/nasilkullanilir` | Show the commands with usage examples. |
| `/neyapar` | Describe the purpose of ApiWar. |
| `/dosyayolu <folder-path>` | Set the folder where each test opens a new TXT report for this session. |
| `/proxyyukle <file-path>` | Load a proxy list into memory. |
| `/proxytemizle` | Clear the in-memory proxy list. The source file is not changed. |
| `/endpoint`, `/authentication`, `/load`, `/ratelimit` | Run an [API test](#api-testing). |
| `/login`, `/input`, `/session`, `/logout`, `/sqlurl`, `/sqlform` | Run a [Web test](#web-testing). |

`/yardim`, `/nasilkullanilir`, `/neyapar`, and `/proxytemizle` take no arguments. If you add any, ApiWar returns `Bu komut parametre kabul etmiyor.` or ignores them for `/proxytemizle`. `/yardim` does not list the test commands. `/nasilkullanilir` lists all 10 of them.

### Session report folder

Set the report folder before you run tests if you want to keep the results. Without it, reports appear only in the console.

```text
/dosyayolu raporlar
```

ApiWar replies `Dosya yolu ayarlandı: raporlar`.

- The path can be relative to the working directory or absolute. Surrounding quotes are removed.
- Each test opens a new file named `yyyy-MM-dd-taramasonucu.txt`. Later tests on the same day get `-2`, `-3`, and so on. Existing files are never changed.
- If the path ends in `.txt` and is not a directory, that name is used instead of the date. If the file already exists, a number is added, as in `oturum-2.txt`.
- An empty value returns a usage message.
- Missing directories are created when a report is written.
- If the file cannot be written, the report still appears in the console, followed by `Uyarı: Rapor dosyaya yazılamadı.` and the reason.
- The path is kept in memory only. Set it again each time you start ApiWar. You can run `/dosyayolu` again at any time to switch folders.

### Proxy list

`/proxyyukle` reads a local text file with one proxy per line and keeps the proxies in memory.

- Blank lines are skipped and surrounding whitespace is trimmed. Entries are not validated.
- Network paths are rejected with `Yerel bir dosya seçin.`
- If a list is already loaded, run `/proxytemizle` before you load another one.
- On success, ApiWar reports how many entries it loaded.

[`ProxyRotatorService`](ApiWar.Infrastructure/Proxy/ProxyRotatorService.cs) returns the entries in round-robin order. **Only the Load test uses the list.** Each Load request goes through the next proxy. Without a list, Load requests go out directly, as do all other HTTP and browser requests.

A proxy entry is an address such as `http://127.0.0.1:8080` or `127.0.0.1:8080`. Proxies that require a user name and password are not supported yet.

### Quick example

Use a local development API that you control. If its health endpoint listens at `http://localhost:5000/health`, enter these commands.

```text
/dosyayolu raporlar
/endpoint http://localhost:5000/health GET
```

The second command sends a real request, prints a report like the one below, and saves the same text to a new dated file in `raporlar`. Values depend on your server.

```text
=== ApiWar Endpoint Testi ===
İstek adresi: http://localhost:5000/health
HTTP metodu: GET
HTTP durum kodu: 200
İstek başarılı mı? Evet
Yanıt süresi: 12.34 ms
İçerik türü: application/json; charset=utf-8
Yanıt gövdesi:
{"status":"Healthy"}
```

## Test categories

Each test has its own command. If the arguments are missing or do not match the row below, the command returns its usage, such as `Kullanım: /load <url> <istek-sayısı>`.

### API testing

[`ApiTestFacade`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) handles four categories. All four use HTTP and report the results they receive.

| Category | Command | Current behavior |
|---|---|---|
| **Endpoint** | `/endpoint <url> <method>` | **Implemented.** Sends the request, measures the response, and writes a formatted report. |
| **Authentication and Authorization** | `/authentication <authentication-url> <authorization-url>` | Reports authentication and access separately for the configured application. Leaves the current Web session unchanged. See [JWT reports](#jwt-reports). |
| **Load** | `/load <url> <request-count>` | Requires a URL and a positive integer. **Implemented.** Sends that many GET requests at the same time, through the [proxy list](#proxy-list) if one is loaded, and waits for all of them. Writes a formatted report. |
| **Rate Limit** | `/ratelimit <url> <client-count>` | Requires a URL and a positive integer. **Implemented.** Sends one GET request per client at the same time and waits for all of them. Writes a formatted report. |

- Endpoint, Load, and Rate Limit require absolute `http` or `https` URLs. The JWT commands also check that addresses match the configured application.
- `<method>` is any HTTP method name, such as `GET`, `POST`, or `DELETE`. A malformed one, such as `GE@T`, returns `Geçersiz HTTP metodu: 'GE@T'. Örnek: GET, POST`.
- Load and Rate Limit have no upper limit on the number of requests. A request that gets no response, for example because of a connection error, a timeout, or a broken proxy, does not stop the test. Load counts it as failed, and both tests leave it out of the response times. The report does not show the reason.
- The HTTP timeout is 50 seconds. The JWT commands share an HTTP client. Endpoint, Load, and Rate Limit create a client per command, with separate clients for proxied Load requests.
- The console sends no body for Endpoint. The C# method accepts an optional dictionary for a JSON body. Authentication uses the configured test account when the caller supplies no dictionary.

#### JWT reports

Authentication and Authorization, Login, Session, and Logout share [`JwtSession`](ApiWar.Infrastructure/Testing/Services/JwtSession.cs). They use the configured application's HTTP responses to assess access. Reading a JWT alone does not establish a session.

| Report | How to read the result |
|---|---|
| Authentication and Authorization | The two HTTP status fields distinguish the login response from the access decision. `Değerlendirilmedi` means no conclusive authorization result was available. |
| Login | A response from the login service and a successful sign-in are separate fields. A new login clears the previous local session first. |
| Session | Activity, expiry, and access are separate fields. Expiry is unknown when the token has no expiry claim. Duration is measured from the start of the local session. |
| Logout | A successful sign-out response alone cannot confirm server-side termination. The report shows `Değerlendirilmedi` when termination is unknown. |

The JWT reports omit the token value and login credentials. Configuration errors and missing sessions produce console messages without a report file.

#### Endpoint response

[`EndpointAsync`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) builds an [`EndpointResponseDto`](ApiWar.Application/Dtos/EndpointResponseDto.cs) for every HTTP response, including 4xx and 5xx responses.

| Fields | Meaning | Report label |
|---|---|---|
| `Address`, `Method` | URL and HTTP method from the command | `İstek adresi`, `HTTP metodu` |
| `StatusCode` | Numeric HTTP status | `HTTP durum kodu` |
| `IsSuccessStatusCode` | Whether the status is in the 200–299 range | `İstek başarılı mı?` (`Evet` or `Hayır`) |
| `ResponseTimeMs` | Time spent in `SendAsync`, including response buffering | `Yanıt süresi` (two decimals) |
| `ContentType` | Content-Type header, if present | `İçerik türü` (`Belirtilmedi` if missing) |
| `ResponseBody` | Response body as text | `Yanıt gövdesi` (`(Boş)` if empty) |

#### Load response

[`LoadAsync`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) builds a [`LoadResponseDto`](ApiWar.Application/Dtos/LoadResponseDto.cs) after all requests finish.

| Fields | Meaning | Report label |
|---|---|---|
| `Address`, `TotalRequests` | URL and request count from the command | `İstek adresi`, `Toplam istek sayısı` |
| `SuccessfulRequests`, `FailedRequests` | Requests with a status in the 200–299 range, and all other requests, including those without a response | `Başarılı istek sayısı`, `Başarısız istek sayısı` |
| `SuccessRate` | Successful requests as a percentage of all requests | `Başarı oranı` (two decimals) |
| `AverageResponseTimeMs`, `MinResponseTimeMs`, `MaxResponseTimeMs` | Average, shortest, and longest response time of the answered requests, or 0 if there are none | `Ortalama yanıt süresi`, `En kısa yanıt süresi`, `En uzun yanıt süresi` (two decimals) |
| `P50ResponseTimeMs`, `P90ResponseTimeMs` | Response time that 50% and 90% of the answered requests did not exceed | `P50 yanıt süresi`, `P90 yanıt süresi` (two decimals) |

#### Rate Limit response

[`RateLimitAsync`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) builds a [`RateLimitResponseDto`](ApiWar.Application/Dtos/RateLimitResponseDto.cs) after all requests finish.

| Fields | Meaning | Report label |
|---|---|---|
| `Address`, `ClientCount` | URL and client count from the command | `İstek adresi`, `İstemci sayısı` |
| `IsRateLimited` | Whether at least one response has status 429 | `İstekler sınırlandırıldı mı?` (`Evet` or `Hayır`, `Değerlendirilmedi` if no request was answered) |
| `AverageResponseTimeMs` | Average response time of the answered requests | `Ortalama yanıt süresi` (two decimals) |

### Web testing

[`WebTestFacade`](ApiWar.Infrastructure/Testing/Facades/WebTestFacade.cs) handles six categories. Login, Session, and Logout share one in-memory JWT through [`WebContext`](ApiWar.Application/Contexts/WebContext.cs). Input and the two SQL Injection categories each use a separate Chromium instance. Browser state is discarded when the command ends.

| Category | Command | Current behavior |
|---|---|---|
| **Login** | `/login <url>` | Reports the login outcome and stores a JWT in memory if access is confirmed. |
| **Input** | `/input <url> <selector> <value> [--button <selector>]` | **Implemented.** Fills one or more fields, submits the form once, and checks the resulting page. Writes a formatted report. |
| **Session** | `/session` | Reports session status and duration. Clears the local token if the session is inactive. |
| **Logout** | `/logout` | Clears the local token before requesting sign-out. Reports sign-out and session termination separately. |
| **SQL Injection URL** | `/sqlurl <url>` | **Experimental.** Reports whether the check completed and displays a [preliminary assessment](#sql-injection-url-report). |
| **SQL Injection Form** | `/sqlform <url>` | Accepts a URL. Starts and closes Chromium without opening the URL. |

Session and Logout take no URL arguments in the current version. Their addresses still come from application configuration. Both require a session established by Login. See [JWT reports](#jwt-reports) for the meaning of each result.

#### Input response

This example fills two fields on a local feedback form and clicks the submit button. Use sample values because the console and TXT report show field values in plain text.

```text
/input http://localhost:5000/feedback #topic Design #rating 5 --button #submit
```

- A selector is a CSS selector, such as `#email` for an ID or `.email` for a class. If it matches several elements, the first one is used.
- Repeat the selector and value pair for each field. At least one pair is required.
- `--button` must come last. Without it, ApiWar presses Enter in the last field.
- ApiWar waits up to 5 seconds for each field. If any field is missing or cannot be filled, for example because it is disabled, it is reported as not found and the form is not submitted.
- After submitting, ApiWar waits 2 seconds and for the page to load, then reads the address and the first visible error text. An error that appears later can be missed.
- If the button cannot be clicked within 30 seconds, the command returns the Playwright error message instead of a report.

[`InputAsync`](ApiWar.Infrastructure/Testing/Facades/WebTestFacade.cs) builds an [`InputResponseDto`](ApiWar.Application/Dtos/InputResponseDto.cs) with one [`InputFieldResultDto`](ApiWar.Application/Dtos/InputFieldResultDto.cs) for each field.

| Fields | Meaning | Report label |
|---|---|---|
| `Address` | URL from the command | `Sayfa adresi` |
| `Selector`, `Value` | Selector and value from the command | Shown as `<selector>: <value>` |
| `IsFound` | Whether the field was found and filled | `Bulundu` (`Evet` or `Hayır`) |
| `IsValid` | Whether the browser accepts the value under the field's own rules, such as an email format | `Geçerli` (`Evet` or `Hayır`, `Değerlendirilmedi` if the field was not filled) |
| `ValidationMessage` | Browser message for an invalid value | `Mesaj` (omitted if empty) |
| `FinalUrl` | Page address after submitting | `Gönderdikten sonraki adres` (`Belirtilmedi` if the form was not submitted) |
| `ErrorMessage` | First visible text in an element with `role="alert"`, a class name containing `error`, or the class `text-danger` | `Hata mesajı` (`Yok` if none) |

#### SQL Injection URL report

The [report helper](ApiWar.Application/Helpers/SqlInjectionUrlResponseDtoHelper.cs) displays three fields from [`SqlInjectionUrlResponseDto`](ApiWar.Application/Dtos/SqlInjectionUrlResponseDto.cs). The DTO also stores `OriginalUrl` and `PreparedUrl`, which the helper omits from the report.

| Report label | Field | Meaning |
|---|---|---|
| `Test adı` | `TestName` | Name of the check |
| `Test tamamlandı mı?` | `IsCompleted` | Whether the check finished |
| `Hata mesajı` | `ErrorMessage` | Preliminary assessment, including when the check found no indication of a problem |

**A completed check can still give an incorrect assessment.** The message alone cannot establish whether the application is vulnerable or safe.

## Reporting

Reports follow four steps.

1. The facade builds or receives a response DTO from [`ApiWar.Application/Dtos`](ApiWar.Application/Dtos) containing the available results.
2. The matching static helper in [`ApiWar.Application/Helpers`](ApiWar.Application/Helpers), such as [`EndpointResponseDtoHelper`](ApiWar.Application/Helpers/EndpointResponseDtoHelper.cs), turns the DTO into text with `PrepareString`.
3. [`DocsWriter`](ApiWar.Infrastructure/Reporting/DocsWriter.cs) returns the report text unchanged when [`ConsoleContext.FilePath`](ApiWar.Application/Contexts/ConsoleContext.cs) is unset. If a path is set, it also saves the report to a new TXT file. If writing fails, it returns the report with a warning.
4. The test method returns the text from `DocsWriter`. `ExecuteAsync` passes it to `CommandRouter`, and the prompt loop prints it.

Endpoint treats HTTP 4xx and 5xx responses as results. For example, a 404 appears in the report with `İstek başarılı mı? Hayır`. The same report is saved when a report path is set.

If an exception stops a command before it produces a report, the console displays an error and no report file is created. Load and Rate Limit can still produce a report when individual requests go unanswered.

Each of the 10 categories has a response DTO and a helper that formats the report in Turkish. Only SQL Injection Form still passes an empty DTO to its helper. See [Project status](#project-status) for the breakdown.

Reports are plain text. **Response bodies and the values typed into form fields are written unmasked.** Treat report files as sensitive if they contain passwords, tokens, or personal data.

Planned formats include JSON, Markdown, HTML, and SARIF. Each finding should identify the test category, endpoint, HTTP method, expected and observed behavior, response status, and timing. Reports should include masked evidence, risk and confidence levels, reproduction steps, and suggested remediation.

## Known limitations

- JWT commands use specific messages for configuration errors, timeouts, and connection failures. Other commands may show only an exception message. Load and Rate Limit omit the reason for each unanswered request.
- The console prints only text. There is no colored or tabular result view yet.
- HTTP requests time out after 50 seconds. Browser pages use default Playwright settings. Timeouts, headers, and credentials cannot be configured from the console. Only Load can use proxies.
- The report path, proxy list, and current JWT are held in memory only. Closing the console discards them.

## Architecture

[`Program.cs`](ApiWar.Console/Program.cs) builds the dependency injection container, resolves `ICommandRouter` once, and runs the prompt loop. [`CommandRouter`](ApiWar.Infrastructure/Commands/CommandRouter.cs) splits each line into a command name and a parameter string and looks up the handler for the command in a dictionary. For test commands, the facade picks the test method by command name, and the method reads its own arguments. The loop prints nonempty strings returned by the router.

```mermaid
flowchart TD
    Prompt["Program.cs prompt loop"] --> Router["CommandRouter"]
    Router -->|/yardim, /nasilkullanilir, /neyapar, /dosyayolu| Dispatcher["ConsoleCommandDispatcher"]
    Router -->|/proxyyukle, /proxytemizle| ProxyService["ProxyCommandService"]
    Router -->|Test commands| Factory["TestFacadeFactory"]
    Dispatcher -->|Sets report path| ConsoleCtx["ConsoleContext"]
    ProxyService -->|Loads or clears| ProxyCtx["ProxyContext"]
    Rotator["ProxyRotatorService"] -->|Reads| ProxyCtx
    Factory -->|Func delegate| Api["ApiTestFacade"]
    Factory -->|Func delegate| Web["WebTestFacade"]
    Api -->|Endpoint, Load, Rate Limit| Http["HttpClient"]
    Api -->|Authentication and Authorization| Jwt["JwtSession"]
    Web -->|Login, Session, Logout| Jwt
    Jwt --> Http
    Jwt -->|Stores token| WebCtx["WebContext"]
    Web -->|Reads or clears token| WebCtx
    Api -->|Load, Rate Limit| Load["LoadCheckService"]
    Api -->|Load| Rotator
    Web -->|Input, SQL Injection URL and Form| Chromium["Playwright Chromium"]
    Web -->|SQL Injection URL| SqlUrl["SqlInjectionUrlService"]
    Api -->|DTO| Helpers["ResponseDto helpers"]
    Web -->|DTO| Helpers
    Helpers -->|Report text| Writer["DocsWriter"]
    Writer -->|Reads path| ConsoleCtx
    Writer -->|Creates| File["New TXT file per test"]
    Api -.->|Report or error text| Router
    Web -.->|Report or error text| Router
```

### Dependency lifetimes

| Lifetime | Registrations |
|---|---|
| Singleton | `CommandRouter`, `ConsoleCommandDispatcher`, `ProxyCommandService`, `ProxyRotatorService`, `LoadCheckService`, `SqlInjectionUrlService`, `DocsWriter`, `TestFacadeFactory` |
| Singleton delegates | `Func<ApiTestFacade>` and `Func<WebTestFacade>` |
| Transient | `ApiTestFacade` and `WebTestFacade` |

[`TestFacadeFactory`](ApiWar.Infrastructure/Testing/Factories/TestFacadeFactory.cs) calls the matching delegate for each test command, so every test command gets a fresh facade from the container.

- `ApiTestFacade` receives [`ILoadCheckService`](ApiWar.Application/Testing/Services/ILoadCheckService.cs), [`IProxyRotatorService`](ApiWar.Application/Proxy/IProxyRotatorService.cs), and `IDocsWriter`.
- `WebTestFacade` receives [`ISqlInjectionUrlService`](ApiWar.Application/Testing/Services/ISqlInjectionUrlService.cs) and `IDocsWriter`.
- [`LoadCheckService`](ApiWar.Infrastructure/Testing/Services/LoadCheckService.cs) implements `ILoadCheckService.CreateControls(int count)` by allocating a `Task<RequestResult>[]` array of the requested length. `ApiTestFacade` starts the requests and collects their results.
- [`SqlInjectionUrlService`](ApiWar.Infrastructure/Testing/Services/SqlInjectionUrlService.cs) handles URL validation and preparation through `ISqlInjectionUrlService.CheckAndPrepare`. `WebTestFacade` assembles the report data.

Three static contexts hold state for the life of the console process.

| Context | State |
|---|---|
| [`ConsoleContext`](ApiWar.Application/Contexts/ConsoleContext.cs) | Optional report path |
| [`ProxyContext`](ApiWar.Application/Contexts/ProxyContext.cs) | Read-only proxy list |
| [`WebContext`](ApiWar.Application/Contexts/WebContext.cs) | The current [`JwtToken`](ApiWar.Domain/Models/JwtToken.cs), or `null` when signed out |

[`JwtSession`](ApiWar.Infrastructure/Testing/Services/JwtSession.cs) implements [`IWebSession`](ApiWar.Application/Testing/Services/IWebSession.cs) and associates the current token with its session. [`JwtTestException`](ApiWar.Application/Exceptions/JwtTestException.cs) carries JWT-specific errors to the console.

### Project responsibilities

| Project | Depends on | Responsibility |
|---|---|---|
| **ApiWar.Domain** | — | `Proxy` and `JwtToken` models |
| **ApiWar.Application** | Domain | Contracts, response DTOs, report helpers, custom exceptions, and the static contexts |
| **ApiWar.Infrastructure** | Application | Routing, test facades, the factory, HTTP and browser operations, list services, and the report writer |
| **ApiWar.Console** | Application, Infrastructure | Dependency registration, the prompt loop, and console commands such as help and `/dosyayolu` |

## Technology stack

| Component | Version or implementation |
|---|---|
| Runtime and language | .NET 10 (`net10.0`) and C# with nullable reference types |
| Terminal | Spectre.Console 0.57.2 |
| Dependency injection | Microsoft.Extensions.DependencyInjection 10.0.16 |
| Browser automation | Microsoft.Playwright 1.66.1 with Chromium |
| HTTP | `System.Net.Http.HttpClient` |
| Patterns | Layered architecture with Factory and Facade |
| Solution | [`ApiWar.slnx`](ApiWar.slnx) |

## Project structure

```text
ApiWar/
├── ApiWar.Application/
│   ├── Commands/
│   │   ├── ICommandRouter.cs
│   │   └── IConsoleCommandDispatcher.cs
│   ├── Contexts/
│   │   ├── ConsoleContext.cs
│   │   ├── ProxyContext.cs
│   │   └── WebContext.cs
│   ├── Dtos/
│   │   ├── AuthenticationAndAuthorizationResponseDto.cs
│   │   ├── EndpointResponseDto.cs
│   │   ├── InputFieldResultDto.cs
│   │   ├── InputResponseDto.cs
│   │   ├── LoadResponseDto.cs
│   │   ├── LoginResponseDto.cs
│   │   ├── LogoutResponseDto.cs
│   │   ├── RateLimitResponseDto.cs
│   │   ├── SessionResponseDto.cs
│   │   ├── SqlInjectionFormResponseDto.cs
│   │   └── SqlInjectionUrlResponseDto.cs
│   ├── Exceptions/
│   │   ├── InvalidHttpMethodException.cs
│   │   ├── InvalidUrlException.cs
│   │   ├── JwtTestException.cs
│   │   ├── MissingQueryParameterException.cs
│   │   └── RequestTimeoutException.cs
│   ├── Helpers/
│   │   └── <Category>ResponseDtoHelper.cs   # One helper per response DTO above
│   ├── Proxy/
│   │   ├── IProxyCommandService.cs
│   │   └── IProxyRotatorService.cs
│   ├── Reporting/
│   │   └── IDocsWriter.cs
│   ├── Testing/
│   │   ├── Facades/
│   │   │   └── ITestFacade.cs
│   │   ├── Factories/
│   │   │   └── ITestFacadeFactory.cs
│   │   └── Services/
│   │       ├── ILoadCheckService.cs
│   │       ├── ISqlInjectionUrlService.cs
│   │       ├── IWebSession.cs
│   │       └── RequestResult.cs
│   └── ApiWar.Application.csproj
│
├── ApiWar.Domain/
│   ├── Models/
│   │   ├── JwtToken.cs
│   │   └── Proxy.cs
│   └── ApiWar.Domain.csproj
│
├── ApiWar.Infrastructure/
│   ├── Commands/
│   │   └── CommandRouter.cs
│   ├── Proxy/
│   │   ├── ProxyCommandService.cs
│   │   └── ProxyRotatorService.cs
│   ├── Reporting/
│   │   └── DocsWriter.cs
│   ├── Testing/
│   │   ├── Facades/
│   │   │   ├── ApiTestFacade.cs
│   │   │   └── WebTestFacade.cs
│   │   ├── Factories/
│   │   │   └── TestFacadeFactory.cs
│   │   └── Services/
│   │       ├── JwtSession.cs
│   │       ├── LoadCheckService.cs
│   │       └── SqlInjectionUrlService.cs
│   └── ApiWar.Infrastructure.csproj
│
├── ApiWar.Console/
│   ├── Commands/
│   │   └── ConsoleCommandDispatcher.cs
│   ├── Program.cs
│   └── ApiWar.Console.csproj
│
├── .gitignore
├── ApiWar.slnx
└── README.md
```

## Planned scenario workflow

The Endpoint test currently collects a single response. The planned workflow compares an observed response with a baseline and reports differences in status, headers, body, size, timing, errors, throttling, or access decisions.

```mermaid
flowchart LR
    Target["Configure target"] --> Baseline["Collect baseline"]
    Baseline --> Scenario["Run test scenario"]
    Scenario --> Compare["Compare responses"]
    Compare --> Report["Report findings"]
```

## Roadmap

### Implemented

- [x] Create the four-project .NET 10 solution and the interactive Turkish console
- [x] Route slash commands through `CommandRouter`
- [x] Resolve transient facades through a singleton factory and two delegates
- [x] Load, clear, and rotate a proxy list in memory
- [x] Send endpoint requests and build `EndpointResponseDto`
- [x] Report authentication and authorization outcomes separately
- [x] Store the active JWT in memory and report Login, Session, and Logout results
- [x] Allocate the task array in `LoadCheckService` and manage Load and Rate Limit requests in `ApiTestFacade`
- [x] Measure the success rate and response times in Load
- [x] Route Load requests through the proxy list
- [x] Keep Load and Rate Limit running when a request gets no response
- [x] Detect throttling and measure the average response time in Rate Limit
- [x] Use Playwright for the three browser-based Web commands
- [x] Fill and submit forms in Input, and report field validity, the final address, and the page error
- [x] Add a response DTO and a report helper for every test category
- [x] Handle invalid URLs and JWT configuration errors with `InvalidUrlException` and `JwtTestException`
- [x] Require a query parameter in SQL Injection URL with `MissingQueryParameterException`
- [x] Report completion status and a preliminary assessment for SQL Injection URL
- [x] Report malformed HTTP methods and timeouts with `InvalidHttpMethodException` and `RequestTimeoutException`
- [x] Set a session report folder with `/dosyayolu` and save each report to a new dated TXT file
- [x] Define result fields for all response DTOs and format every report with Turkish labels
- [x] List all test commands in `/nasilkullanilir`
- [x] Catch test errors and show them without closing the application
- [x] Print test reports in the console

### Remaining work

- [ ] Accept URL arguments for Session and Logout
- [ ] Verify JWT report outcomes with automated tests
- [ ] Validate the accuracy of SQL Injection URL assessments
- [ ] Complete SQL Injection Form and replace its placeholder report
- [ ] Route the other tests through the proxy list and support proxy credentials
- [ ] Add reusable target configuration, request limits, and timeouts
- [ ] Compare responses against a baseline
- [ ] Add structured report formats and mask sensitive values
- [ ] Support OpenAPI document import
- [ ] Add unit and integration tests
- [ ] Add CI/CD integration
- [ ] Prepare .NET global tool packaging and publication

## Development

### Build

```bash
dotnet build ApiWar.slnx
dotnet build ApiWar.slnx --configuration Release
```

The repository does not contain test projects yet.

### Conventions

- Keep domain models in `ApiWar.Domain`, contracts, DTOs, and helpers in `ApiWar.Application`, technical implementations in `ApiWar.Infrastructure`, and terminal interaction in `ApiWar.Console`.
- When you add a test category, add its DTO and helper, write the helper output through `IDocsWriter`, and document the command in `/nasilkullanilir` and in this README.
- Keep user-facing messages in Turkish.

### Branch workflow

Each change is made on its own branch, such as `feature/<topic>` or `docs/<topic>`. The branch is pushed, merged into `main` with a merge commit, and then deleted locally and on GitHub.

## Contributing

Contributions, bug reports, and feature suggestions are welcome.

1. Fork the repository and create a feature branch.
2. Implement the change and add tests for any new behavior.
3. Verify that the solution builds.
4. Commit your changes and open a pull request.

Describe the affected test category, expected behavior, and any request traffic or data changes introduced by your contribution.

## Responsible use

Use ApiWar only against systems you own or have explicit permission to test.

Before testing, agree on the permitted targets, operations, test accounts, and traffic limits.

---

<div align="center">

Built with **.NET 10**, **C#**, **Spectre.Console**, and **Playwright**.

</div>
