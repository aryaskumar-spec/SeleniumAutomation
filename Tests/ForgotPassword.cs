using SeleniumAutomation;

public class ForgotPassword
{

    [Test]
    public void ForgotPasswordTest()
    {

        IWebDriver driver = new ChromeDriver();
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl("https://rahulshettyacademy.com/locatorspractice/");

        // ---------- Invalid Login ----------
        String username = "Arya";
        String password = "Learning@830$3m";

        var userNameField = By.Id("inputUsername");
        var passwordField = By.Name("inputPassword");
        var signInButton = By.CssSelector(".submit.signInBtn");
        var errorMessage = By.CssSelector(".error");

        wait.GetWebElement(userNameField).SendKeys(username); ;
        driver.FindElement(passwordField).SendKeys(password);
        driver.FindElement(signInButton).Click();
        wait.GetWebElement(errorMessage);

        // ---------- Forgot Password ----------
        var forgotPasswordLink = By.LinkText("Forgot your password?");
        var resetPasswordButton = By.CssSelector(".reset-pwd-btn");
        var nameField = By.CssSelector("input[placeholder='Name']");
        var emailField = By.CssSelector("input[placeholder='Email']");
        var phoneNumberField = By.CssSelector("input[placeholder='Phone Number']");
        var infoMessage = By.CssSelector(".infoMsg");

        driver.FindElement(forgotPasswordLink).Click();
        wait.GetWebElement(resetPasswordButton);
        driver.FindElement(nameField).SendKeys(username);
        driver.FindElement(emailField).SendKeys("aryas@123test.com");
        driver.FindElement(phoneNumberField).SendKeys("1234567890");
        driver.FindElement(resetPasswordButton).Click();
        wait.GetWebElement(infoMessage);

        String passwordText = driver.FindElement(infoMessage).Text;
        String[] passwordArray1 = passwordText.Split("'");
        String newPassword = passwordArray1[1].Split("'")[0];

        // ---------- Back to Login ----------
        var backToLogin = By.CssSelector(".go-to-login-btn");
        var helloTextLocator = By.CssSelector("h2");
        var rememberCheckBox = By.Id("chkboxOne");

        driver.FindElement(backToLogin).Click();

        // Wait for username field to be ready again
        wait.WaitForElementEnabled(userNameField).EnterText(username);
        wait.GetWebElement(passwordField).EnterText(newPassword);
        wait.GetWebElement(rememberCheckBox).Click();
        wait.GetWebElement(signInButton).Click();
        String helloText = wait.GetWebElement(helloTextLocator).Text;
        Assert.That(helloText.Equals("Hello " + username + ","));
        Console.WriteLine(helloText);
        driver.Quit();
    }
}