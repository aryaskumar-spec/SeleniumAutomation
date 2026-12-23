public class LocatorsPracticePage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    // ---------- Locators ----------

    private readonly By userNameField = By.Id("inputUsername");
    private readonly By passwordField = By.Name("inputPassword");
    private readonly By signInButton = By.CssSelector(".submit.signInBtn");
    private readonly By errorMessage = By.CssSelector(".error");
    private readonly By forgotPasswordLink = By.LinkText("Forgot your password?");
    private readonly By resetPasswordButton = By.CssSelector(".reset-pwd-btn");
    private readonly By nameField = By.CssSelector("input[placeholder='Name']");
    private readonly By emailField = By.CssSelector("input[placeholder='Email']");
    private readonly By phoneNumberField = By.CssSelector("input[placeholder='Phone Number']");
    private readonly By infoMessage = By.CssSelector(".infoMsg");

    private readonly By backToLogin = By.CssSelector(".go-to-login-btn");
    private readonly By rememberCheckBox = By.Id("chkboxOne");
    private readonly By helloTextLocator = By.CssSelector("h2");

    // ---------- Constructor ----------

    public LocatorsPracticePage(IWebDriver driver, WebDriverWait wait)
    {
        this.driver = driver;
        this.wait = wait;
    }

    // ---------- Login Methods ----------

    public void EnterUsername(string username)
    {
        wait.GetWebElement(userNameField).SendKeys(username);
    }

    public void EnterPassword(string password)
    {
        wait.GetWebElement(passwordField).SendKeys(password);
    }

    public void ClickSignIn()
    {
        wait.GetClickableElement(signInButton).Click();
    }

    public string GetErrorMessage()
    {
        return wait.GetWebElement(errorMessage).Text;
    }

    // ---------- Forgot Password Methods ----------

    public void ClickForgotPassword()
    {
        wait.GetClickableElement(forgotPasswordLink).Click();
    }

    public void EnterName(string name)
    {
        wait.GetWebElement(nameField).SendKeys(name);
    }

    public void EnterEmail(string email)
    {
        wait.GetWebElement(emailField).SendKeys(email);
    }

    public void EnterPhoneNumber(string phoneNumber)
    {
        wait.GetWebElement(phoneNumberField).SendKeys(phoneNumber);
    }

    public void ClickResetPassword()
    {
        wait.GetClickableElement(resetPasswordButton).Click();
    }

    public string GetGeneratedPassword()
    {
        string message = wait.GetWebElement(infoMessage).Text;

        return message.Split("'")[1];
    }

    // ---------- Back to Login Methods ----------

    public void ClickBackToLogin()
    {
        wait.GetClickableElement(backToLogin).Click();
    }

    public void SelectRememberUsername()
    {
        IWebElement checkbox = wait.WaitForElementEnabled(rememberCheckBox);

        if (!checkbox.Selected)
        {
            checkbox.Click();
        }
    }

    // ---------- Validation Methods ----------

    public string GetWelcomeMessage()
    {
        return wait.GetWebElement(helloTextLocator).Text;
    }
}
