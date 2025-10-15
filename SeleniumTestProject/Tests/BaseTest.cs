using OpenQA.Selenium;
using SeleniumTestProject.Utilities;

namespace SeleniumTestProject.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        private Config config;

        [SetUp]
        public void Setup()
        {
            config = ConfigReader.LoadConfig();

            driver = DriverFactory.CreateDriver(config.Browser);
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl(config.BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }            
        }
    }
}
