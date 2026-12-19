using OzoneTests_0167_sid.Pages;
using FluentAssertions;

namespace OzoneTests_0167_sid.Tests;

[TestFixture]
public class OzoneTests : BaseTest
{
    [Test]
    [Description("Open https://www.ozone.bg/, click 'Към сайта' and verify the shop home page is loaded.")]
    public void ClickToSite_HomePageIsLoaded()
    {
        var homePage = new LandingPage(Driver).Open().ClickToSite();

        homePage.IsLoaded().Should().BeTrue("the search field should be visible on the shop home page");
        homePage.IsLogoDisplayed().Should().BeTrue("the ozone.bg logo should be visible");
        homePage.CurrentUrl.Should().Contain("ozone.bg/homepage.php");
    }

    [Test]
    [Description("Search for 'monopoly', click 'Купи' on the first product and verify it is in the cart.")]
    public void SearchMonopoly_ClickBuy_ProductIsInCart()
    {
        var homePage = new LandingPage(Driver).Open().ClickToSite();
        homePage.IsLoaded().Should().BeTrue("the home page must load before searching");

        var resultsPage = homePage.SearchFor("monopoly");
        resultsPage.IsLoaded().Should().BeTrue("search results should be displayed");
        resultsPage.CurrentUrl.Should().Contain("q=monopoly");
        resultsPage.ResultsCount.Should().BeGreaterThan(0);

        var productTitle = resultsPage.GetProductTitle();
        resultsPage.ClickBuy();
        resultsPage.CartItemsCount.Should().Be(1, "the cart icon counter should show the added product");

        var cartPage = resultsPage.OpenCart();
        cartPage.IsLoaded().Should().BeTrue("the cart should contain the added product");
        cartPage.ProductTitles.Should().ContainSingle().Which.Should().Be(productTitle);
    }
}
