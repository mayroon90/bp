using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace E2ETests
{
    [TestClass]
    public sealed class Test1
    {
        // .runsettings file contains test run parameters
        // e.g. URI for app
        // test context for this run

        private TestContext testContextInstance;

        // test harness uses this property to initliase test context
        public TestContext TestContext
        {
            get { return testContextInstance; }
            set { testContextInstance = value; }
        }

        // URI for web app being tested
        private String webAppUri;

        // .runsettings property overriden in vsts test runner 
        // release task to point to run settings file
        // also webAppUri overriden to use pipeline variable

        [TestInitialize]                // run before each unit test
        public void Setup()
        {
            // read URL from SeleniumTest.runsettings (configure run settings)
            //this.webAppUri = testContextInstance.Properties["webAppUri"].ToString();

            this.webAppUri = "https://bpcalculator-ggbkhjemapd4d0hd.italynorth-01.azurewebsites.net/";
        }

        [TestMethod]
        public void TestBMIUI()
        {
            String chromeDriverPath = Environment.GetEnvironmentVariable("ChromeWebDriver");
            if (chromeDriverPath is null)
            {
                chromeDriverPath = ".";                 // for IDE
            }

            using (IWebDriver driver = new ChromeDriver(chromeDriverPath))
            {
                // any exception below results in a test fail

                // navigate to URI for temperature converter
                // web app running on IIS express
                driver.Navigate().GoToUrl(webAppUri);

                // get systolic value
                IWebElement weightInStoneElement = driver.FindElement(By.Id("BP_Systolic"));
                weightInStoneElement.SendKeys("120");

                // get diastolic value
                IWebElement weightInPoundsElement = driver.FindElement(By.Id("BP_Diastolic"));
                weightInPoundsElement.SendKeys("80");

                // submit the form
                driver.FindElement(By.Id("form1")).Submit();

                // explictly wait for result with "result" item
                IWebElement BMIValueElement = new WebDriverWait(driver, TimeSpan.FromSeconds(10))
                    .Until(c => c.FindElement(By.Id("result")));

                // item comes back like "Ideal Blood Pressure"
                String bp = BMIValueElement.Text.ToString();

                StringAssert.Contains(bp, "Ideal Blood Pressure");

                driver.Quit();
            }
        }
    }
}
