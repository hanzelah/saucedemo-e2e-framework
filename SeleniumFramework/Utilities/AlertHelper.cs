using OpenQA.Selenium;

namespace SeleniumFramework.Utilities;

/// <summary>
/// Handles browser dialogs (e.g. Google Password Manager "Change your password" / data breach).
/// Supports both JS alerts and in-page overlay with "OK" button so E2E tests are not blocked.
/// </summary>
public static class AlertHelper
{
    /// <summary>
    /// Accept any present browser alert (clicks OK). No-op if no alert is present.
    /// </summary>
    public static void AcceptAlertIfPresent(IWebDriver driver)
    {
        try
        {
            var alert = driver.SwitchTo().Alert();
            alert.Accept();
        }
        catch (NoAlertPresentException)
        {
            // No alert — nothing to do
        }
    }

    /// <summary>
    /// Closes the "Change your password" / data breach dialog (e.g. Google Password Manager).
    /// Tries: (1) standard alert Accept, (2) in-page "OK" button, (3) "OK" inside shadow DOM.
    /// Call after navigating to login, after entering password, or after clicking login.
    /// </summary>
    public static void DismissPasswordBreachDialogIfPresent(IWebDriver driver)
    {
        AcceptAlertIfPresent(driver);

        try
        {
            // Give overlay a moment to render, then try to click OK (retry a few times)
            for (var attempt = 0; attempt < 4; attempt++)
            {
                if (attempt > 0)
                    Thread.Sleep(400);

                if (TryClickOkButton(driver))
                    return;
            }
        }
        catch
        {
            // Dialog may not be present; no-op
        }
    }

    private static bool TryClickOkButton(IWebDriver driver)
    {
        try
        {
            // In-page OK button (main document) — Google's overlay may be in DOM
            var okSelectors = new[]
            {
                "//button[normalize-space(translate(text(),'ok','OK'))='OK']",
                "//*[@role='button' and normalize-space(translate(text(),'ok','OK'))='OK']",
                "//input[@type='button' or @type='submit'][normalize-space(@value)='OK']",
                "//*[contains(@class,'button') and normalize-space(text())='OK']"
            };
            foreach (var xpath in okSelectors)
            {
                try
                {
                    var elements = driver.FindElements(By.XPath(xpath));
                    foreach (var el in elements)
                    {
                        if (el.Displayed && el.Enabled)
                        {
                            el.Click();
                            return true;
                        }
                    }
                }
                catch
                {
                    // ignore and try next
                }
            }

            // Shadow DOM (Chrome's password manager dialog is often in a shadow root)
            var script = @"
(function(){
  function findAndClickOk(root) {
    if (!root) return false;
    var buttons = root.querySelectorAll('button, [role=""button""]');
    for (var i = 0; i < buttons.length; i++) {
      var t = (buttons[i].innerText || buttons[i].textContent || '').trim().toUpperCase();
      if (t === 'OK') {
        buttons[i].click();
        return true;
      }
    }
    var all = root.querySelectorAll('*');
    for (var j = 0; j < all.length; j++) {
      if (all[j].shadowRoot && findAndClickOk(all[j].shadowRoot)) return true;
    }
    return false;
  }
  return findAndClickOk(document.body);
})();
";
            if (driver is IJavaScriptExecutor js)
            {
                var clicked = js.ExecuteScript(script);
                if (true.Equals(clicked))
                    return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }
}
