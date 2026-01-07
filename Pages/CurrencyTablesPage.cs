using Microsoft.Playwright;
using NUnit.Framework;

namespace XePlaywrightBDD.Pages;

public class CurrencyTablesPage : BasePage
{
    // Locators
    private static ILocator GetCurrencyDropdown() =>
        Page!.Locator("#currency [aria-describedby=\"currency-descriptiveText\"]");

    private static ILocator GetCurrencyDropdownInput() =>
        Page!.Locator("#currency input[role=\"combobox\"]");

    private static ILocator GetCurrencyListBox() =>
        Page!.Locator("[role=\"listbox\"]");

    private static ILocator GetCurrencyOption(string currencyCode) =>
        Page!.Locator($"[role=\"option\"]:has-text(\"{currencyCode}\")").First;

    private static ILocator GetDatePickerButton() =>
        Page!.Locator("label[for=\"date\"] + button[aria-haspopup=\"dialog\"]");

    private static ILocator GetPreviousMonthButton() =>
        Page!.Locator("[role=\"dialog\"] button[aria-label=\"Go to the Previous Month\"]");

    private static ILocator GetNextMonthButton() =>
        Page!.Locator("[role=\"dialog\"] button[aria-label=\"Go to the Next Month\"]");

    private static ILocator GetCalendarMonthYear() =>
        Page!.Locator("[role=\"dialog\"].rdp [aria-live=\"polite\"]");

    private static ILocator GetCalendarMonthYearStatus() =>
        Page!.Locator("[role='status'][aria-live='polite']");

    private static ILocator GetYearDropdown() =>
        Page!.Locator("select.rdp-years_dropdown");

    private static ILocator GetMonthDropdown() =>
        Page!.Locator("select.rdp-months_dropdown");

    private static ILocator GetConfirmButton() =>
        Page!.Locator("button[type=\"submit\"]:has-text(\"Confirm\")");

    private static ILocator GetEURRow() =>
        Page!.Locator("tr:has(th:has(a[href=\"/currency/eur-euro/\"]))");

    private static ILocator GetFormHeading() =>
        Page!.Locator("h3:has-text(\"Select currency & date\")");

    public static ILocator GetLiveCurrencyRatesHeading() =>
        Page!.Locator("h2:has-text(\"Live Currency Rates\")");

    public static ILocator GetCentralBankRatesHeading() =>
        Page!.Locator("h2:has-text(\"Central Bank Rates\")");
    
    public static ILocator CurrencyTableHeading() =>
        Page!.Locator("h2:has-text('Currency Table:')");


    // Methods
    public static async Task OpenAsync()
    {
        await GotoAsync("/currencytables/");
        await HandleCookiesConsentAsync();
    }

    public static async Task SelectCurrencyAsync(string currencyCode)
    {
        var input = GetCurrencyDropdownInput();
        await input.ClickAsync();

        await GetCurrencyListBox().WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });

        await input.FillAsync(currencyCode);

        // Wait for dropdown to filter and show the matching option
        await Assertions.Expect(GetCurrencyOption(currencyCode)).ToBeVisibleAsync(new() { Timeout = 5000 });
        await GetCurrencyOption(currencyCode).ClickAsync();
    }

    public static async Task VerifyCurrencySelectedAsync(string currencyCode)
    {
        await Assertions.Expect(GetCurrencyDropdown()).ToContainTextAsync(currencyCode);
    }

    public static async Task SelectDateAsync(string date)
    {
        await GetDatePickerButton().ClickAsync();

        // Wait for year dropdown to be visible (calendar is ready)
        await Assertions.Expect(GetYearDropdown()).ToBeVisibleAsync(new() { Timeout = 5000 });

        var dateParts = date.Split('-');
        var year = dateParts[0];
        var month = (int.Parse(dateParts[1]) - 1).ToString();

        await GetYearDropdown().SelectOptionAsync(year);
        await GetMonthDropdown().SelectOptionAsync(month);

        // Wait for the day button to be visible after month/year selection
        var dayButton = Page!.Locator($"[role=\"gridcell\"][data-day=\"{date}\"]").Locator("button:not([disabled])");
        await Assertions.Expect(dayButton).ToBeVisibleAsync(new() { Timeout = 5000 });
        await dayButton.ClickAsync();
    }

    public static async Task ClickConfirmAsync()
    {
        await GetConfirmButton().ClickAsync();
        await Assertions.Expect(CurrencyTableHeading()).ToBeVisibleAsync(new() { Timeout = 10000 });
    }

    public static async Task VerifyEURRateAsync(string currencyCode, double expectedRate)
    {
        var columnHeaderText = $"{currencyCode} per unit";
        await Page!.Locator($"th button:has-text(\"{columnHeaderText}\")").WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });

        var eurRow = GetEURRow();
        await eurRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });

        var rateCell = eurRow.Locator("td").Nth(2);
        await Assertions.Expect(rateCell).ToBeVisibleAsync();

        var rateText = await rateCell.TextContentAsync();

        var actualRate = double.Parse(rateText!.Trim());
        Assert.That(actualRate, Is.EqualTo(expectedRate));
    }

    public static async Task VerifyCurrencyAndDateFormHeadingAsync()
    {
        await Assertions.Expect(GetFormHeading()).ToHaveTextAsync("Select currency & date");
    }

    public static async Task VerifyDefaultDateIsYesterdayAsync()
    {
        var yesterday = DateTime.Now.AddDays(-1);
        var formattedDate = yesterday.ToString("yyyy-MM-dd");

        await Assertions.Expect(GetDatePickerButton()).ToContainTextAsync(formattedDate);
    }

    public static async Task OpenDatePickerAsync()
    {
        await GetDatePickerButton().ClickAsync();

        // Wait for calendar dialog to be visible (not the cookie banner)
        await Page!.Locator("[role=\"dialog\"]").Filter(new() { Has = Page.Locator("select.rdp-months_dropdown") }).WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
    }

    public static async Task ClickPreviousMonthAsync()
    {
        var currentMonthYear = await GetCurrentMonthYearAsync();
        await GetPreviousMonthButton().ClickAsync();
        await GetCalendarMonthYearStatus()
            .Filter(new() { HasNotText = currentMonthYear })
            .WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
    }

    public static async Task ClickNextMonthAsync()
    {
        var currentMonthYear = await GetCurrentMonthYearAsync();
        await GetNextMonthButton().ClickAsync();
        await GetCalendarMonthYearStatus()
            .Filter(new() { HasNotText = currentMonthYear })
            .WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
    }

    public static async Task VerifyPreviousMonthButtonEnabledAsync()
    {
        await Assertions.Expect(GetPreviousMonthButton()).ToBeEnabledAsync();
    }

    public static async Task VerifyNextMonthButtonEnabledAsync()
    {
        await Assertions.Expect(GetNextMonthButton()).ToBeEnabledAsync();
    }

    public static async Task VerifyNextMonthButtonDisabledAsync()
    {
        await Assertions.Expect(GetNextMonthButton()).ToBeDisabledAsync();
    }

    public static async Task<string> GetCurrentMonthYearAsync()
    {
        var statusElement = GetCalendarMonthYearStatus();
        //since the calendar should already be open when this method is called, 
        // you could also use Visible if you want to ensure the element is actually displayed. 
        // Using Attached is slightly faster since it doesn't check visibility.
        await statusElement.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = 5000 });
        
        return (await statusElement.TextContentAsync())!.Trim();
    }
}
