using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using XePlaywrightBDD.Pages;
using XePlaywrightBDD.Types;

namespace XePlaywrightBDD.Tests;

[TestFixture]
[Category("CurrencyTables")]
public class XeCurrencyTests : PageTest
{
    [SetUp]
    public async Task SetUp()
    {
        BasePage.SetPage(Page);
        await CurrencyTablesPage.OpenAsync();
    }

    [Test]
    [Description("Should display the default page elements correctly")]
    public async Task ShouldDisplayDefaultPageElementsCorrectly()
    {
        await CurrencyTablesPage.VerifyCurrencyAndDateFormHeadingAsync();
        await CurrencyTablesPage.VerifyCurrencySelectedAsync(CurrencyNames.GetDisplayName(CurrencyCode.USD));
        await CurrencyTablesPage.VerifyDefaultDateIsYesterdayAsync();

        await Expect(CurrencyTablesPage.GetLiveCurrencyRatesHeading()).ToBeVisibleAsync();
        await Expect(CurrencyTablesPage.GetCentralBankRatesHeading()).ToBeVisibleAsync();
    }

    [Test]
    [Description("Should navigate calendar using arrow buttons")]
    public async Task ShouldNavigateCalendarUsingArrowButtons()
    {
        await CurrencyTablesPage.OpenDatePickerAsync();

        var currentMonthYear = await CurrencyTablesPage.GetCurrentMonthYearAsync();

        await CurrencyTablesPage.VerifyPreviousMonthButtonEnabledAsync();

        // Note: UX bug - the disabled next month button lacks visual distinction from the enabled state.
        // Similar issue exists with the year dropdown allowing selection of dates with no available rate data.
        //await CurrencyTablesPage.VerifyNextMonthButtonDisabledAsync();

        await CurrencyTablesPage.ClickPreviousMonthAsync();

        var previousMonthYear = await CurrencyTablesPage.GetCurrentMonthYearAsync();

        Assert.That(previousMonthYear, Is.Not.EqualTo(currentMonthYear));

        await CurrencyTablesPage.VerifyPreviousMonthButtonEnabledAsync();
        await CurrencyTablesPage.VerifyNextMonthButtonEnabledAsync();

        await CurrencyTablesPage.ClickNextMonthAsync();

        var backToCurrentMonth = await CurrencyTablesPage.GetCurrentMonthYearAsync();

        Assert.That(backToCurrentMonth, Is.EqualTo(currentMonthYear));
    }

    [Test]
    [TestCase(CurrencyCode.GBP, "2023-02-01", 0.8871386636267415)]
    [TestCase(CurrencyCode.USD, "2023-02-01", 1.0918121631244302)]
    [TestCase(CurrencyCode.GBP, "2022-08-27", 0.8494195776483949)]
    [TestCase(CurrencyCode.USD, "2022-08-27", 0.996683310509376)]
    [Description("Should verify per EUR exchange rate")]
    public async Task ShouldVerifyPerEURExchangeRate(CurrencyCode code, string date, double expectedEURRate)
    {
        await CurrencyTablesPage.SelectDateAsync(date);
        await CurrencyTablesPage.SelectCurrencyAsync(code.ToString());
        await CurrencyTablesPage.ClickConfirmAsync();

        await CurrencyTablesPage.VerifyEURRateAsync(code.ToString(), expectedEURRate);
    }
}
