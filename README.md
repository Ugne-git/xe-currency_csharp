# XE Currency Tables - Playwright BDD (C#)

A Playwright-based BDD test automation project for XE Currency Tables using C# and SpecFlow.

## Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# extension

## Project Structure

```
xe-playwright-csharp/
├── Features/                    # SpecFlow feature files
│   └── XeCurrency.feature
├── StepDefinitions/             # Step definition classes
│   └── XeCurrencySteps.cs
├── Pages/                       # Page Object Model classes
│   ├── BasePage.cs
│   └── CurrencyTablesPage.cs
├── Types/                       # Type definitions
│   └── Currencies.cs
├── Hooks/                       # SpecFlow hooks
│   └── TestHooks.cs
├── Tests/                       # Direct NUnit tests (non-BDD)
│   └── XeCurrencyTests.cs
├── XePlaywrightBDD.csproj       # Project file
├── XePlaywrightBDD.sln          # Solution file
└── specflow.json                # SpecFlow configuration
```

## Setup

1. Install dependencies:
   ```bash
   dotnet restore
   ```

2. Install Playwright browsers:
   ```bash
   pwsh bin/Debug/net8.0/playwright.ps1 install
   ```

## Running Tests

### Run all tests
```bash
dotnet test
```

### Run tests with specific category
```bash
dotnet test --filter "Category=CurrencyTables"
```

### Run tests in headed mode
```bash
$env:HEADED="true"; dotnet test
```

### Run with detailed output
```bash
dotnet test --logger "console;verbosity=detailed"
```

## Generate Living Documentation

```bash
dotnet tool install --global SpecFlow.Plus.LivingDoc.CLI
livingdoc test-assembly bin/Debug/net8.0/XePlaywrightBDD.dll -t bin/Debug/net8.0/TestExecution.json
```

## Test Scenarios

1. **Default Page Elements** - Verifies that default page elements are displayed correctly
2. **Calendar Navigation** - Tests the date picker navigation with arrow buttons
3. **Currency Exchange Rates** - Verifies EUR exchange rates for different currencies on specific dates

## Technologies Used

- **.NET 8.0** - Runtime framework
- **Playwright** - Browser automation
- **SpecFlow** - BDD framework
- **NUnit** - Test framework
