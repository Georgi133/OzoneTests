using OpenQA.Selenium;

namespace OzoneTests_0167_sid.Pages;

/// <summary>The shopping cart ("Количка") page.</summary>
public class CartPage : BasePage
{
    public const string Url = "https://www.ozone.bg/checkout/cart/";

    private static readonly By CartItemTitles = By.CssSelector("#shopping-cart-table .cart-row.item a.item-title");

    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    public bool IsLoaded()
    {
        try
        {
            WaitForPageLoad();
            return WaitForVisible(CartItemTitles).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public IReadOnlyList<string> ProductTitles =>
        Driver.FindElements(CartItemTitles).Select(e => e.Text.Trim()).ToList();
}
