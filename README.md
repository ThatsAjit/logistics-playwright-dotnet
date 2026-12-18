# BlazeDemo Logistics UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public BlazeDemo travel agency:
[blazedemo.com](https://blazedemo.com/). Covers the flight search (departure and destination
cities, results per route), choosing a flight, the purchase form and the booking confirmation.
No login is involved.

Scenarios are written in Gherkin under `Features/`. Step definitions drive Page Objects, and a
per-scenario `ScenarioState` (Reqnroll context injection) carries state between steps. Reqnroll is
the open-source successor of SpecFlow with the same bindings and project model. One browser is
launched per test run and every scenario gets its own browser context.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `logistics-selenium-java` repository.

Known app quirks (the site is a load-testing demo, not a real booking engine):

- The purchase page always shows the same static reservation summary (TLV to SFO, UA954, total
  914.76) whatever flight was chosen, so the scenarios assert that the summary fields are present and
  numeric rather than matching the chosen flight.
- The confirmation always reports Status PendingCapture, Amount 555 USD, card ending 1111 and auth
  code 888888, with a fresh numeric Id and the current date.
- The purchase form has no validation; an empty form is accepted.

## Features and scenarios (23)

| Feature (tag) | Scenario |
|---|---|
| search (`@search`) | Home page lists departure and destination cities |
| search | Searching a route shows the flights for that route (Boston to London, Paris to Rome, San Diego to Cairo) |
| search | Every flight shows number, airline, times and a price |
| booking (`@booking`) | Choosing a flight opens the purchase page with a reservation summary |
| booking | Purchase page offers the card types |
| booking | Completing the purchase form shows a confirmation |
| booking | Remember me can be ticked before purchase |
| booking | The demo accepts an empty purchase form |
| fares (`@fares`) | Every fare on the results page is a positive amount |
| fares | The cheapest flight on a route can be chosen |
| fares | The total cost is the price plus the fees and taxes |
| fares | The destination of the week opens the vacation page |
| fares | The brand link returns from the results to the search page |
| details (`@details`) | The results headers name the searched cities and every route lists five flights (Portland to Berlin, San Diego to Rome, Mexico City to Dublin) |
| details | The flights are operated by four airlines |
| details | The purchase form pre-fills the card expiry and leaves Remember me unticked |
| details | The purchase form hints every text field with a placeholder |
| details | The confirmation JSON mirrors the confirmation table |
| details | The brand link on the confirmation page returns to the search page |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=booking"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://blazedemo.com` |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
BlazeDemoTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  search, booking, fares
Steps/                     SearchSteps, BookingSteps, FareSteps
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps, table helpers
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, HomePage, FlightsPage, PurchasePage, ConfirmationPage
```
