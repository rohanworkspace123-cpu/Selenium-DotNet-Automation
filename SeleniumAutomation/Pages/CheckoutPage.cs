
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages;

public class CheckoutPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public CheckoutPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void ClickCheckout()
    {
        IWebElement checkoutButton = wait.Until(
            d => d.FindElement(By.Id("checkout")));

        checkoutButton.Click();
    }

    public void EnterFirstName(string firstName)
    {
        wait.Until(d => d.FindElement(By.Id("first-name")))
            .SendKeys(firstName);
    }

    public void EnterLastName(string lastName)
    {
        wait.Until(d => d.FindElement(By.Id("last-name")))
            .SendKeys(lastName);
    }

    public void EnterPostalCode(string postalCode)
    {
        wait.Until(d => d.FindElement(By.Id("postal-code")))
            .SendKeys(postalCode);
    }

    public void ClickContinue()
    {
        wait.Until(d => d.FindElement(By.Id("continue")))
            .Click();
    }

    public string GetCheckoutTitle()
    {
        return wait.Until(
            d => d.FindElement(By.ClassName("title"))).Text;
    }

    public void ClickFinish()
    {
        wait.Until(d => d.FindElement(By.Id("finish")))
            .Click();
    }

    public string GetSuccessMessage()
    {
        return wait.Until(
            d => d.FindElement(By.ClassName("complete-header"))).Text;
    }
}
