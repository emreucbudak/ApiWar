<div align="center">

# ApiWar

### A modular command-line toolkit for API and web application testing

ApiWar is being developed to evaluate authentication, access control, resilience, input validation, and security behavior through repeatable test scenarios.

<br />

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![CSharp](https://img.shields.io/badge/Language-C%23-512BD4)
![CLI](https://img.shields.io/badge/Interface-Spectre.Console-00A4EF)
![Architecture](https://img.shields.io/badge/Architecture-Layered-2496ED)
![Status](https://img.shields.io/badge/Status-Early_Development-orange)

</div>

---

## Overview

**ApiWar** is a .NET command-line project for testing APIs and web applications.

The project aims to turn common security and resilience checks into configurable, repeatable scenarios. Its intended scope includes authentication, authorization, rate limiting, endpoint behavior, form handling, session management, and input validation.

The solution uses **.NET 10**, **C#**, and **Spectre.Console**. Its four projects separate the console, application contracts, domain models, and infrastructure.

[Getting started](#getting-started) · [Console commands](#interactive-usage) · [Test categories](#test-categories) · [Architecture](#architecture) · [Roadmap](#roadmap)

---

## Project status

ApiWar is in **early development**. **Endpoint** is the first implemented test. The console recognizes eight other test categories and routes them to empty methods.

| Feature | Current behavior |
|---|---|
| Console | Accepts slash commands at the `ApiWar =>` prompt and displays help in Turkish. |
| Endpoint | Sends an HTTP request, measures elapsed time, and returns an `EndpointResponseDto`. |
| Local proxy list | Loads and clears an in-memory list. A separate service selects entries in sequence. Endpoint requests do not use this list. |
| Reporting | `IDocsWriter` defines the contract. `DocsWriter` does not generate reports yet. |

---

## Test categories

### API testing

| Category | Scope | Status |
|---|---|---|
| **Endpoint** | Send an HTTP request and collect response details | **Implemented** |
| **Authentication** | Evaluate authentication behavior | Planned |
| **Load** | Measure response behavior under load | Planned |
| **Rate Limit** | Evaluate throttling responses | Planned |

#### Endpoint response

[`ApiTestFacade.EndpointAsync`](ApiWar.Infrastructure/Testing/Facades/ApiTestFacade.cs) accepts a full URL, an HTTP method, and an optional dictionary of string values. When supplied, the dictionary becomes the JSON request body. The console passes only the URL and method.

The method returns an [`EndpointResponseDto`](ApiWar.Application/Dtos/EndpointResponseDto.cs) for HTTP responses, including 4xx and 5xx responses.

| Fields | Meaning |
|---|---|
| `Address`, `Method` | URL and HTTP method supplied by the caller |
| `StatusCode`, `IsSuccessStatusCode` | Numeric HTTP status and whether it is in the 200–299 range |
| `ResponseTimeMs` | Elapsed time in milliseconds for `SendAsync`, including response buffering |
| `ContentType`, `ResponseBody` | Content-Type header when present and the response body as text |

### Web testing

| Category | Scope | Status |
|---|---|---|
| **Form** | Evaluate form submission and validation | Planned |
| **Login** | Evaluate login responses and workflows | Planned |
| **Input** | Check how applications handle missing or malformed input | Planned |
| **Session** | Evaluate session handling and lifecycle | Planned |
| **SQL Injection** | Check input handling in authorized test environments | Planned |

---

## Architecture

[`Program.cs`](ApiWar.Console/Program.cs) registers the router, console dispatcher, proxy services, and test facade factory as singletons using Microsoft.Extensions.DependencyInjection. It resolves `ICommandRouter` once before entering the input loop.

```mermaid
flowchart TD
    Prompt["ApiWar.Console"] --> Router["CommandRouter"]
    Router -->|Help and usage| Dispatcher["ConsoleCommandDispatcher"]
    Router -->|Local list commands| Service["ProxyCommandService"]
    Router -->|API and Web commands| Factory["TestFacadeFactory"]
    Factory -->|api| Api["ApiTestFacade"]
    Factory -->|web| Web["WebTestFacade"]
    Api -->|EndpointAsync| Response["EndpointResponseDto"]
    Service -->|Loads or clears| Context["ProxyContext"]
    Rotator["ProxyRotatorService"] -->|Reads| Context
```

### Project responsibilities

| Project | Responsibility |
|---|---|
| **ApiWar.Console** | Registers dependencies, reads commands, handles help text, and prints results |
| **ApiWar.Application** | Defines interfaces, response DTOs, and the in-memory `ProxyContext` |
| **ApiWar.Domain** | Defines domain models, including `Proxy` |
| **ApiWar.Infrastructure** | Implements routing, the test factory and facades, proxy services, and the reporting stub |

### Execution flow

1. The console reads a line and calls `ICommandRouter.RouteAsync`.
2. [`CommandRouter`](ApiWar.Infrastructure/Commands/CommandRouter.cs) separates the command from its parameters and looks up the route.
3. Help commands go to `ConsoleCommandDispatcher`. Local list commands go directly to `ProxyCommandService`.
4. For `/api` and `/web`, `TestFacadeFactory` creates the matching facade. Its `ExecuteAsync` method selects the test and validates the input.
5. The console prints any nonempty message returned by the router and displays the prompt again.

---

## Technology stack

| Category | Technologies |
|---|---|
| **Runtime** | .NET 10 |
| **Language** | C# |
| **Application type** | Interactive console application |
| **Terminal interface** | Spectre.Console 0.57.2 |
| **Dependency injection** | Microsoft.Extensions.DependencyInjection 10.0.16 |
| **Architecture** | Layered project structure |
| **Design patterns** | Factory, Facade |
| **Execution contracts** | Synchronous console commands and asynchronous routing, file reads, and HTTP requests |
| **Solution format** | `.slnx` |

---

## Project structure

```text
ApiWar/
├── ApiWar.Application/
│   ├── Commands/
│   │   ├── ICommandRouter.cs
│   │   └── IConsoleCommandDispatcher.cs
│   ├── Contexts/
│   │   └── ProxyContext.cs
│   ├── Dtos/
│   │   ├── EndpointResponseDto.cs
│   │   └── FormResponseDto.cs
│   ├── Proxy/
│   │   ├── IProxyCommandService.cs
│   │   └── IProxyRotatorService.cs
│   ├── Reporting/
│   │   └── IDocsWriter.cs
│   ├── Testing/
│   │   ├── Facades/
│   │   │   └── ITestFacade.cs
│   │   └── Factories/
│   │       └── ITestFacadeFactory.cs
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
│   │   └── Factories/
│   │       └── TestFacadeFactory.cs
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

The solution contains **four projects**. `ApiWar.Console` is the executable.

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- An interactive terminal

Check the installed SDK version with `dotnet --version`. The project targets `net10.0`.

### Clone the repository

```bash
git clone https://github.com/emreucbudak/ApiWar.git
cd ApiWar
```

### Restore dependencies

```bash
dotnet restore ApiWar.slnx
```

### Build the solution

```bash
dotnet build ApiWar.slnx
```

### Run the application

```bash
dotnet run --project ApiWar.Console/ApiWar.Console.csproj
```

---

## Interactive usage

After the Turkish welcome message, type a command at the `ApiWar =>` prompt and press **Enter**. Start with `/yardim` for help. Press **Ctrl+C** to exit.

| Command | Behavior |
|---|---|
| `/yardim` | Show the help menu. |
| `/nasilkullanilir` | Show usage notes and examples. |
| `/neyapar` | Describe the purpose of ApiWar. |
| `/api endpoint <url> <method>` | Send an HTTP request to the specified URL. |
| `/api <category>` | Select another [API category](#api-testing). These methods are currently empty. |
| `/web <category>` | Select a Web category. All Web test methods are currently empty. |
| `/proxyyukle <file-path>` | Load a list from a local file into memory. |
| `/proxytemizle` | Clear the in-memory list and preserve the source file. |

### Endpoint example

If you run a local development API with a health endpoint, substitute its URL in the example below. Only send requests to systems you own or have permission to test.

```text
ApiWar => /api endpoint http://localhost:5000/health GET
```

**This command sends a real HTTP request.** When the request completes, `ExecuteAsync` returns an empty string. The console displays the prompt again without printing the [response DTO](#endpoint-response).

---

## Planned scenario workflow

The planned workflow compares a baseline response with responses from controlled variations.

```mermaid
flowchart LR
    Target["Configure Target"] --> Baseline["Send Baseline Request"]
    Baseline --> Scenario["Apply Test Scenario"]
    Scenario --> Execute["Execute Modified Request"]
    Execute --> Compare["Compare Responses"]
    Compare --> Report["Generate Findings"]
```

### Planned comparison signals

- HTTP status codes
- Response headers
- Response bodies
- Response size
- Response time
- Error details
- Rate limit information
- Differences between authentication and authorization contexts

Findings should include enough context to reproduce and review the observed behavior.

The current endpoint method collects a single response. Automated comparisons and findings are on the [roadmap](#roadmap).

---

## Reporting

`DocsWriter` implements `IDocsWriter`, but `WriteReport` currently returns a completed task without producing a report. Planned formats include console output, JSON, Markdown, HTML, and SARIF.

### Planned finding details

- Finding title and description
- Test category
- Affected endpoint and HTTP method
- Expected and observed behavior
- Response status and timing
- Risk and confidence levels
- Masked request and response evidence
- Reproduction steps
- Suggested remediation

---

## Roadmap

- [x] Create the .NET 10 solution
- [x] Separate Console, Application, Domain, and Infrastructure into four projects
- [x] Build the interactive console with slash commands and Turkish help
- [x] Register services with dependency injection and route commands through `CommandRouter`
- [x] Select API and Web facades through `TestFacadeFactory`
- [x] Implement local list management and in-memory proxy selection
- [x] Send endpoint requests and return `EndpointResponseDto` with status, timing, and response content
- [x] Define the reporting contract
- [ ] Display endpoint results in the console
- [ ] Add reusable target configuration
- [ ] Implement the remaining API tests
- [ ] Implement Web tests
- [ ] Add configurable request limits and timeouts
- [ ] Add baseline response comparison
- [ ] Implement report generation
- [ ] Add sensitive value masking
- [ ] Support OpenAPI document import
- [ ] Add unit and integration tests
- [ ] Add CI/CD integration
- [ ] Prepare .NET global tool packaging and publication

---

## Development

### Release build

```bash
dotnet build ApiWar.slnx --configuration Release
```

The repository does not currently contain automated test projects.

Keep domain models in `ApiWar.Domain`, contracts and DTOs in `ApiWar.Application`, technical implementations in `ApiWar.Infrastructure`, and terminal interaction in `ApiWar.Console`.

---

## Contributing

Contributions, bug reports, and feature suggestions are welcome.

1. Fork the repository.
2. Create a feature branch.

```bash
git checkout -b feature/your-feature-name
```

3. Implement your changes.
4. Verify that the solution builds.
5. Add relevant tests when introducing executable test behavior.
6. Commit your changes and open a pull request.

Describe the affected test category, expected behavior, and any request traffic or data changes introduced by your contribution.

---

## Responsible use

Use ApiWar only against systems you own or have explicit permission to test.

Before testing, agree on the permitted targets, operations, test accounts, and traffic limits.

---

<div align="center">

Built with **.NET 10**, **C#**, and **Spectre.Console**.

**ApiWar — Explore how your APIs and web applications behave under unexpected conditions.**

</div>
