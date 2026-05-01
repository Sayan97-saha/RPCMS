# RPCMS Automation Framework

Reqnroll + MSTest + Playwright framework for UI, API (RestSharp), and Database automation in C#.

## Stack

- .NET `net10.0`
- Reqnroll with MSTest integration
- Microsoft Playwright for UI automation
- RestSharp for API testing
- Dapper + Microsoft.Data.SqlClient for DB validations

## Project Structure

- `RPCMS_Automation.slnx` - solution file
- `RPCMS_Automation` - test project
  - `Features` - `.feature` files for UI/API/DB
  - `StepDefinitions` - step implementation classes
  - `Hooks` - scenario/test run lifecycle
  - `Drivers` - browser driver and lifecycle
  - `Clients` - API and database helper clients
  - `Configuration` - strongly typed config binding
  - `Pages` - page object model classes
  - `appsettings.json` - base URLs and DB settings

## Setup

1. Install .NET SDK 10+
2. Restore dependencies:
   - `dotnet restore`
3. (Optional) Override config in `RPCMS_Automation/appsettings.json`:
   - `Ui.BaseUrl`
   - `Api.BaseUrl`
   - `Database.ConnectionString`
4. Install Playwright browser (one-time):
   - `dotnet build RPCMS_Automation/RPCMS_Automation.csproj`
   - `powershell -ExecutionPolicy Bypass -File "RPCMS_Automation/bin/Debug/net10.0/playwright.ps1" install chromium`

## Run tests

- Run all tests:
  - `dotnet test RPCMS_Automation.slnx`
- Run only UI tests:
  - `dotnet test RPCMS_Automation.slnx --filter "TestCategory=ui"`
- Run only API tests:
  - `dotnet test RPCMS_Automation.slnx --filter "TestCategory=api"`
- Run only DB tests:
  - `dotnet test RPCMS_Automation.slnx --filter "TestCategory=db"`

## Notes

- DB scenario uses `SELECT 1` as a connectivity check and marks the test inconclusive if connection string is empty.
- Replace sample feature scenarios with your real product flows and endpoints.
