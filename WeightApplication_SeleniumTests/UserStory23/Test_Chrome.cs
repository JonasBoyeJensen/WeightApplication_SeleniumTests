using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V156.Page;
using OpenQA.Selenium.Support.UI;

[TestClass]
public class LoginButtonTests
{
    private IWebDriver driver = null!;
    private WebDriverWait wait = null!;

    private const string AppUrl = "http://localhost:5500/index.html";
    private const string TestEmail = "test@example.com";
    private const string TestPassword = "testpassword";

    [TestInitialize]
    public void Setup()
    {
        driver = new ChromeDriver();
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        driver.Navigate().GoToUrl(AppUrl);

        // Starter testen som logget ud
        ((IJavaScriptExecutor)driver)
            .ExecuteScript("sessionStorage.clear();");

        driver.Navigate().Refresh();
    }

    [TestCleanup]
    public void Cleanup()
    {
        driver.Quit();
        driver.Dispose();
    }

    [TestMethod]
    public void Login()
    {
        // Act
        driver.FindElement(By.Id("open-login-button")).Click();
        Thread.Sleep(2000); // Wait for the login modal to appear
        driver.FindElement(By.Id("login-email"))
    .SendKeys("jad@gmail.com");

        driver.FindElement(By.Id("login-password"))
            .SendKeys("23");
        driver.FindElement(By.Id("login-submit")).Click();
        Thread.Sleep(2000); // Wait for the login process to complete

        Assert.IsTrue(driver.FindElement(By.Id("logout-button")).Displayed);
    }

    [TestMethod]
    public void showLoginModal_WhenClickingLoginButton()
    {
        // Act
        driver.FindElement(By.Id("open-login-button")).Click();
        Thread.Sleep(2000); // Wait for the login modal to appear
        // Assert
        Assert.IsTrue(driver.FindElement(By.Id("login-modal")).Displayed);
    }

    [TestMethod]
    public void showLoginButton()
    {
        // Assert
        Assert.IsTrue(driver.FindElement(By.Id("open-login-button")).Displayed);
    }

    [TestMethod]
    public void showCreateUserButton()
    {
        // Assert
        Assert.IsTrue(driver.FindElement(By.Id("open-signup-button")).Displayed);
    }

}