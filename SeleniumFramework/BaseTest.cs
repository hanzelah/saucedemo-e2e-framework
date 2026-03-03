using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumFramework.Configurations;
using SeleniumFramework.Drivers;
using SeleniumFramework.Utilities;

namespace SeleniumFramework;

/// <summary>
/// Base test: driver lifecycle, browser from config, optional screenshot on failure.
/// Supports parallel execution via NUnit [Parallelizable].
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public abstract class BaseTest
{
    protected IWebDriver? Driver { get; private set; }
    protected AppSettings Settings { get; private set; } = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = ConfigLoader.Load();
        Driver = DriverFactory.CreateDriver(Settings.Browser, Settings.Headless);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Settings.PageLoadTimeoutSeconds);
        Driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void BaseTearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed
                && Settings.ScreenshotOnFailure
                && Driver != null)
            {
                try
                {
                    var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
                    var path = Path.Combine(GetTestOutputDirectory(),
                        $"Failure_{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                    screenshot.SaveAsFile(path);
                    TestContext.AddTestAttachment(path);
                }
                catch (Exception ex)
                {
                    TestContext.WriteLine($"Screenshot capture failed: {ex.Message}");
                }
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
            Driver = null;
        }
    }

    protected string GetTestOutputDirectory()
    {
        var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestResults");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        return dir;
    }
}
