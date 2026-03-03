using NUnit.Framework;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

/// <summary>
/// Checkout test cases: TC_CHECKOUT_01 (Full flow), TC_CHECKOUT_02 (Missing first name), TC_CHECKOUT_03 (Cancel).
/// </summary>
[TestFixture]
public class CheckoutTests : BaseTest
{
    private LoginPage _loginPage = null!;
    private InventoryPage _inventoryPage = null!;
    private CartPage _cartPage = null!;
    private CheckoutPage _checkoutPage = null!;

    [SetUp]
    public void CheckoutSetUp()
    {
        _loginPage = new LoginPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
        _inventoryPage = new InventoryPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
        _cartPage = new CartPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
        _checkoutPage = new CheckoutPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
    }

    /// <summary>
    /// TC_CHECKOUT_01 — Successful purchase: login, add to cart, fill info, finish, confirm.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("P0")]
    public void TC_CHECKOUT_01_SuccessfulPurchase_ShowsThankYou()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.ValidUsername, Settings.TestData.ValidPassword);
        _inventoryPage.AddFirstProductToCart();
        _inventoryPage.OpenCart();
        _cartPage.ClickCheckout();

        _checkoutPage.FillInformation(
            Settings.TestData.CheckoutFirstName,
            Settings.TestData.CheckoutLastName,
            Settings.TestData.CheckoutPostalCode);
        _checkoutPage.ClickContinue();
        _checkoutPage.ClickFinish();

        Assert.That(_checkoutPage.IsCheckoutCompleteDisplayed(), Is.True,
            "Checkout complete message (e.g. 'Thank you for your order') should be displayed.");
    }

    /// <summary>
    /// TC_CHECKOUT_02 — Missing first name: validation error on information step.
    /// </summary>
    [Test]
    [Category("P1")]
    public void TC_CHECKOUT_02_MissingFirstName_ShowsValidationError()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.ValidUsername, Settings.TestData.ValidPassword);
        _inventoryPage.AddFirstProductToCart();
        _inventoryPage.OpenCart();
        _cartPage.ClickCheckout();

        _checkoutPage.EnterFirstName("");
        _checkoutPage.EnterLastName(Settings.TestData.CheckoutLastName);
        _checkoutPage.EnterPostalCode(Settings.TestData.CheckoutPostalCode);
        _checkoutPage.ClickContinue();

        // Saucedemo may show [data-test=error] or rely on HTML5 validation (stay on step one)
        Assert.That(_checkoutPage.IsValidationErrorDisplayed(), Is.True,
            "Validation error or remaining on information step should occur when first name is missing.");
        var errorText = _checkoutPage.GetValidationErrorText();
        if (!string.IsNullOrEmpty(errorText))
            Assert.That(errorText, Does.Contain("First Name").IgnoreCase,
                "Error message should reference First Name when present.");
    }

    /// <summary>
    /// TC_CHECKOUT_03 — Cancel checkout: return to cart with items intact.
    /// </summary>
    [Test]
    [Category("P2")]
    public void TC_CHECKOUT_03_CancelCheckout_ReturnsToCart()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.ValidUsername, Settings.TestData.ValidPassword);
        _inventoryPage.AddFirstProductToCart();
        _inventoryPage.OpenCart();
        var countBefore = _cartPage.GetCartItemCount();
        _cartPage.ClickCheckout();

        _checkoutPage.ClickCancel();

        Assert.That(_cartPage.IsOnCartPage(), Is.True, "Should be back on cart page.");
        Assert.That(_cartPage.GetCartItemCount(), Is.EqualTo(countBefore),
            "Cart should still have the same number of items after cancel.");
    }
}
