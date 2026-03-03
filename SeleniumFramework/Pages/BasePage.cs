using OpenQA.Selenium;
using SeleniumFramework.Utilities;

namespace SeleniumFramework.Pages;

/// <summary>
/// Base class for all page objects. Holds driver and base URL; no test logic.
/// </summary>
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected string BaseUrl { get; }
    protected int WaitSeconds { get; }

    protected BasePage(IWebDriver driver, string baseUrl, int waitSeconds = 10)
    {
        Driver = driver;
        BaseUrl = baseUrl.TrimEnd('/');
        WaitSeconds = waitSeconds;
    }

    protected IWebElement WaitClickable(By locator) => WaitHelper.WaitUntilClickable(Driver, locator, WaitSeconds);
    protected IWebElement WaitVisible(By locator) => WaitHelper.WaitUntilVisible(Driver, locator, WaitSeconds);
    protected IWebElement WaitExists(By locator) => WaitHelper.WaitUntilExists(Driver, locator, WaitSeconds);
}
