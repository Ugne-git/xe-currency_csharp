using Microsoft.Playwright;

namespace XePlaywrightBDD.Pages;

public abstract class BasePage
{
    protected static IPage? Page { get; private set; }
    protected static readonly string BaseUrl = "https://www.xe.com";

    public static void SetPage(IPage page)
    {
        Page = page;
    }

    public static async Task GotoAsync(string path = "")
    {
        await Page!.GotoAsync($"{BaseUrl}{path}", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
    }

    public static async Task HandleCookiesConsentAsync()
    {
        try
        {
            var acceptButton = Page!.GetByRole(AriaRole.Button, new() { NameRegex = new System.Text.RegularExpressions.Regex("accept", System.Text.RegularExpressions.RegexOptions.IgnoreCase) }).First;
            await acceptButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
            await acceptButton.ClickAsync();
            await acceptButton.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 3000 });
        }
        catch
        {
            // If there is no banner or timeout, just continue
        }
    }
}
