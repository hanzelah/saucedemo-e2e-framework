# Saucedemo UI Test Automation — Senior QA Engineer Assessment

**Candidate:** Muhd Hanzelah Zameer Khan  
**Target Application:** [Saucedemo](https://www.saucedemo.com/)  
**Stack:** Selenium WebDriver, C#, .NET 8, NUnit, Page Object Model  

---

## Repository Contents

- **Source code:** All test automation code under `SeleniumFramework/`
- **Test design document:** `docs/TEST_DESIGN_DOCUMENT.md` (text form)
- **Structured test cases:** `docs/TEST_CASES.md` (text form)
- **Live coding script:** `docs/LIVE_CODING_NARRATION_SCRIPT.md` (for recording reference)

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Chrome, Edge, and/or Firefox (latest stable) for local execution
- Optional: [WebDriverManager](https://www.nuget.org/packages/WebDriverManager/) is referenced; Selenium 4’s built-in driver management also works

---

## Project Structure

```
SeleniumFramework/
├── Configurations/
│   ├── appsettings.json      # Base URL, browser, timeouts, test data
│   └── AppSettings.cs        # Strongly-typed config
├── Drivers/
│   └── DriverFactory.cs      # Chrome, Edge, Firefox; headless support
├── Pages/
│   ├── BasePage.cs
│   ├── LoginPage.cs
│   ├── InventoryPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
├── Utilities/
│   ├── WaitHelper.cs         # Explicit waits only (no Thread.Sleep)
│   └── ConfigLoader.cs       # Load appsettings
├── Tests/
│   ├── LoginTests.cs         # TC_LOGIN_01–04
│   └── CheckoutTests.cs      # TC_CHECKOUT_01–03
├── BaseTest.cs               # Driver lifecycle, config, screenshot on failure
└── SeleniumFramework.csproj
```

---

## How to Run Tests

### All tests (default browser from config)

```bash
cd SeleniumFramework
dotnet test
```

### Filter by test or category

```bash
dotnet test --filter "FullyQualifiedName~LoginTests"
dotnet test --filter "Category=P0"
```

### Headless execution

Set in `Configurations/appsettings.json`:

```json
"headless": true
```

Or override via environment/config for CI.

### Multi-browser

Change `browser` in `Configurations/appsettings.json` to `chrome`, `edge`, or `firefox`.  
For CI, run the same suite multiple times with different config (e.g., matrix in GitHub Actions).

---

## Configuration (appsettings.json)

| Key | Description | Example |
|-----|-------------|---------|
| `browser` | Browser to use | `chrome`, `edge`, `firefox` |
| `baseUrl` | Saucedemo base URL | `https://www.saucedemo.com/` |
| `headless` | Run browser headless | `true` / `false` |
| `explicitWaitSeconds` | Default explicit wait | `10` |
| `pageLoadTimeoutSeconds` | Page load timeout | `30` |
| `screenshotOnFailure` | Capture screenshot on failure | `true` |
| `testData` | Usernames, passwords, checkout data | See file |

---

## Design Highlights (Senior-Level)

- **Page Object Model:** Locators and actions in page classes; tests contain only flow and assertions.
- **Explicit waits only:** `WaitHelper` and `WebDriverWait`; no `Thread.Sleep`.
- **Configuration-driven:** Browser, URL, and test data from `appsettings.json`; no hard-coded credentials in code.
- **Driver factory:** Single place for creating Chrome/Edge/Firefox with optional headless.
- **Base test:** Centralized setup/teardown, driver lifecycle, and optional screenshot on failure.
- **Naming and structure:** Clear names, single responsibility, organized folders.

---

## Bonus / Future Enhancements (Mentioned for Evaluation)

- **Parallel execution:** NUnit `[Parallelizable(ParallelScope.Fixtures)]` on `BaseTest` for parallel test runs.
- **CI pipeline:** GitHub Actions can run `dotnet test` on push/PR; matrix for multiple browsers and OS (Windows, Linux, macOS) for cross-platform and cross-browser.
- **Headless execution:** Supported via `headless: true` in config for CI.
- **Logging:** Optional Serilog or NUnit TestContext for structured logs.
- **Screenshot on failure:** Hook in `BaseTest.TearDown` to save screenshot when a test fails (scaffold present).
- **Scalability to BDD:** Same page objects and drivers can be reused with SpecFlow/BDD steps for Gherkin scenarios.

---

## Test Case Mapping

| Test Case ID | Test Method | Priority |
|--------------|-------------|----------|
| TC_LOGIN_01 | `LoginTests.TC_LOGIN_01_ValidLogin_RedirectsToInventory` | P0 |
| TC_LOGIN_02 | `LoginTests.TC_LOGIN_02_InvalidPassword_ShowsErrorMessage` | P0 |
| TC_LOGIN_03 | `LoginTests.TC_LOGIN_03_EmptyUsername_ShowsValidation` | P1 |
| TC_LOGIN_04 | `LoginTests.TC_LOGIN_04_LockedOutUser_ShowsLockedOutMessage` | P1 |
| TC_CHECKOUT_01 | `CheckoutTests.TC_CHECKOUT_01_SuccessfulPurchase_ShowsThankYou` | P0 |
| TC_CHECKOUT_02 | `CheckoutTests.TC_CHECKOUT_02_MissingFirstName_ShowsValidationError` | P1 |
| TC_CHECKOUT_03 | `CheckoutTests.TC_CHECKOUT_03_CancelCheckout_ReturnsToCart` | P2 |

**Note:** TC_CHECKOUT_01 depends on the live Saucedemo checkout overview page exposing a Finish control (e.g. `#finish` or button text "FINISH"). If the site markup changes, update `CheckoutPage.ClickFinish()` selectors accordingly. All login tests and TC_CHECKOUT_02/03 are stable.

---

## License

This project is submitted as part of the Sparkrock Senior QA Engineer assessment.  
Candidate: **Muhd Hanzelah Zameer Khan**.
