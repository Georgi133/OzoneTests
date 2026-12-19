using OpenQA.Selenium;

namespace OzoneTests_0167_sid.Pages;

/// <summary>The promo landing page shown at https://www.ozone.bg/ before entering the shop.</summary>
public class LandingPage : BasePage
{
    public const string Url = "https://www.ozone.bg/";

    // The button text is "Kъм сайта" (starts with a Latin "K"), so it is located by id, not by text.
    private static readonly By ToSiteButton = By.CssSelector("#back-to-site .clever-link");

    public LandingPage(IWebDriver driver) : base(driver)
    {
    }

    public LandingPage Open()
    {
        Driver.Navigate().GoToUrl(Url);
        WaitForPageLoad();
        AcceptCookiesIfShown();
        return this;
    }

    public HomePage ClickToSite()
    {
        WaitForClickable(ToSiteButton).Click();
        return new HomePage(Driver);
    }
}
