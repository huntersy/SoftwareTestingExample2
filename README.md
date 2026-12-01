# SoftwareTestingExample2 — SauceDemo Playwright NUnit Framework

A C# end-to-end UI automation framework built with .NET 8, Microsoft Playwright, NUnit, and the Page Object Model (POM). The project demonstrates maintainable test architecture, reusable page abstractions, automated regression coverage, and CI execution with GitHub Actions.

- **Application under test:** https://www.saucedemo.com/
- **Framework:** Playwright .NET 1.64.1, NUnit 3.14.0
- **Test coverage:** 40 UI tests across 8 test classes
- **Browser:** Chromium
- **Execution:** Sequential tests with isolated browser contexts
- **CI:** GitHub Actions smoke and full-regression workflows

## Test accounts

| Username | Password | Expected behavior |
|---|---|---|
| `standard_user` | `secret_sauce` | Normal inventory, cart, and checkout flows |
| `locked_out_user` | `secret_sauce` | Login is blocked with an explanatory message |

SauceDemo provides seeded test accounts. This project does not create customer accounts, call registration endpoints, or depend on account-provisioning APIs.

## Test coverage

The suite contains 40 automated UI tests organized by application feature.

| Test class | Tests | Coverage |
|---|---:|---|
| HomePageTests | 5 | Inventory access, page heading, catalog count, URL, initial cart badge |
| ProductSearchTests | 8 | Catalog content, product data, descriptions, prices, images, and controls |
| ProductDetailsTests | 4 | Product name, description, price, and return navigation |
| ProductFilterTests | 4 | Product sorting by name and price in both directions |
| ShoppingCartTests | 8 | Add/remove items, cart badge, contents, price, quantity, multiple items, navigation |
| LoginTests | 5 | Valid login, locked-out user, invalid username/password, empty credentials |
| RegistrationTests | 1 | Authenticated logout; registration is not a SauceDemo feature |
| CheckoutTests | 5 | Required information, field validation, and successful simulated purchase |
| **Total** | **40** | **8 test classes** |

The suite was adapted to SauceDemo. Tests for the previous Automation Exercise application—such as category search, registration, invoice generation, and account API scenarios—are not represented as SauceDemo functionality.

## Smoke and full regression

Seven tests are tagged as smoke tests to provide a focused check of critical application functionality:

1. `TC01_StandardUserCanOpenInventory`
2. `TC06_BackpackIsListed`
3. `TC14_DetailsShowSelectedProductName`
4. `TC18_SortNamesAscending`
5. `TC22_AddingItemUpdatesBadge`
6. `TC30_ValidCredentialsLogin`
7. `TC36_CheckoutRequiresCustomerInformation`

Run the smoke suite or the complete regression suite locally:

```powershell
dotnet test --configuration Release --filter "TestCategory=Smoke"
dotnet test --configuration Release
```

| Workflow | Trigger | Scope |
|---|---|---|
| [Smoke E2E](.github/workflows/smoke.yml) | Push or pull request to `main`; manual | 7 smoke tests |
| [Full Regression](.github/workflows/playwright.yml) | Nightly at 06:00 UTC; manual | 40 regression tests |

Both workflows restore and build the project, install Chromium, publish NUnit TRX test reports, and upload available failure diagnostics. Uploaded artifacts are retained for 14 days.

### Latest successful CI runs

- [Smoke E2E — 7 passed](https://github.com/huntersy/SoftwareTestingExample2/actions/runs/46361004952)
- [Full Regression — 40 passed](https://github.com/huntersy/SoftwareTestingExample2/actions/runs/46380436448)

These runs validated commit `a18db18`.

## Page Object Model architecture

The framework separates page-specific UI interactions from test scenarios. Page classes encapsulate locators and reusable actions; NUnit test classes describe and verify user-facing behavior. A shared test base manages browser-test lifecycle and diagnostics.

```text
SoftwareTestingExample2/
├── Pages/
│   ├── BasePage.cs
│   ├── LoginPage.cs
│   ├── ProductsPage.cs
│   ├── ProductDetailsPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
├── TestData/
│   └── TestUsers.cs
├── Tests/
│   ├── CheckoutTests.cs
│   ├── HomePageTests.cs
│   ├── LoginTests.cs
│   ├── ProductDetailsTests.cs
│   ├── ProductFilterTests.cs
│   ├── ProductSearchTests.cs
│   ├── RegistrationTests.cs
│   ├── ShoppingCartTests.cs
│   └── UiTests.cs
├── Utilities/
│   ├── TestConfig.cs
│   └── TestLogger.cs
└── .github/
    └── workflows/
        ├── smoke.yml
        └── playwright.yml
```

## Technology and dependencies

| Technology | Version / purpose |
|---|---|
| .NET | 8 |
| Microsoft.Playwright.NUnit | 1.64.1 |
| NUnit | 3.14.0 |
| NUnit3TestAdapter | 4.5.0 |
| Microsoft.NET.Test.Sdk | 17.8.0 |
| NUnit.Analyzers | 3.9.0 |
| coverlet.collector | 6.0.0; collector package is included |

## Local setup (Windows PowerShell)

### Prerequisites

- Git
- .NET 8 SDK

### Clone and run

```powershell
git clone https://github.com/huntersy/SoftwareTestingExample2.git
cd SoftwareTestingExample2
dotnet restore
dotnet build
.\bin\Debug\net8.0\playwright.ps1 install chromium
dotnet test
```

Run the release configuration:

```powershell
dotnet test --configuration Release
```

## Configuration

The default application URL is `https://www.saucedemo.com`, centralized in `Utilities/TestConfig.cs`. The application URL can be overridden with the `BASE_URL` environment variable when targeting an authorized compatible environment:

```powershell
$env:BASE_URL = "https://www.saucedemo.com"
dotnet test --configuration Release
```

The default Playwright timeout is 15 seconds. Tests use isolated browser contexts and run sequentially to avoid collisions when interacting with the shared demo service.

## Test diagnostics

The shared `UiTests.cs` lifecycle starts Playwright tracing for each test.

- Passing tests stop tracing without saving a trace archive.
- Failed tests save a full-page PNG screenshot and a Playwright trace ZIP under `TestResults/FailureArtifacts`.
- Screenshot and trace capture are independently guarded so a diagnostic failure does not hide the original test failure.
- Structured JSON lifecycle events are written to NUnit output.
- CI publishes TRX results and uploads available failure artifacts.

Open a trace locally with the Playwright trace viewer:

```powershell
.\bin\Release\net8.0\playwright.ps1 show-trace path\to\trace.zip
```

## Reliability and scope

- The application is a public demo service; its availability and behavior are outside this repository's control.
- Tests use seeded SauceDemo accounts and do not perform real customer transactions.
- Checkout verifies the application's simulated purchase flow; no real payment service or customer data is used.
- Chromium is configured. Firefox and WebKit are not currently part of the browser matrix.
- Tests execute sequentially; parallel execution and API testing are not currently configured.
- The `coverlet.collector` package is present, but this README does not claim that a coverage report is generated by the CI workflows.
