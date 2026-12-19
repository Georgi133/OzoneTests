using OpenQA.Selenium;

namespace OzoneTests_0167_sid.Pages;

public class SearchResultsPage : BasePage
{
    private static readonly By ResultItems = By.CssSelector("li.ais-Hits-item");
    private static readonly By ItemTitle = By.CssSelector(".title-container .title");
    private static readonly By ItemBuyButton = By.CssSelector("a.add-to-cart");
    private static readonly By CartCounter = By.CssSelector(".mini-cart .notification");

    public SearchResultsPage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsLoaded()
    {
        try
        {
            Wait.Until(d => d.Url.Contains("catalogsearch/result"));
            WaitForPageLoad();
            return WaitForVisible(ResultItems).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public int ResultsCount => Driver.FindElements(ResultItems).Count;

    public string GetProductTitle(int index = 0) =>
        Driver.FindElements(ResultItems)[index].FindElement(ItemTitle).Text.Trim();

    public int CartItemsCount =>
        int.TryParse(Driver.FindElement(CartCounter).Text.Trim(), out var count) ? count : 0;

    /// <summary>Clicks the "Купи" (cart icon) button of the product and waits for the cart counter to increase.</summary>
    public SearchResultsPage ClickBuy(int index = 0)
    {
        var countBefore = CartItemsCount;
        var buyButton = Driver.FindElements(ResultItems)[index].FindElement(ItemBuyButton);
        ScrollIntoView(buyButton);
        Wait.Until(_ => buyButton.Displayed && buyButton.Enabled);
        buyButton.Click();
        Wait.Until(_ => CartItemsCount > countBefore);
        return this;
    }

    public CartPage OpenCart()
    {
        Driver.Navigate().GoToUrl(CartPage.Url);
        return new CartPage(Driver);
    }
}
