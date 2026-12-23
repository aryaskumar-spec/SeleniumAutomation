using System.Text.Json;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace SeleniumAutomation.Tests;

public class TestConfiguration
{
    private IWebDriver _driver;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
        _driver.Manage().Window.Maximize();
        SetupExtentReports();
    }

    private void SetupExtentReports()
    {
        var extentReport = new ExtentReports();
        var spark = new ExtentSparkReporter("TestReport.html");
        extentReport.AttachReporter(spark);
        extentReport.CreateTest("Login Tests with report").Log(Status.Pass, "Test has passed");
        extentReport.Flush();
    }

        
    [Test]
    [TestCaseSource(nameof(UserDetails))]
    public void MultipleSiteLogin(AppSettings settings)
    {
        _driver.GoToSite(settings.uri);
        var loginPage = GetLoginPage(_driver, settings.siteIndex);
        loginPage.Login(settings.username, settings.password);
        _driver.Close();
    }

    private ILoginPage? GetLoginPage(IWebDriver driver, int siteIndex)
    {
        return siteIndex switch
        {
            1 => new PracticeAutomationLoginPage(driver),
            2 => new RahulShettyLoginPage(driver),
            _ => null
        };
    }

    [Test]
    public async Task RahulShettyClientLogin()
    {
        _driver.GoToSite("https://rahulshettyacademy.com/client");

        //Implicit Wait
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        var loginPage = new RahulShettyLoginPage(_driver);
        
        //Explicit Wait
        WebDriverWait driverWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10))
        {
            PollingInterval = TimeSpan.FromMilliseconds(200),
            Message = "Test field Username was not found within time frame"
        };
        driverWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var userNameField = driverWait.Until(d =>
        {
            var element = _driver.FindElement(By.Id("userEmail"));
            return (element != null && element.Displayed) ? element : null;
        });

        loginPage.Login();

        var response = await loginPage.GetLoginResponseAsync();

        Assert.That(response.IsSuccessful, Is.True, response.ErrorMessage);
        Assert.That(response.Data, Is.Not.Null);
        Assert.That(response.Data!.Message, Is.EqualTo("Login Successfully"));
        Assert.That(response.Data.Token, Is.Not.Empty);
        Assert.That(response.Data.UserId, Is.Not.Empty);

        _driver.Close();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
    }

    public static IEnumerable<AppSettings> UserDetails()
    {
        string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "appSettings.json");
        string json = File.ReadAllText(jsonFilePath);
        var settings = JsonSerializer.Deserialize<List<AppSettings>>(json);
        foreach (var setting in settings)
        {
            yield return setting;
        }
    }

    private enum DriverType
    {
        Chrome,
        Firefox,
        Edge
    }
    private IWebDriver GetWebDriver(DriverType driverType)
    {
        return driverType switch
        {
            DriverType.Chrome => new ChromeDriver(),
            DriverType.Firefox => new FirefoxDriver(),
            DriverType.Edge => new EdgeDriver(),
            _ => _driver
        };
    }
}

