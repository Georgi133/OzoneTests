using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace OzoneTests_0167_sid.Pages;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    public string Title => Driver.Title;

    public string CurrentUrl => Driver.Url;

    // Pick the first visible match: some sites render duplicate (desktop/mobile) elements.
    protected IWebElement WaitForVisible(By locator) =>
        Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed))!;

    protected IWebElement WaitForClickable(By locator) =>
        Wait.Until(d => d.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled))!;

    protected void WaitForPageLoad() =>
        Wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");

    private static readonly By AcceptCookiesButton = By.CssSelector("a.cookiepopup-button_1");

    /// <summary>Accepts the cookie banner if it is shown, so it does not cover elements we click.</summary>
    public void AcceptCookiesIfShown()
    {
        try
        {
            var shortWait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            var button = shortWait.Until(d =>
            {
                var buttons = d.FindElements(AcceptCookiesButton);
                return buttons.FirstOrDefault(b => b.Displayed);
            });
            button?.Click();
        }
        catch (WebDriverTimeoutException)
        {
            // Banner not shown (cookies already accepted).
        }
    }

    protected void ScrollIntoView(IWebElement element) =>
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
}
