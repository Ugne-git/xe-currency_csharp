using Microsoft.Playwright;
using NUnit.Framework;
using TechTalk.SpecFlow;
using XePlaywrightBDD.Pages;

namespace XePlaywrightBDD.StepDefinitions;

[Binding]
public class XeCurrencySteps
{
    private string _initialMonthYear = string.Empty;
    private string _previousMonthYear = string.Empty;

    // Steps
    [Given(@"I am on the XE currency tables page")]
    public async Task GivenIAmOnTheXECurrencyTablesPage()
    {
        await CurrencyTablesPage.OpenAsync();
    }

    [When(@"I select date ""(.*)""")]
    public async Task WhenISelectDate(string date)
    {
        await CurrencyTablesPage.SelectDateAsync(date);
    }

    [When(@"I select currency ""(.*)""")]
    public async Task WhenISelectCurrency(string currencyCode)
    {
        await CurrencyTablesPage.SelectCurrencyAsync(currencyCode);
    }

    [When(@"I click the confirm button")]
    public async Task WhenIClickTheConfirmButton()
    {
        await CurrencyTablesPage.ClickConfirmAsync();
    }

    [When(@"I open the date picker")]
    public async Task WhenIOpenTheDatePicker()
    {
        await CurrencyTablesPage.OpenDatePickerAsync();
        _initialMonthYear = await CurrencyTablesPage.GetCurrentMonthYearAsync();
    }

    [When(@"I click the previous month button")]
    public async Task WhenIClickThePreviousMonthButton()
    {
        await CurrencyTablesPage.ClickPreviousMonthAsync();
    }

    [When(@"I click the next month button")]
    public async Task WhenIClickTheNextMonthButton()
    {
        await CurrencyTablesPage.ClickNextMonthAsync();
    }

    // Verifications
    [Then(@"verify the ""(.*)"" form heading is visible")]
    public async Task ThenVerifyTheFormHeadingIsVisible(string headingText)
    {
        await CurrencyTablesPage.VerifyCurrencyAndDateFormHeadingAsync();
    }

    [Then(@"verify the default currency is ""(.*)""")]
    public async Task ThenVerifyTheDefaultCurrencyIs(string expectedCurrency)
    {
        await CurrencyTablesPage.VerifyCurrencySelectedAsync(expectedCurrency);
    }

    [Then(@"verify the default date is yesterday")]
    public async Task ThenVerifyTheDefaultDateIsYesterday()
    {
        await CurrencyTablesPage.VerifyDefaultDateIsYesterdayAsync();
    }

    [Then(@"verify the ""(.*)"" table heading is visible")]
    public async Task ThenVerifyTheTableHeadingIsVisible(string headingName)
    {
        if (headingName == "Live Currency Rates")
        {
            await Assertions.Expect(CurrencyTablesPage.GetLiveCurrencyRatesHeading()).ToBeVisibleAsync();
        }
        else if (headingName == "Central Bank Rates")
        {
            await Assertions.Expect(CurrencyTablesPage.GetCentralBankRatesHeading()).ToBeVisibleAsync();
        }
    }

    [Then(@"verify the EUR exchange rate is (.*) for currency ""(.*)""")]
    public async Task ThenVerifyTheEURExchangeRateIs(double expectedRate, string currencyCode)
    {
        await CurrencyTablesPage.VerifyEURRateAsync(currencyCode, expectedRate);
    }

    [Then(@"verify the previous month button is enabled")]
    public async Task ThenVerifyThePreviousMonthButtonIsEnabled()
    {
        await CurrencyTablesPage.VerifyPreviousMonthButtonEnabledAsync();
    }

    [Then(@"verify the next month button is disabled")]
    public async Task ThenVerifyTheNextMonthButtonIsDisabled()
    {
        await CurrencyTablesPage.VerifyNextMonthButtonDisabledAsync();
    }

    [Then(@"verify the calendar shows a different month")]
    public async Task ThenVerifyTheCalendarShowsADifferentMonth()
    {
        _previousMonthYear = await CurrencyTablesPage.GetCurrentMonthYearAsync();
        Assert.That(_previousMonthYear, Is.Not.EqualTo(_initialMonthYear));
    }

    [Then(@"verify both navigation buttons are enabled")]
    public async Task ThenVerifyBothNavigationButtonsAreEnabled()
    {
        await CurrencyTablesPage.VerifyPreviousMonthButtonEnabledAsync();
        await CurrencyTablesPage.VerifyNextMonthButtonEnabledAsync();
    }

    [Then(@"verify the calendar shows the original month")]
    public async Task ThenVerifyTheCalendarShowsTheOriginalMonth()
    {
        var currentMonthYear = await CurrencyTablesPage.GetCurrentMonthYearAsync();
        Assert.That(currentMonthYear, Is.EqualTo(_initialMonthYear));
    }
}
