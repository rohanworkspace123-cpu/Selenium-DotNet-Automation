
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages;

public class CartPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public CartPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    public void OpenCart()
    {
        IWebElement cartLink = wait.Until(
            d => d.FindElement(By.ClassName("shopping_cart_link")));

        cartLink.Click();
    }

    public string GetCartTitle()
    {
        IWebElement title = wait.Until(
            d => d.FindElement(By.ClassName("title")));

        return title.Text;
    }

    public IReadOnlyCollection<IWebElement> GetCartProducts()
    {
        return wait.Until(d =>
        {
            var products = d.FindElements(By.ClassName("cart_item"));
            return products.Count > 0 ? products : null;
        })!;
    }

    public void RemoveBackpack()
    {
        IWebElement removeButton = wait.Until(
            d => d.FindElement(By.Id("remove-sauce-labs-backpack")));

        removeButton.Click();
    }

    public string GetRemainingCartCount()
    {
        var badges = driver.FindElements(
            By.ClassName("shopping_cart_badge"));

        return badges.Count > 0 ? badges.First().Text : "0";
    }
}
