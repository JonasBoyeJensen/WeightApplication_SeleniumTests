using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;


namespace SeleniumTest.Userstory24;

[TestClass]
public class US24_Test_Chrome
{
    private IWebDriver driver = null!;

    private const string DropdownItems = "button.list-group-item-action";

    [TestInitialize]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Navigate().GoToUrl("http://127.0.0.1:5500/calculator.html");
    }

    [TestCleanup]
    public void Cleanup()
    {
        driver.Quit();
    }

    [TestMethod]
    public void ListResults_FromTyping_InSearchBar()
    {
        // Act
        IWebElement searchBar = driver.FindElement(By.Id("ingredient-search"));
        searchBar.SendKeys("r");
        System.Threading.Thread.Sleep(2000); // Wait for the results to load
        // Assert
        IList<IWebElement> results = driver.FindElements(By.Id("ingredient-results"));
        Assert.IsTrue(results.Count > 0);
    }

    [TestMethod]
    public void AddIngredient_ToPlate()
    {
        // Act
        IWebElement searchBar = driver.FindElement(By.Id("ingredient-search"));
        searchBar.SendKeys("Oksekød");
        Thread.Sleep(5000); // Wait for the results to load
        IWebElement oksekød = driver.FindElements(By.CssSelector(DropdownItems)).First(e => e.Text.Trim() == "Hakket oksekød");
        oksekød.Click();
        Thread.Sleep(5000); // Wait for the results to load


        // Assert
        IList<IWebElement> results = driver.FindElements(By.Id("picked-ingredient"));
        Assert.IsTrue(results.Count > 0);
    }

}
