using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using XePlaywrightBDD.Pages;

namespace XePlaywrightBDD.Tests;

public abstract class BaseTest : PageTest
{
    [SetUp]
    public void SetUpPage()
    {
        BasePage.SetPage(Page);
    }
}
