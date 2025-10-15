using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumTestProject.Utilities
{
    public class WaitHelper
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public WaitHelper(IWebDriver driver, int timeoutSeconds = 10)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        }

        // wait until element is visible
        public IWebElement WaitForElementVisible(By locator)
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(locator));
        }

        // wait until element is clickable
        public IWebElement WaitForElementClickable(By locator)
        {
            return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        }

        // wait for element exists in DOM
        public IWebElement WaitForElementExists(By locator)
        {
            return wait.Until(ExpectedConditions.ElementExists(locator));
        }

        // wait until text is present
        public bool WaitForTextPresent(By locator, string text)
        {
            return wait.Until(ExpectedConditions.TextToBePresentInElementLocated(locator, text));
        }

        // wait for element text and return cleaned version
        public string WaitForElementText(By locator)
        {
            var element = wait.Until(ExpectedConditions.ElementIsVisible(locator));
            return CleanText(element.Text);
        }

        // Helper to normalize whitespace/newlines
        private string CleanText(string text)
        {
            return text.Trim().Replace("\r", "").Replace("\n", " ");
        }
    }
}
