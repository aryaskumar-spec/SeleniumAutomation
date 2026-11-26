
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
namespace SeleniumAutomation;
using Newtonsoft.Json;
using System.IO;

public class TestConfiguration
{
    [SetUp]
    public void Setup()
    {
    }

    [Category("Smoke")]
    [Test]
    public void GoogleNavigate()
    {
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://www.google.com");
        driver.Manage().Window.Maximize();
        IWebElement searchBox = driver.FindElement(By.Name("q"));
        searchBox.SendKeys("Selenium");
        searchBox.SendKeys(Keys.Return);
        List<int> numbers = new List<int> { 23, 34, 373, 464, 369 };
        Console.WriteLine(numbers.LastOrDefault(x => x > 23));
        //sortedArrays = numbers.OrderDescending();
    }

    public T Display<T>(T value)
    {
        Console.WriteLine(value);
        return value;
    }

    [Category("Smoke")]
    [Test]
    public void EaappLogin()
    {
        string json = File.ReadAllText("appSettings.json");
        AppSettings settings = JsonConvert.DeserializeObject<AppSettings>(json);
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl(settings.uri);
        IWebElement username = driver.FindElement(By.Id("username"));
        IWebElement password = driver.FindElement(By.Id("password"));
        IWebElement loginButton = driver.FindElement(By.XPath("//button[@id='submit']"));
        username.SendKeys(settings.username);
        password.SendKeys(settings.password);
        loginButton.Click();
        driver.Close();
    }
}

