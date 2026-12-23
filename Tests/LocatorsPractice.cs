public class LocatorsPractice
{
    private IWebDriver driver;
    private WebDriverWait wait;
    private LocatorsPracticePage loginPage;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();

        driver.Manage().Window.Maximize();

        driver.Navigate().GoToUrl("https://rahulshettyacademy.com/locatorspractice/");

        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        loginPage = new LocatorsPracticePage(driver, wait);
    }

    [Test]
    public void LoginWithForgotPassword()
    {
        // ---------- Invalid Login ----------
        //Arrange

        string username = "Arya";
        string password = "Learning@830$3m";

        loginPage.EnterUsername(username);
        loginPage.EnterPassword(password);
        loginPage.ClickSignIn();

        string error = loginPage.GetErrorMessage();
        Console.WriteLine(error);

        // ---------- Forgot Password ----------
        //Act
        
        loginPage.ClickForgotPassword();

        loginPage.EnterName(username);
        loginPage.EnterEmail("aryas@123test.com");
        loginPage.EnterPhoneNumber("1234567890");

        loginPage.ClickResetPassword();

        string newPassword = loginPage.GetGeneratedPassword();

        Console.WriteLine("Generated Password: " + newPassword);

        // ---------- Back to Login ----------

        loginPage.ClickBackToLogin();

        loginPage.EnterUsername(username);
        loginPage.EnterPassword(newPassword);

        loginPage.SelectRememberUsername();

        loginPage.ClickSignIn();

        // ---------- Validate Successful Login ----------

        //Assert
        Assert.That(loginPage.GetWelcomeMessage().Equals("Hello " + username + ","));
    }

    [TearDown]
    public void TearDown()
    {
        driver?.Quit();
    }
}