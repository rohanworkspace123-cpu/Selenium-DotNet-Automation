
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages;

public class BasePage
{
    protected readonly IWebDriver driver;
    protected readonly WebDriverWait wait;

    public BasePage(IWebDriver driver)
    {
        this.driver = driver;

        wait = new WebDriverWait(
            driver,
            TimeSpan.FromSeconds(10)
        );
    }

    // Find an element
    protected IWebElement Find(By locator)
    {
        return wait.Until(
            d => d.FindElement(locator)
        );
    }

    // Click an element
    protected void Click(By locator)
    {
        Find(locator).Click();
    }

    // Enter text into an input
    protected void Type(By locator, string text)
    {
        IWebElement element = Find(locator);

        element.Clear();
        element.SendKeys(text);
    }

    // Get visible text
    protected string GetText(By locator)
    {
        return Find(locator).Text;
    }

    // Find multiple elements
    protected IReadOnlyCollection<IWebElement> FindAll(By locator)
    {
        return driver.FindElements(locator);
    }
}
