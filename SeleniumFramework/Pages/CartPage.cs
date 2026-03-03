using OpenQA.Selenium;

namespace SeleniumFramework.Pages;

/// <summary>
/// Page object for Saucedemo cart page.
/// </summary>
public class CartPage : BasePage
{
    private static readonly By CartItems = By.CssSelector(".cart_item");
    private static readonly By ItemName = By.CssSelector(".inventory_item_name");
    private static readonly By CheckoutButton = By.Id("checkout");
    private static readonly By RemoveButton = By.CssSelector("button[data-test^='remove-']");

    public CartPage(IWebDriver driver, string baseUrl, int waitSeconds = 10)
        : base(driver, baseUrl, waitSeconds) { }

    public int GetCartItemCount()
    {
        return Driver.FindElements(CartItems).Count;
    }

    public IList<string> GetCartItemNames()
    {
        var items = Driver.FindElements(CartItems);
        return items.Select(i =>
        {
            try { return i.FindElement(ItemName).Text.Trim(); }
            catch { return string.Empty; }
        }).Where(s => !string.IsNullOrEmpty(s)).ToList();
    }

    public void ClickCheckout()
    {
        WaitClickable(CheckoutButton).Click();
    }

    public void RemoveFirstItem()
    {
        var removes = Driver.FindElements(RemoveButton);
        if (removes.Count > 0)
            WaitClickable(RemoveButton);
        removes[0].Click();
    }

    public bool IsOnCartPage()
    {
        try
        {
            // Cart page has Checkout button and/or URL contains cart
            if (Driver.Url.Contains("cart", StringComparison.OrdinalIgnoreCase))
                return true;
            WaitVisible(CheckoutButton);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
