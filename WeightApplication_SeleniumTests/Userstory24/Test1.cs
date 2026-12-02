using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace SeleniumTest.Userstory24;

[TestClass]
public class US24_Test1_Chrome
{
    [TestMethod]
    public void ListResults_FromTyping_InSearchBar()
    {
        // Arrange
        ChromeOptions options = new ChromeOptions();
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("http://127.0.0.1:5500/calculator.html"); // Replace with the actual URL
        // Act
        IWebElement searchBar = driver.FindElement(By.Id("ingredient-search")); // Replace with the actual ID of the search bar
        searchBar.SendKeys("r");
        System.Threading.Thread.Sleep(2000); // Wait for the results to load
        // Assert
        IList<IWebElement> results = driver.FindElements(By.Id("ingredient-results")); // Replace with the actual class name of the result items
        Assert.IsTrue(results.Count > 0);
        // Clean up
        driver.Quit();
    }
}
