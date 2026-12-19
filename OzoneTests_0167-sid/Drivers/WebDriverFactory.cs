using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace OzoneTests_0167_sid.Drivers;

public static class WebDriverFactory
{
    public static IWebDriver CreateChromeDriver()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--lang=en-US");
        // Hide the "controlled by automated software" flags from the site.
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddExcludedArgument("enable-automation");

        // Selenium Manager (built into Selenium 4.6+) resolves the matching chromedriver automatically.
        IWebDriver driver = new ChromeDriver(options);
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        return driver;
    }
}


