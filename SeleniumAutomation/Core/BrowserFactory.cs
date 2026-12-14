
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;

namespace SeleniumAutomation.Core;

public class BrowserFactory
{
    public static IWebDriver CreateDriver(string browserName)
    {
        IWebDriver driver;

        switch (browserName.ToLower())
        {
            case "chrome":
                driver = new ChromeDriver();
                break;

            case "firefox":
                driver = new FirefoxDriver();
                break;

            case "edge":
                driver = new EdgeDriver();
                break;

            default:
                throw new ArgumentException(
                    $"Browser '{browserName}' is not supported.");
        }

        driver.Manage().Window.Maximize();

        return driver;
    }
}
