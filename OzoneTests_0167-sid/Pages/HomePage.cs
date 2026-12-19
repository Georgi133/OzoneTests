using OpenQA.Selenium;

namespace OzoneTests_0167_sid.Pages;

/// <summary>The ozone.bg shop home page (/homepage.php) with the search bar in the header.</summary>
public class HomePage : BasePage
{
    private static readonly By Logo = By.CssSelector("img[alt='ozone.bg'][src*='ozone.svg']");
    // Algolia replaces the original #search input with its own autocomplete box (one for desktop, one for mobile).
    private static readonly By SearchField = By.CssSelector("input.aa-Input");
    private static readonly By SearchButton = By.CssSelector("button.aa-SubmitButton");

    public HomePage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsLoaded()
    {
        try
        {
            Wait.Until(d => d.Url.Contains("homepage.php"));
            WaitForPageLoad();
            AcceptCookiesIfShown();
            return WaitForVisible(SearchField).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool IsLogoDisplayed()
    {
        try
        {
            return WaitForVisible(Logo).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public HomePage TypeInSearch(string text)
    {
        var field = WaitForClickable(SearchField);
        field.Clear();
        field.SendKeys(text);
        return this;
    }

    public SearchResultsPage ClickSearch()
    {
        WaitForClickable(SearchButton).Click();
        return new SearchResultsPage(Driver);
    }

    public SearchResultsPage SearchFor(string text) => TypeInSearch(text).ClickSearch();
}
