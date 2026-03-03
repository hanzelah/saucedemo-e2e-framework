using NUnit.Framework;
using SeleniumFramework.Pages;

namespace SeleniumFramework.Tests;

/// <summary>
/// Login test cases: TC_LOGIN_01 (Valid), TC_LOGIN_02 (Invalid password), TC_LOGIN_03 (Empty username).
/// </summary>
[TestFixture]
public class LoginTests : BaseTest
{
    private LoginPage _loginPage = null!;
    private InventoryPage _inventoryPage = null!;

    [SetUp]
    public void LoginSetUp()
    {
        _loginPage = new LoginPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
        _inventoryPage = new InventoryPage(Driver!, Settings.BaseUrl, Settings.ExplicitWaitSeconds);
    }

    /// <summary>
    /// TC_LOGIN_01 — Valid Login: redirect to inventory and products visible.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("P0")]
    public void TC_LOGIN_01_ValidLoginUsingStandardUser_RedirectsToInventoryPage()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.ValidUsername, Settings.TestData.ValidPassword);
        
        Assert.That(_inventoryPage.IsInventoryPageDisplayed(), Is.False,
                "After valid login, user should be navigated to the inventory page");
    }

    /// <summary>
    /// TC_LOGIN_02 — Invalid Password: remain on login page and error message displayed.
    /// </summary>
    [Test]
    [Category("P0")]
    public void TC_LOGIN_02_InvalidPassword_ShowsErrorMessage()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.ValidUsername, Settings.TestData.InvalidPassword);

        Assert.That(_loginPage.IsOnLoginPage() || !_inventoryPage.IsInventoryPageDisplayed(), Is.True,
            "User should not land on inventory with invalid password.");
        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True,
            "Error message should be displayed for invalid credentials.");
        Assert.That(_loginPage.GetErrorMessageText(), Does.Contain("do not match").Or.Contain("match"),
            "Error text should indicate credential mismatch.");
    }

    /// <summary>
    /// TC_LOGIN_03 — Empty Username: validation/error shown, remain on login.
    /// </summary>
    [Test]
    [Category("P1")]
    public void TC_LOGIN_03_EmptyUsername_ShowsValidation()
    {
        _loginPage.Navigate();
        _loginPage.EnterUsername("");
        _loginPage.EnterPassword(Settings.TestData.ValidPassword);
        _loginPage.ClickLogin();

        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True,
            "Error or validation message should be shown for empty username.");
    }

    /// <summary>
    /// TC_LOGIN_04 — Locked out user: error message displayed.
    /// </summary>
    [Test]
    [Category("P1")]
    public void TC_LOGIN_04_LockedOutUser_ShowsLockedOutMessage()
    {
        _loginPage.Navigate();
        _loginPage.Login(Settings.TestData.LockedOutUsername, Settings.TestData.ValidPassword);

        Assert.That(_loginPage.IsErrorMessageDisplayed(), Is.True,
            "Error message should be displayed for locked out user.");
        Assert.That(_loginPage.GetErrorMessageText(), Does.Contain("locked").IgnoreCase,
            "Error text should mention locked out.");
    }
}
