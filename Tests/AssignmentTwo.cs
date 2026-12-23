public class AssignmentTwo
{
    [Test]
    public void Assigment()
    {
        /*"Launch a browser and open the URL (https://testautomationpractice.blogspot.com/)
         1.Verify the page title using assertions
         2.Select first 3 check boxes of Days
         3.Unselect the checkboxes if they are selected
         4.Navigate to the URL (https://the-internet.herokuapp.com/javascript_alerts)
         5.Verify the title
         6.Click on prompt alert and enter the value 'Welcome' in input box and close the alert by clicking ok button"*/
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://testautomationpractice.blogspot.com/");
        Assert.That(driver.Title.Equals("Automation Testing Practice"));
        IWebElement daysGroup = driver.FindElement(By.XPath("//div[label[@for='days']]"));
        var checkboxes = daysGroup.FindElements(By.XPath(".//input[@type='checkbox']"));
        foreach (var checkbox in checkboxes)
        {
            checkbox.Click();
        }
        foreach (var checkbox in checkboxes)
        {
            if (checkbox.Selected)
            {
                checkbox.Click();
            }
        }
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
        Assert.That(driver.Title.Equals("The Internet"));
        driver.FindElement(By.XPath("//button[text()='Click for JS Prompt']")).Click();
        IAlert prompt = driver.SwitchTo().Alert();
        prompt.SendKeys("Arya");
        prompt.Accept();
        driver.Close();
    }

    [Test]
    public void Sibling()
    {
        WebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl("https://rahulshettyacademy.com/AutomationPractice/");
        //driver.navigate().to("https://google.com");
        //driver.navigate().back();
        //driver.navigate().forward();
        Console.WriteLine(driver.FindElement(By.XPath("//header/div/button[1]/following-sibling::button[1]")).Text);
        Console.WriteLine(driver.FindElement(By.XPath("//header/div/button[1]/parent::div/button[2]")).Text);
        driver.Close();
    }
}