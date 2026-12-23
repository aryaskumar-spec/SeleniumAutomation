public static class WaitExtensions
{
    // Wait until element is visible
    public static IWebElement GetWebElement(
        this WebDriverWait wait, By locator)
    {
        return wait.Until(d =>
        {
            var elements = d.FindElements(locator);

            return elements.FirstOrDefault(e => e.Displayed);
        });
    }

    // Wait until element is visible and enabled
    public static IWebElement GetClickableElement(
        this WebDriverWait wait, By locator)
    {
        return wait.Until(d =>
        {
            var elements = d.FindElements(locator);

            return elements.FirstOrDefault(
                e => e.Displayed && e.Enabled);
        });
    }

    // Wait until element disappears
    public static void WaitForElementToDisappear(
        this WebDriverWait wait, By locator)
    {
        wait.Until(d =>
            d.FindElements(locator).All(e => !e.Displayed));
    }

    // Wait until element is present in DOM
    public static IWebElement WaitForElementPresent(
        this WebDriverWait wait, By locator)
    {
        return wait.Until(d =>
            d.FindElements(locator).FirstOrDefault());
    }

    public static IWebElement WaitForElementEnabled(this WebDriverWait wait, By locator)
    {
        IWebElement element = wait.Until(d =>
        {
            var elements = d.FindElements(locator);

            if (elements.Count == 0)
                return null;

            var ele = elements[0];

            if (!ele.Displayed || !ele.Enabled)
                return null;

            IJavaScriptExecutor js = (IJavaScriptExecutor)d;

            // Check whether another element is covering the target
            bool isClickable = (bool)js.ExecuteScript(@"
            var element = arguments[0];
            var rect = element.getBoundingClientRect();

            var x = rect.left + rect.width / 2;
            var y = rect.top + rect.height / 2;

            var topElement = document.elementFromPoint(x, y);

            return topElement === element || element.contains(topElement);", ele);

            return isClickable ? ele : null;
        });

        return element;
    }
}
