# OzoneTests_0167-sid

Automated UI tests for [ozone.bg](https://www.ozone.bg/), written in **C#** with **NUnit** and **Selenium WebDriver**. The code follows the **Page Object Model (POM)** design pattern.

## Requirements

| Tool | Version | Notes |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 | Includes C# and `dotnet test` |
| [Google Chrome](https://www.google.com/chrome/) | latest | The browser the tests run in |
| Visual Studio 2022 *(optional)* | 17.8+ | Workload: **.NET desktop development** |

You don't need to download ChromeDriver. **Selenium Manager** (part of Selenium 4.6+) downloads the matching driver automatically. NuGet packages restore on the first build.

### Installing on Windows (PowerShell)

```powershell
winget install Microsoft.DotNet.SDK.8
winget install Google.Chrome
```

Close PowerShell and open it again, then check the install with `dotnet --version`. It should print `8.x.x`.

## How to run the tests

### From the command line

Go to the folder that contains `OzoneTests_0167-sid.sln` and run:

```powershell
dotnet test
```

To see each test name and its result:

```powershell
dotnet test --logger "console;verbosity=normal"
```

To run only one test:

```powershell
dotnet test --filter "Name=ClickToSite_HomePageIsLoaded"
dotnet test --filter "Name=SearchMonopoly_ClickBuy_ProductIsInCart"
```

### From Visual Studio

1. Open `OzoneTests_0167-sid.sln`.
2. Open **Test → Test Explorer**.
3. Click **Run All Tests**. You can also right-click a single test and choose **Run**.

> **Note:** Chrome opens automatically for each test. Don't click in the Chrome window or close it while a test is running.

Expected output:

```
Passed ClickToSite_HomePageIsLoaded
Passed SearchMonopoly_ClickBuy_ProductIsInCart
Total tests: 2  Passed: 2
```

## What each test does

Each test opens its **own fresh Chrome window** (`[SetUp]`) and closes it at the end (`[TearDown]`). This way every test starts clean, with an empty cart, and can run on its own.

### 1. `ClickToSite_HomePageIsLoaded`

Checks that you can get from the promo landing page to the shop.

1. Opens `https://www.ozone.bg/`, which shows the promo landing page.
2. Accepts the cookie banner if it appears.
3. Clicks the **"Към сайта"** button.
4. **Verifies:**
   - the URL contains `ozone.bg/homepage.php`;
   - the search field is visible;
   - the ozone.bg logo is visible.

### 2. `SearchMonopoly_ClickBuy_ProductIsInCart`

Checks the full search → buy → cart flow.

1. Opens `https://www.ozone.bg/`, accepts cookies, and clicks **"Към сайта"**.
2. Types **`monopoly`** in the search field and submits the search.
3. **Verifies** the results page:
   - the URL contains `q=monopoly`;
   - at least one product is listed.
4. Saves the name of the first product.
5. Clicks **"Купи"** (the cart icon) on the first product.
6. **Verifies** that the cart counter in the header shows **1**.
7. Opens the cart page (`/checkout/cart/`).
8. **Verifies** that the cart contains **exactly one** product and that its name matches the product from step 4.

## Project structure

```
OzoneTests_0167-sid.sln
OzoneTests_0167-sid/
├── OzoneTests_0167-sid.csproj   NuGet packages (NUnit, Selenium, FluentAssertions)
├── Drivers/
│   └── WebDriverFactory.cs      Creates and configures ChromeDriver
├── Pages/                       Page Objects (POM)
│   ├── BasePage.cs              Shared waits, cookie-banner handling, scrolling
│   ├── LandingPage.cs           Promo page at https://www.ozone.bg/ ("Към сайта")
│   ├── HomePage.cs              Shop home page, search field
│   ├── SearchResultsPage.cs     Search results, "Купи" button, cart counter
│   └── CartPage.cs              Shopping cart ("Количка")
└── Tests/
    ├── BaseTest.cs              Opens/closes the browser; saves a screenshot on failure
    └── OzoneTests.cs            The two test cases
```

## Troubleshooting

- **A test failed.** A screenshot of the browser at the moment of failure is saved to `OzoneTests_0167-sid/bin/Debug/net8.0/<TestName>_<date>_<time>.png`. It also appears as an attachment in Test Explorer.
- **`dotnet` is not recognized.** Install the .NET 8 SDK, then reopen the terminal.
- **Chrome / driver errors.** Update Chrome to the latest version. Selenium Manager then downloads the matching driver again.
- **The site layout changed.** The element locators (`By.…`) are all in the classes in `Pages/`, so you only need to update them there.
