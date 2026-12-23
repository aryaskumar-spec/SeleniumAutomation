namespace SeleniumAutomation.Tests;

public class LoginTest
{
    private IWebDriver _driver;
    private RahulShettyLoginPage _loginPage;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();
    }
       
    [Test]
    public void LoginTests()
    {
        var siteDetails = CustomMethods.GetSiteDetails().Last();
        _driver.GoToSite(siteDetails.uri);
        _loginPage = new RahulShettyLoginPage(_driver);
        _loginPage.Login(siteDetails.username, siteDetails.password);
        WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        wait.Until(driver => driver.Url.Contains("/dashboard/"));
        Console.WriteLine(_driver.Url);
        Assert.That(_driver.Url, Does.Contain("/dashboard/"));
    }

    [Test]
    public void SpiceJet()
    {
        _driver.Navigate().GoToUrl("http://spicejet.com");
        var fromCity = _driver.FindElements(By.XPath("//div[@class='css-1dbjc4n r-18u37iz r-1g40b8q'] //div[@class='css-1dbjc4n r-1awozwy r-18u37iz r-1wtj0ep'] //input")).First();
        var toCity = _driver.FindElements(By.XPath("//div[@class='css-1dbjc4n r-18u37iz r-1g40b8q'] //div[@class='css-1dbjc4n r-1awozwy r-18u37iz r-1wtj0ep'] //input")).Last();
        fromCity.Click();
        _driver.FindElements(By.XPath("//div[@class='css-1dbjc4n r-1awozwy r-1loqt21 r-18u37iz r-1wtj0ep r-b5h31w r-rnv2vh r-5njf8e r-1otgn73']")).First().Click();
        toCity.Click();
        Thread.Sleep(2000);
        _driver.FindElement(By.XPath("//div[@class='css-1dbjc4n r-1awozwy r-1loqt21 r-18u37iz r-1wtj0ep r-b5h31w r-rnv2vh r-5njf8e r-1otgn73']")).Click();
        Thread.Sleep(2000);
    }

    [Test]
    public void SpiceJetPom()
    {
        var spiceJetPage = new Spicejet(_driver);
        _driver.Navigate().GoToUrl("http://spicejet.com");
        spiceJetPage.SelectFromCityField();
        spiceJetPage.SelectCity("Agra");
        spiceJetPage.SelectDestinationCityField();
        spiceJetPage.SelectCity("Ahmedabad");
        Thread.Sleep(5000);
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }
}

