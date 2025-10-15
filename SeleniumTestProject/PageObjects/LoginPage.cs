using OpenQA.Selenium;
using SeleniumTestProject.Utilities;

namespace SeleniumTestProject.PageObjects
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WaitHelper waitHelper;

        // Locators
        private By usernameField = By.Id("username");
        private By passwordField = By.Id("password");
        private By loginButton = By.CssSelector("button.radius[type='submit']");
        private By flashMessage = By.Id("flash");

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            waitHelper = new WaitHelper(this.driver);
        }

        //Actions
        
        public string GetFlashMessage()
        {
            return waitHelper.WaitForElementText(flashMessage);
        }

        public bool IsFlashMessageDisplayed()
        {
            try 
            {
                waitHelper.WaitForElementVisible(flashMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Login(string username, string password)
        {
            waitHelper.WaitForElementVisible(usernameField).SendKeys(username);
            waitHelper.WaitForElementVisible(passwordField).SendKeys(password);
            waitHelper.WaitForElementClickable(loginButton).Click();            
        }
    }
}
