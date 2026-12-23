using OpenQA.Selenium.Remote;

namespace SeleniumAutomation.Tests;
public class GridTest
{
    private IWebDriver _driver;
    
    [SetUp]
    public void Setup()
    {
        var options = new ChromeOptions();
        _driver = new RemoteWebDriver(
                new Uri("http://localhost:4444"),
                options
            );
        _driver.Navigate().GoToUrl("https://rahulshettyacademy.com/client");
        _driver.Manage().Window.Maximize();
    }

    [Test] //Selenium Grid Test. Will fail if grid is not working at the time
    public void Test()
    {
        _driver.FindElement(By.Id("userEmail")).SendKeys("aryas@test.com");
        _driver.FindElement(By.Id("userPassword")).SendKeys("Aryas@123");
        _driver.FindElement(By.XPath("//input[@id='login']")).Click();
    }
}