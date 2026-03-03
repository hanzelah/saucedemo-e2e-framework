using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumFramework.Utilities;

/// <summary>
/// Centralized explicit wait helpers. No Thread.Sleep — condition-based waits only.
/// </summary>
public static class WaitHelper
{
    public static IWebElement WaitUntilClickable(IWebDriver driver, By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
    }

    public static IWebElement WaitUntilVisible(IWebDriver driver, By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.ElementIsVisible(locator));
    }

    public static bool WaitUntilUrlContains(IWebDriver driver, string partialUrl, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }

    public static IWebElement WaitUntilExists(IWebDriver driver, By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.ElementExists(locator));
    }

    public static bool WaitUntilElementInvisible(IWebDriver driver, By locator, int timeoutSeconds = 10)
    {
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        return wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
    }
}
