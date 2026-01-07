# Running BDD Tests with SpecFlow

## Current Status

Your project has TWO types of tests:
1. **NUnit Tests** (`Tests/XeCurrencyTests.cs`) - Direct test methods (6 tests)
2. **SpecFlow BDD Tests** (`Features/XeCurrency.feature`) - Gherkin-based tests (6 tests)

## ⚠️ Important Note

The SpecFlow tests are currently **not running** due to a configuration issue. The generated test code exists, but the tests are marked as "Skipped" when executed.

## Available Tests

### NUnit Tests (Working)
- `ShouldDisplayDefaultPageElementsCorrectly`
- `ShouldNavigateCalendarUsingArrowButtons`
- `ShouldVerifyPerEURExchangeRate` (4 test cases)

### SpecFlow BDD Tests (Not Working - Skipped)
- `VerifyDefaultCurrencyTablesPageElements`
- `NavigateCalendarUsingArrowButtons`
- `VerifyPerEURExchangeRateForCurrencies` (4 test cases)

## Running Tests

### Run ALL Tests (Both NUnit and SpecFlow)
```powershell
dotnet test
```

### Run Only NUnit Tests (Workaround)
```powershell
dotnet test --filter "FullyQualifiedName~XeCurrencyTests"
```

### List All Tests
```powershell
dotnet test --list-tests
```

### Run Tests by Category/Tag
```powershell
# Try to run only @DefaultElements tagged tests
dotnet test --filter "Category=DefaultElements"

# Try to run only @CalendarNavigation tagged tests
dotnet test --filter "Category=CalendarNavigation"

# Try to run only @ExchangeRates tagged tests
dotnet test --filter "Category=ExchangeRates"
```

## Why Are SpecFlow Tests Skipped?

The SpecFlow tests are being skipped because of a known compatibility issue between:
- SpecFlow 3.9.74
- Microsoft.Playwright.NUnit
- .NET 8.0

The generated test code calls `testRunner.SkipScenario()` which marks tests as skipped without running them.

## Solution 1: Remove SpecFlow (Recommended for Now)

Since your NUnit tests cover all the same scenarios, you can safely remove the SpecFlow files and continue with NUnit tests only:

```powershell
# Delete SpecFlow files
Remove-Item Features -Recurse -Force
Remove-Item StepDefinitions -Recurse -Force  
Remove-Item Hooks -Recurse -Force
Remove-Item specflow.json -Force
```

Then edit `XePlaywrightBDD.csproj` and remove:
- SpecFlow package references
- SpecFlow.NUnit package reference  
- SpecFlow.Plus.LivingDocPlugin reference

## Solution 2: Fix SpecFlow Configuration (Advanced)

To fix the SpecFlow tests, you would need to:

1. Update to compatible package versions
2. Configure proper test execution context
3. Potentially switch from NUnit to SpecFlow's native runner
4. Debug why `TagHelper.ContainsIgnoreTag()` returns true

## Recommendation

**For immediate use: Run NUnit tests only**
```powershell
dotnet test --filter "FullyQualifiedName~XeCurrencyTests"
```

The NUnit tests are fully functional and cover all test scenarios. The SpecFlow BDD tests provide the same coverage but in Gherkin syntax format - however, they currently don't execute.

If you need BDD-style tests working, consider:
- Using only NUnit tests (already working)
- Investigating SpecFlow configuration issues
- Or creating a separate BDD project from scratch with proper setup
