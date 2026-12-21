<div align="center">

# ApiWar

### A modular command-line toolkit for API and web application testing

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![CSharp](https://img.shields.io/badge/Language-C%23-512BD4)
![CLI](https://img.shields.io/badge/Interface-Spectre.Console-00A4EF)
![Architecture](https://img.shields.io/badge/Architecture-Layered-2496ED)
![Status](https://img.shields.io/badge/Status-Early_Development-orange)
![Playwright](https://img.shields.io/badge/Playwright-1.66.1-2EAD33)

[Getting started](#getting-started) · [Commands](#interactive-usage) · [Test categories](#test-categories) · [Architecture](#architecture) · [Roadmap](#roadmap)

</div>

## Overview

ApiWar is a .NET 10 console application for testing APIs and web applications. It accepts slash commands and displays help in Turkish. The project is in early development.

## Project status

ApiWar recognizes **10 test categories** across two facades. The four API commands and six Web commands have different effects.

| Current behavior | Report content | Categories |
|---|---|---|
| Sends an HTTP request and builds a response DTO | Formatted Turkish endpoint report | Endpoint |
| Sends an HTTP POST without evaluating the response | Placeholder text | Authentication and Authorization |
| Opens headless Chromium and navigates to the supplied address | Placeholder text | Login, Input |
| Starts and closes headless Chromium without opening a page | Placeholder text | Session, Logout, SQL Injection URL, SQL Injection Form |
| Sends no requests | Placeholder text | Load, Rate Limit |

**The console does not yet display test results.** Every test writes its result to the [session report file](#session-report-file) set with `/dosyayolu`. Only the Endpoint report contains real data. The other helpers return the fixed text `Deneme`. A return to the `ApiWar =>` prompt tells you the command finished. It does not indicate whether a test passed.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git, and an interactive terminal
- PowerShell (`pwsh`) for the Chromium installation step if you plan to run Login, Session, or Logout

### Clone and build

Run the following commands from a directory where you want to keep the repository.

```bash
git clone https://github.com/emreucbudak/ApiWar.git
cd ApiWar
dotnet restore ApiWar.slnx
dotnet build ApiWar.slnx --no-restore
```

### Install Chromium for browser commands

You can skip this step for API commands and console help. The build produces a Playwright script in the console output directory. From the repository root, run it to install the Chromium version that matches the Playwright package.

```powershell
pwsh ./ApiWar.Console/bin/Debug/net10.0/playwright.ps1 install chromium
```

If you built in Release mode, replace `Debug` with `Release`. After a Playwright upgrade, you may need to repeat this step. See the [Playwright .NET browser installation guide](https://playwright.dev/dotnet/docs/browsers#install-browsers).

### Run the application

```bash
dotnet run --project ApiWar.Console/ApiWar.Console.csproj
```

## Interactive usage

At the `ApiWar =>` prompt, enter `/yardim` and press **Enter**. Use **Ctrl+C** to exit. The commands below run inside the application.

| Command | Behavior |
|---|---|
| `/yardim` | Show the help menu. |
| `/nasilkullanilir` | Show usage notes and examples. |
| `/neyapar` | Describe the purpose of ApiWar. |
| `/dosyayolu <file-path>` | Set the TXT file that receives test reports for this session. |
| `/proxyyukle <file-path>` | Load a local list into memory. |
| `/proxytemizle` | Clear the in-memory list and leave the source file unchanged. |

The [API](#api-testing) and [Web](#web-testing) tables list the full command syntax. Replace each placeholder, including its angle brackets, with the corresponding value.

### Endpoint example

Use a local development API you control. If its health endpoint listens at `http://localhost:5000/health`, enter the following command.

```text
/api endpoint http://localhost:5000/health GET
```

This sends a real request. The console prints nothing for test commands. If you set a report file first, the result is appended to it.

```text
/dosyayolu raporlar/oturum
/api endpoint http://localhost:5000/health GET
```

The file `raporlar/oturum.txt` then contains a report like the following.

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

The numbers and body depend on your server. `ExecuteAsync` discards the returned [endpoint response](#endpoint-response) after the report is written.

### Session report file

`/dosyayolu <file-path>` stores the path in [`ConsoleContext.FilePath`](ApiWar.Application/Contexts/ConsoleContext.cs) for the current session.

- The path can be relative to the working directory or absolute. Surrounding quotes are removed.
- If the path does not end in `.txt`, ApiWar adds the extension.
- An existing directory or a path ending in a separator is rejected with a usage message.
- [`DocsWriter`](ApiWar.Infrastructure/Reporting/DocsWriter.cs) creates missing directories and appends each report followed by a newline. Existing content is kept.
- If no path is set, reports are silently discarded.

The path is not saved between runs. Set it again each time you start ApiWar.

## Test categories

### API testing

[`ApiTestFacade`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) handles four categories. **Endpoint and Authentication send real HTTP requests.** Use only systems you own or have explicit permission to test.

| Category | Command | Current behavior |
|---|---|---|
| **Endpoint** | `/api endpoint <url> <method>` | **Implemented.** Sends the request, returns `EndpointResponseDto`, and writes a formatted report. |
| **Authentication and Authorization** | `/api authentication <authentication-url> <authorization-url>` | Requires both URLs. Sends a POST to the first URL only. The response and access permissions remain unchecked. Writes placeholder text. |
| **Load** | `/api load <request-count>` | Accepts a positive integer. Sends no requests and writes placeholder text. |
| **Rate Limit** | `/api rate limit <client-count>` | Accepts a positive integer. Creates no clients, sends no requests, and writes placeholder text. |

Both HTTP methods accept an optional `Dictionary<string, string>` in C# and serialize it as JSON when supplied. The console passes no dictionary, so its requests have no JSON body.

#### Endpoint response

[`EndpointAsync`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) returns an [`EndpointResponseDto`](ApiWar.Application/Dtos/EndpointResponseDto.cs) for HTTP responses, including 4xx and 5xx responses.

| Fields | Meaning |
|---|---|
| `Address`, `Method` | URL and HTTP method supplied by the caller |
| `StatusCode`, `IsSuccessStatusCode` | Numeric HTTP status and whether it is in the 200–299 range |
| `ResponseTimeMs` | Elapsed time in milliseconds for `SendAsync`, including response buffering |
| `ContentType`, `ResponseBody` | Content-Type header when present and the response body as text |

### Web testing

[`WebTestFacade`](ApiWar.Infrastructure/Testing/Facades/WebTestFacade.cs) handles six categories. Each command launches its own headless Chromium instance through Playwright and closes it when the method returns. Commands do not share a browser session. [`WebContext`](ApiWar.Application/Contexts/WebContext.cs) is an empty static class. All six commands write placeholder text to the report file.

| Category | Command | Current behavior |
|---|---|---|
| **Login** | `/web login <address>` | Opens the address in a new page. No sign-in occurs. |
| **Input** | `/web input <address>` | Opens the address in a new page. No input checks run. |
| **Session** | `/web session` | Starts and closes Chromium. No session checks run. |
| **Logout** | `/web logout` | Starts and closes Chromium. No sign-out occurs. |
| **SQL Injection URL** | `/web sql injection url <url>` | Accepts a URL. Starts and closes Chromium without opening the URL. |
| **SQL Injection Form** | `/web sql injection form <url>` | Accepts a URL. Starts and closes Chromium without opening the URL. |

The current `/nasilkullanilir` example omits the address for `/web input`. The parser requires it even though the method is empty.

## Architecture

[`Program.cs`](ApiWar.Console/Program.cs) builds the dependency injection container and resolves `ICommandRouter` once. Each line of input goes to [`CommandRouter`](ApiWar.Infrastructure/Commands/CommandRouter.cs), which separates the command name from its arguments.

```mermaid
flowchart TD
    Console["ApiWar.Console"] --> Router["CommandRouter"]
    Router -->|Help| Dispatcher["ConsoleCommandDispatcher"]
    Router -->|Local list| Service["ProxyCommandService"]
    Router -->|API or Web| Factory["TestFacadeFactory"]
    Factory -->|API delegate| Api["ApiTestFacade"]
    Factory -->|Web delegate| Web["WebTestFacade"]
    Api -->|Endpoint| Response["EndpointResponseDto"]
    Api -->|Authentication| Post["HTTP POST"]
    Api -.->|Injected dependency| Load["LoadCheckService stub"]
    Web -->|All six commands| Chromium["Playwright Chromium"]
    Api -->|Report text| Helpers["ResponseDto helpers"]
    Web -->|Report text| Helpers
    Helpers --> Writer["DocsWriter"]
    Writer -->|Appends| File["Session TXT file"]
    Dispatcher -->|/dosyayolu| ConsoleCtx["ConsoleContext"]
    Writer -->|Reads path| ConsoleCtx
    Service -->|Loads or clears| Context["ProxyContext"]
    Rotator["ProxyRotatorService"] -->|Reads| Context
```

### Dependency lifetimes

| Lifetime | Registrations |
|---|---|
| Singleton | `CommandRouter`, `ConsoleCommandDispatcher`, `ProxyCommandService`, `ProxyRotatorService`, `LoadCheckService`, `DocsWriter`, `TestFacadeFactory` |
| Singleton delegates | `Func<ApiTestFacade>` and `Func<WebTestFacade>` |
| Transient | `ApiTestFacade` and `WebTestFacade` |

[`TestFacadeFactory`](ApiWar.Infrastructure/Testing/Factories/TestFacadeFactory.cs) invokes the matching delegate for each API or Web command. The delegate resolves a fresh facade from the container. The console prints only nonempty strings returned by the router.

The container injects [`ILoadCheckService`](ApiWar.Application/Testing/Services/ILoadCheckService.cs) and [`IDocsWriter`](ApiWar.Application/Reporting/IDocsWriter.cs) into `ApiTestFacade`, and `IDocsWriter` into `WebTestFacade`. `ILoadCheckService` declares a `CreateControls` method, and [`LoadCheckService`](ApiWar.Infrastructure/Testing/Services/LoadCheckService.cs) returns a completed task. Neither Load nor Rate Limit calls the service yet.

Each test category has a response DTO in `ApiWar.Application/Dtos` and a static `...ResponseDtoHelper.PrepareString` method in `ApiWar.Application/Helpers`. Facades pass the DTO to its helper and send the resulting text to `DocsWriter`. Only `EndpointResponseDto` has fields. The other nine records are empty.

The local list lives in [`ProxyContext`](ApiWar.Application/Contexts/ProxyContext.cs). The rotation service can select entries in memory. The HTTP and browser methods do not use the list.

### Project responsibilities

| Project | Responsibility |
|---|---|
| **ApiWar.Console** | Registers dependencies, reads input, handles help and report path commands, and prints messages |
| **ApiWar.Application** | Defines contracts, response DTOs, report helpers, `ProxyContext`, `ConsoleContext`, and the `WebContext` placeholder |
| **ApiWar.Domain** | Defines domain models, including `Proxy` |
| **ApiWar.Infrastructure** | Implements routing, test facades, the factory, HTTP and browser operations, and service classes |

## Technology stack

| Component | Version or implementation |
|---|---|
| Runtime and language | .NET 10 (`net10.0`) and C# |
| Terminal | Spectre.Console 0.57.2 |
| Dependency injection | Microsoft.Extensions.DependencyInjection 10.0.16 |
| Browser automation | Microsoft.Playwright 1.66.1 with Chromium |
| HTTP | `System.Net.Http.HttpClient` |
| Architecture | Four projects using the Factory and Facade patterns |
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
│   │   ├── EndpointResponseDto.cs
│   │   └── ...ResponseDto.cs          # One record per test category
│   ├── Helpers/
│   │   ├── EndpointResponseDtoHelper.cs
│   │   └── ...ResponseDtoHelper.cs    # One report helper per test category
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
│   │       └── ILoadCheckService.cs
│   └── ApiWar.Application.csproj
│
├── ApiWar.Domain/
│   ├── Models/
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
│   │       └── LoadCheckService.cs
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

The current endpoint method collects one response. The planned workflow compares an observed response with a baseline, then reports differences in status, headers, body, size, timing, errors, throttling, or access decisions.

```mermaid
flowchart LR
    Target["Configure target"] --> Baseline["Collect baseline"]
    Baseline --> Scenario["Run test scenario"]
    Scenario --> Compare["Compare responses"]
    Compare --> Report["Report findings"]
```

## Reporting

[`DocsWriter`](ApiWar.Infrastructure/Reporting/DocsWriter.cs) implements [`IDocsWriter`](ApiWar.Application/Reporting/IDocsWriter.cs). Its `WriteReport(string text)` method appends plain text to the [session report file](#session-report-file). The text comes from the per-category helpers. [`EndpointResponseDtoHelper`](ApiWar.Application/Helpers/EndpointResponseDtoHelper.cs) produces a report with an `=== ApiWar Endpoint Testi ===` heading and Turkish field labels. The other helpers return `Deneme` until their tests collect data.

Sensitive values in response bodies are written unmasked. Store report files accordingly.

Planned formats include console output, JSON, Markdown, HTML, and SARIF. Each finding should identify the test category, endpoint, HTTP method, expected and observed behavior, response status, and timing. Reports should include masked evidence, risk and confidence levels, reproduction steps, and suggested remediation.

## Roadmap

### Implemented

- [x] Create the four-project .NET 10 solution and interactive Turkish console
- [x] Route slash commands through `CommandRouter`
- [x] Resolve transient facades through a singleton factory and two delegates
- [x] Implement local list management and in-memory proxy selection
- [x] Send endpoint requests and return `EndpointResponseDto`
- [x] Add the authentication POST request
- [x] Register the `ILoadCheckService` and `LoadCheckService` placeholders
- [x] Add `WebContext` and separate Login, Session, and Logout commands
- [x] Add Playwright and initialize Chromium in those three commands
- [x] Define the reporting contract
- [x] Add response DTOs and report helpers for every test category
- [x] Set a session report path with `/dosyayolu` and append test reports to a TXT file
- [x] Format the endpoint report with Turkish labels
- [x] Navigate to the supplied address in Login and Input

### Remaining work

- [ ] Display test results in the console
- [ ] Fill the remaining response DTOs and replace the placeholder helper text
- [ ] Evaluate authentication responses and expected authorization outcomes
- [ ] Implement session state management and verify login, navigation, and logout behavior
- [ ] Implement Web input checks and the remaining Web tests
- [ ] Implement Load and Rate Limit checks
- [ ] Add reusable target configuration, request limits, and timeouts
- [ ] Compare responses against a baseline
- [ ] Add structured report formats and mask sensitive values
- [ ] Support OpenAPI document import
- [ ] Add unit and integration tests
- [ ] Add CI/CD integration
- [ ] Prepare .NET global tool packaging and publication

## Development

### Release build

```bash
dotnet build ApiWar.slnx --configuration Release
```

The repository does not currently contain automated test projects.

Keep domain models in `ApiWar.Domain`, contracts and DTOs in `ApiWar.Application`, technical implementations in `ApiWar.Infrastructure`, and terminal interaction in `ApiWar.Console`.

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
