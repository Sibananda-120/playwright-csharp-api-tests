# Playwright API Test Automation — C# / NUnit

[![CI](https://github.com/Sibananda-120/playwright-csharp-api-tests/actions/workflows/ci.yml/badge.svg)](https://github.com/Sibananda-120/playwright-csharp-api-tests/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet)](https://dotnet.microsoft.com/)
[![Playwright](https://img.shields.io/badge/Playwright-1.44-green)](https://playwright.dev/dotnet/)
[![NUnit](https://img.shields.io/badge/NUnit-4.1-orange)](https://nunit.org/)

A production-quality REST API test automation framework built with **Microsoft Playwright**, **C#**, **NUnit**, and **FluentAssertions** — integrated into both **GitHub Actions** and **Azure DevOps** CI/CD pipelines.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Test Runner | NUnit 4.1 |
| API Automation | Microsoft Playwright 1.44 (C#) |
| Assertions | FluentAssertions 6.12 |
| Serialisation | Newtonsoft.Json |
| CI/CD | GitHub Actions + Azure DevOps Pipelines |
| Target | .NET 8.0 |

---

## Project Structure

```
PlaywrightApiTests/
├── Fixtures/
│   └── ApiTestBase.cs          # Shared Playwright setup/teardown (OneTimeSetUp)
├── Helpers/
│   ├── ApiClient.cs            # Typed wrapper: GET/POST/PUT/PATCH/DELETE
│   └── ResponseAssertions.cs   # Reusable assertion helpers (status, schema, content-type)
├── Models/
│   └── ApiModels.cs            # Strongly-typed POCOs: Post, User, Comment, Todo
├── Tests/
│   ├── PostsApiTests.cs        # 12 tests — CRUD, schema, filter, edge cases
│   ├── UsersApiTests.cs        # 7 tests  — schema, nested resources, email validation
│   ├── CommentsApiTests.cs     # 8 tests  — list, filter, schema, range validation
│   ├── TodosApiTests.cs        # 8 tests  — completion status, filter, cross-field
│   ├── AuthAndHeadersTests.cs  # 6 tests  — headers, content-type, response time SLA
│   └── EndToEndWorkflowTests.cs# 5 tests  — chained CRUD, parallel requests, integrity
.github/
├── workflows/
│   ├── ci.yml                  # GitHub Actions — per-category parallel jobs
│   └── azure-pipelines.yml     # Azure DevOps — staged Build → Test → FullSuite
```

**Total: 46 automated test cases across 6 test suites.**

---

## Test Categories

| Category | Tests | What's covered |
|---|---|---|
| `Posts` | 12 | CRUD lifecycle, schema validation, filter by userId, 404 handling |
| `Users` | 7 | Schema, nested resources (/users/{id}/posts), email format |
| `Comments` | 8 | List, filter by postId, email validation, range checks |
| `Todos` | 8 | Completion status filter, userId filter, dataset integrity |
| `Security` | 6 | Content-Type, server headers, custom headers, response time SLA |
| `E2E` | 5 | Full CRUD chain, user→post→comment chain, parallel requests, cross-resource integrity |

---

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- PowerShell (for Playwright browser install)

### Setup

```bash
# Clone the repo
git clone https://github.com/Sibananda-120/playwright-csharp-api-tests.git
cd playwright-csharp-api-tests

# Restore packages
dotnet restore PlaywrightApiTests/PlaywrightApiTests.csproj

# Install Playwright browsers
dotnet build PlaywrightApiTests/PlaywrightApiTests.csproj --configuration Release
pwsh PlaywrightApiTests/bin/Release/net8.0/playwright.ps1 install chromium
```

### Running Tests

```bash
# Run all tests
dotnet test PlaywrightApiTests/PlaywrightApiTests.csproj

# Run specific category
dotnet test --filter "Category=Posts"
dotnet test --filter "Category=E2E"
dotnet test --filter "Category=Security"

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run with TRX report
dotnet test --logger "trx;LogFileName=results.trx" --results-directory ./TestResults
```

---

## CI/CD Integration

### GitHub Actions
Runs on every push to `main`/`develop` and on pull requests.  
Each test category runs as a **separate parallel job** — fast feedback, isolated failures.

### Azure DevOps
Three-stage pipeline:
1. **Build** — restore, build, install browsers
2. **Test** — Posts / Users / E2E / Security run as parallel jobs
3. **FullSuite** — complete run with code coverage report

Pipeline config: `.github/workflows/azure-pipelines.yml`

---

## Design Decisions

- **`ApiTestBase`** — shared `OneTimeSetUp` keeps Playwright context initialisation DRY across all 46 tests
- **`ApiClient`** — typed wrapper around `IAPIRequestContext` prevents raw Playwright calls from leaking into test logic
- **`ResponseAssertions`** — centralised assertion helpers mean individual tests express intent, not plumbing
- **FluentAssertions** — readable failure messages that describe *why* a test failed, not just *what* value was wrong
- **`[Category]` attributes** — enables surgical CI filtering; run Posts-only on PR, full suite nightly

---

## Author

**Sibananda Patra**  
Full-Stack Developer & Test Automation Engineer  
[github.com/Sibananda-120](https://github.com/Sibananda-120) · [linkedin.com/in/sibananda-patra-5244a528a](https://linkedin.com/in/sibananda-patra-5244a528a)
