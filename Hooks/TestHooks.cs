using Microsoft.Playwright;
using TechTalk.SpecFlow;
using XePlaywrightBDD.Pages;

namespace XePlaywrightBDD.Hooks;

[Binding]
public class TestHooks
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;
    private static IPage? _page;

    [BeforeScenario]
    public async Task BeforeScenario()
    {
        Console.WriteLine("Starting new scenario...");
        
        _playwright = await Playwright.CreateAsync();
        
        var headless = Environment.GetEnvironmentVariable("HEADED") != "true";
        
        // Run on Chromium only
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = headless,
            Channel = "" // Use standard Chromium (not Chrome/Edge)
        });
        
        _page = await _browser.NewPageAsync();
        BasePage.SetPage(_page);
    }

    [AfterScenario]
    public async Task AfterScenario()
    {
        Console.WriteLine("Scenario completed");
        
        if (_page != null)
        {
            await _page.CloseAsync();
        }
        
        if (_browser != null)
        {
            await _browser.CloseAsync();
        }
        
        _playwright?.Dispose();
    }

    [AfterStep]
    public void AfterStep(ScenarioContext scenarioContext)
    {
        var stepInfo = scenarioContext.StepContext.StepInfo;
        var stepType = stepInfo.StepDefinitionType.ToString();
        var stepText = stepInfo.Text;
        
        var status = scenarioContext.TestError == null ? "PASSED" : "FAILED";
        var color = status == "PASSED" ? ConsoleColor.Green : ConsoleColor.Red;
        
        Console.ForegroundColor = color;
        Console.WriteLine($"  ✓ {status}: {stepType} {stepText}");
        Console.ResetColor();
    }
}
