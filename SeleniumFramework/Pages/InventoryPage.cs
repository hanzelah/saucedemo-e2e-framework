using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumFramework.Pages;

/// <summary>
/// Page object for Saucedemo inventory/products page.
/// </summary>
public class InventoryPage : BasePage
{
    private static readonly By ProductSortDropdown = By.CssSelector("[data-test='product_sort_container']");
    private static readonly By InventoryItems = By.CssSelector(".inventory_item");
    private static readonly By InventoryItemName = By.CssSelector(".inventory_item_name");
    private static readonly By AddToCartButton = By.CssSelector("button[data-test^='add-to-cart']");
    private static readonly By CartBadge = By.CssSelector(".shopping_cart_badge");

    public InventoryPage(IWebDriver driver, string baseUrl, int waitSeconds = 10)
        : base(driver, baseUrl, waitSeconds) { }

    public bool IsInventoryPageDisplayed()
    {
        try
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(WaitSeconds));
            return wait.Until(ExpectedConditions.UrlMatches("www.saucedemo.com/inventory.html"));
        }
        catch
        {
            return false;
        }
    }

    public int GetCartBadgeCount()
    {
        try
        {
            var el = WaitVisible(CartBadge);
            return int.TryParse(el.Text, out var count) ? count : 0;
        }
        catch
        {
            return 0;
        }
    }

    public InventoryPage AddFirstProductToCart()
    {
        var items = Driver.FindElements(InventoryItems);
        if (items.Count == 0) return this;
        var firstAdd = items[0].FindElement(AddToCartButton);
        WaitClickable(AddToCartButton);
        firstAdd.Click();
        return this;
    }

    public void OpenCart()
    {
        Driver.FindElement(By.CssSelector(".shopping_cart_link")).Click();
    }

    public void SelectSort(string value)
    {
        var dropdown = new SelectElement(WaitClickable(ProductSortDropdown));
        dropdown.SelectByValue(value);
    }

    public IList<string> GetProductNames()
    {
        var names = Driver.FindElements(InventoryItemName);
        return names.Select(e => e.Text.Trim()).ToList();
    }
}
