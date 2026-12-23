
public class Spicejet
{
    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;

    public Spicejet(IWebDriver driver)
    {
        _driver = driver;
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }
    IWebElement FromCityField => _driver.FindElement(By.XPath("//div[@data-focusable='true' and .//div[normalize-space(text())='From']]"));
    IWebElement DestinationCityField => _driver.FindElement(By.XPath("//div[@data-focusable='true' and .//div[normalize-space(text())='To']]"));

    public void SelectCity(string cityName)
    {
        string xpath = $"//div[@data-focusable='true' and .//div[normalize-space(text())='{cityName}']]";
        IWebElement city = _wait.Until(d => {
            IWebElement element = d.FindElement(By.XPath(xpath));
            return element.Displayed && element.Enabled ? element : null;
        });
        city.Click();
    }

    public void SelectFromCityField()
    {
        IWebElement city = _wait.Until(d => {
            IWebElement element = d.FindElement(By.XPath("//div[@data-focusable='true' and .//div[normalize-space(text())='From']]"));
            return element.Displayed && element.Enabled ? element : null;
        });
        city.Click();
    }

    public void SelectDestinationCityField()
    {
        IWebElement city = _wait.Until(d => {
            IWebElement element = d.FindElement(By.XPath("//div[@data-focusable='true' and .//div[normalize-space(text())='To']]"));
            return element.Displayed && element.Enabled ? element : null;
        });
        city.Click();
    }
}

