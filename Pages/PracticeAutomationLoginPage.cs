using SeleniumAutomation;

public class PracticeAutomationLoginPage(IWebDriver driver) : ILoginPage
{
    IWebElement UserName => driver.FindElement(By.Id("username"));
    IWebElement Password => driver.FindElement(By.Id("password"));
    IWebElement LoginButton => driver.FindElement(By.XPath("//button[@id='submit']"));

    public void Login(string username, string password)
    {
        UserName.EnterText(username);
        Password.EnterText(password);
        LoginButton.Click();
    }
}