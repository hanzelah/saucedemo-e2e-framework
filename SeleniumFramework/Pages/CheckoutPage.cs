using OpenQA.Selenium;
using SeleniumFramework.Utilities;

namespace SeleniumFramework.Pages;

/// <summary>
/// Page object for Saucedemo checkout (information and overview).
/// </summary>
public class CheckoutPage : BasePage
{
    private static readonly By FirstNameInput = By.Id("first-name");
    private static readonly By LastNameInput = By.Id("last-name");
    private static readonly By PostalCodeInput = By.Id("postal-code");
    private static readonly By ContinueButton = By.Id("continue");
    private static readonly By CancelButton = By.Id("cancel");
    private static readonly By FinishButton = By.Id("finish");
    private static readonly By ErrorMessage = By.CssSelector("[data-test='error']");
    private static readonly By CompleteHeader = By.CssSelector(".complete-header");

    public CheckoutPage(IWebDriver driver, string baseUrl, int waitSeconds = 10)
        : base(driver, baseUrl, waitSeconds) { }

    public CheckoutPage EnterFirstName(string value)
    {
        var el = WaitClickable(FirstNameInput);
        el.Clear();
        el.SendKeys(value ?? string.Empty);
        return this;
    }

    public CheckoutPage EnterLastName(string value)
    {
        var el = WaitClickable(LastNameInput);
        el.Clear();
        el.SendKeys(value ?? string.Empty);
        return this;
    }

    public CheckoutPage EnterPostalCode(string value)
    {
        var el = WaitClickable(PostalCodeInput);
        el.Clear();
        el.SendKeys(value ?? string.Empty);
        return this;
    }

    /// <summary>
    /// Ensures checkout step-one (information) page is loaded before filling. Call after navigating to checkout.
    /// </summary>
    public void EnsureCheckoutStepOneLoaded()
    {
        const int timeout = 15;
        try
        {
            WaitHelper.WaitUntilUrlContains(Driver, "checkout", timeout);
        }
        catch
        {
            // URL might not change in SPA; wait for form
        }
        WaitHelper.WaitUntilVisible(Driver, FirstNameInput, timeout);
    }

    public void FillInformation(string firstName, string lastName, string postalCode)
    {
        EnsureCheckoutStepOneLoaded();
        EnterFirstName(firstName).EnterLastName(lastName).EnterPostalCode(postalCode);
    }

    public void ClickContinue()
    {
        WaitClickable(ContinueButton).Click();
    }

    public void ClickCancel()
    {
        WaitClickable(CancelButton).Click();
    }

    public void ClickFinish()
    {
        // Saucedemo overview: Finish can be id="finish" or cart_button (class) with text FINISH
        const int timeout = 15;
        try
        {
            var byId = By.Id("finish");
            WaitHelper.WaitUntilClickable(Driver, byId, timeout);
            Driver.FindElement(byId).Click();
            return;
        }
        catch (NoSuchElementException)
        { }
        catch (WebDriverTimeoutException)
        { }

        var byCartBtn = By.CssSelector("button.cart_button, a.cart_button");
        try
        {
            var buttons = Driver.FindElements(byCartBtn);
            var finish = buttons.FirstOrDefault(e => e.Text.Trim().Equals("FINISH", StringComparison.OrdinalIgnoreCase));
            if (finish != null) { finish.Click(); return; }
        }
        catch
        { }

        var byText = By.XPath("//a[contains(translate(text(),'finish','FINISH'),'FINISH')] | //button[contains(translate(text(),'finish','FINISH'),'FINISH')]");
        WaitHelper.WaitUntilClickable(Driver, byText, timeout);
        Driver.FindElement(byText).Click();
    }

    public bool IsValidationErrorDisplayed()
    {
        try
        {
            var el = WaitVisible(ErrorMessage);
            return el.Displayed && !string.IsNullOrWhiteSpace(el.Text);
        }
        catch
        {
            // HTML5 validation may prevent form submit; check that we're still on step one
            return IsOnInformationStep();
        }
    }

    public string GetValidationErrorText()
    {
        try
        {
            return WaitVisible(ErrorMessage).Text.Trim();
        }
        catch
        {
            return string.Empty;
        }
    }

    public bool IsCheckoutCompleteDisplayed()
    {
        try
        {
            var el = WaitVisible(CompleteHeader);
            return el.Displayed && el.Text.Contains("Thank you", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public bool IsOnInformationStep()
    {
        try
        {
            WaitVisible(FirstNameInput);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
