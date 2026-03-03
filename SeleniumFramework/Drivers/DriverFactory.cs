using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumFramework.Drivers;

/// <summary>
/// Centralized creation of WebDriver instances.
/// Supports Chrome, Edge, Firefox and headless mode for CI/scalability.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CreateDriver(string browser, bool headless = false)
    {
        return browser.ToLowerInvariant() switch
        {
            "chrome" => CreateChromeDriver(headless),
            "edge" => CreateEdgeDriver(headless),
            "firefox" => CreateFirefoxDriver(headless),
            _ => CreateChromeDriver(headless)
        };
    }

    private static IWebDriver CreateChromeDriver(bool headless)
    {
        var options = new ChromeOptions();
        if (headless)
            options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--disable-features=PasswordLeakDetection");

        // Prevent "Change your password" / data breach dialog from blocking E2E tests
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        return new ChromeDriver(options);
    }

    private static IWebDriver CreateEdgeDriver(bool headless)
    {
        var options = new EdgeOptions();
        if (headless)
            options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1920,1080");

        return new EdgeDriver(options);
    }

    private static IWebDriver CreateFirefoxDriver(bool headless)
    {
        var options = new FirefoxOptions();
        if (headless)
            options.AddArgument("--headless");
        options.AddArgument("--no-sandbox");
        options.SetPreference("dom.webdriver.enabled", true);
        options.SetPreference("marionette", true);

        return new FirefoxDriver(options);
    }
}
