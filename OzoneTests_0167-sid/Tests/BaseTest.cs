using OzoneTests_0167_sid.Drivers;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace OzoneTests_0167_sid.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    [SetUp]
    public void SetUp()
    {
        Driver = WebDriverFactory.CreateChromeDriver();
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                var file = Path.Combine(TestContext.CurrentContext.WorkDirectory,
                    $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(file);
                TestContext.AddTestAttachment(file, "Screenshot on failure");
            }
        }
        finally
        {
            Driver.Quit();
            Driver.Dispose();
        }
    }
}


