public class DropDownTest
{
    [Test]
    public void DropDownOne()
    {
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("https://rahulshettyacademy.com/dropdownsPractise");
        IWebElement staticDropDown = driver.FindElement(By.Id("ctl00_mainContent_DropDownListCurrency"));
        SelectElement dropdown = new SelectElement(staticDropDown);
        dropdown.SelectByIndex(3);  //get the option by its index
        var selectedOption = dropdown.SelectedOption.Text;
        Console.WriteLine(selectedOption);
        dropdown.SelectByText("AED");  //Value visible in UI
        Console.WriteLine(dropdown.SelectedOption.Text);
        dropdown.SelectByValue("INR");  //value of Value attribute in option tag
        Console.WriteLine(dropdown.SelectedOption.Text);
        driver.Close();
    }
}