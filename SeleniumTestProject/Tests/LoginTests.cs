using SeleniumTestProject.PageObjects;

namespace SeleniumTestProject.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void LoginSuccess_WithValidInput()
        {
            var loginPage = new LoginPage(driver);

            loginPage.Login("tomsmith", "SuperSecretPassword!");

            //verify success message
            Assert.IsTrue(loginPage.IsFlashMessageDisplayed(), "success message not displayed");
            Assert.That(loginPage.GetFlashMessage(), Is.EqualTo("You logged into a secure area! ×"));
        }

        [Test]
        public void InvalidLogin_ShowsErrorMessage()
        {
            var loginPage = new LoginPage(driver);

            // perform login
            loginPage.Login("testuser", "testpassword");

            // verify error message
            Assert.IsTrue(loginPage.IsFlashMessageDisplayed(), "Error message not displayed");
            Assert.That(loginPage.GetFlashMessage(), Is.EqualTo("Your username is invalid! ×"));
        }
    }
}