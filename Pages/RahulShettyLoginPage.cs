using RestSharp;
using SeleniumAutomation;

public class RahulShettyLoginPage(IWebDriver driver) : ILoginPage
{
    //private IWebDriver driver;   //not required after C# 9.0, we can use the primary constructor to initialize the driver

    //public LoginPage(IWebDriver driver)
    //{
        //this.driver = driver;
    //}

    IWebElement UserName => driver.FindElement(By.Id("userEmail"));
    IWebElement Password => driver.FindElement(By.Id("userPassword"));
    IWebElement LoginButton => driver.FindElement(By.XPath("//input[@id='login']"));

    string _username = "aryas@test.com";
    string _password = "Aryas@123";

    public void Login()
    {
        UserName.EnterText(_username);
        Password.EnterText(_password);
        LoginButton.Click();
    }

    public void Login(string username, string password)
    {
        UserName.EnterText(username);
        Password.EnterText(password);
        LoginButton.Click();
    }

    public async Task<RestResponse<LoginResponse>> GetLoginResponseAsync()
    {
        return await RestApiClient.PostAsync<LoginResponse>(
            "https://rahulshettyacademy.com",
            "/api/ecom/auth/login",
            new { userEmail = _username, userPassword = _password });
    }
}