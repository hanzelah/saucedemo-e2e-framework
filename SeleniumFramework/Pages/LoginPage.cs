using OpenQA.Selenium;
using SeleniumFramework.Utilities;

namespace SeleniumFramework.Pages;

/// <summary>
/// Page object for Saucedemo login page. Locators and actions only; no assertions.
/// </summary>
public class LoginPage : BasePage
{
    private static readonly By UsernameInput = By.Id("user-name");
    private static readonly By PasswordInput = By.Id("password");
    private static readonly By LoginButton = By.Id("login-button");
    private static readonly By ErrorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, string baseUrl, int waitSeconds = 10)
        : base(driver, baseUrl, waitSeconds) { }

    public LoginPage Navigate()
    {
        Driver.Navigate().GoToUrl(BaseUrl);
        WaitClickable(LoginButton);
        AlertHelper.DismissPasswordBreachDialogIfPresent(Driver);
        return this;
    }

    public LoginPage EnterUsername(string username)
    {
        var el = WaitClickable(UsernameInput);
        el.Clear();
        el.SendKeys(username ?? string.Empty);
        return this;
    }

    public LoginPage EnterPassword(string password)
    {
        var el = WaitClickable(PasswordInput);
        el.Clear();
        el.SendKeys(password ?? string.Empty);
        AlertHelper.DismissPasswordBreachDialogIfPresent(Driver);
        return this;
    }

    public void ClickLogin()
    {
        WaitClickable(LoginButton).Click();
        AlertHelper.DismissPasswordBreachDialogIfPresent(Driver);
    }

    /// <summary>
    /// Performs full login action (click Login). Caller asserts navigation/errors.
    /// </summary>
    public void Login(string username, string password)
    {
        EnterUsername(username).EnterPassword(password);
        ClickLogin();
    }

    public bool IsErrorMessageDisplayed()
    {
        try
        {
            var el = WaitVisible(ErrorMessage);
            return el.Displayed && !string.IsNullOrWhiteSpace(el.Text);
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public string GetErrorMessageText()
    {
        try
        {
            return WaitVisible(ErrorMessage).Text.Trim();
        }
        catch (WebDriverTimeoutException)
        {
            return string.Empty;
        }
    }

    public bool IsOnLoginPage()
    {
        return WaitHelper.WaitUntilUrlContains(Driver, "saucedemo.com", 3) &&
               (Driver.Url.EndsWith("/") || Driver.Url.EndsWith(".com"));
    }
}
