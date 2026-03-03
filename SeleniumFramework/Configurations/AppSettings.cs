namespace SeleniumFramework.Configurations;

/// <summary>
/// Strongly-typed configuration loaded from appsettings.json.
/// Avoids hard-coded values and supports multiple environments.
/// </summary>
public class AppSettings
{
    public string Browser { get; set; } = "chrome";
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public bool Headless { get; set; }
    public int ImplicitWaitSeconds { get; set; }
    public int ExplicitWaitSeconds { get; set; } = 10;
    public int PageLoadTimeoutSeconds { get; set; } = 30;
    public bool ScreenshotOnFailure { get; set; } = true;
    public TestDataSettings TestData { get; set; } = new();
}

public class TestDataSettings
{
    public string ValidUsername { get; set; } = "standard_user";
    public string ValidPassword { get; set; } = "secret_sauce";
    public string InvalidPassword { get; set; } = "invalid_password";
    public string LockedOutUsername { get; set; } = "locked_out_user";
    public string CheckoutFirstName { get; set; } = "John";
    public string CheckoutLastName { get; set; } = "Doe";
    public string CheckoutPostalCode { get; set; } = "12345";
}
