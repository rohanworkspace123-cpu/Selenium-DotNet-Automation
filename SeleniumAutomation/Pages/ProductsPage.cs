
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumAutomation.Pages;

public class ProductsPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public ProductsPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    // Get all products
    public IReadOnlyCollection<IWebElement> GetProducts()
    {
        return wait.Until(d =>
        {
            var products = d.FindElements(By.ClassName("inventory_item"));
            return products.Count > 0 ? products : null;
        })!;
    }

    // Sort products by price: Low to High
    public void SortProductsByPriceLowToHigh()
    {
        IWebElement sortDropdown = wait.Until(
            d => d.FindElement(By.ClassName("product_sort_container")));

        SelectElement select = new SelectElement(sortDropdown);
        select.SelectByValue("lohi");
    }

    // Add Backpack to cart
    public void AddBackpackToCart()
    {
        IWebElement button = wait.Until(
            d => d.FindElement(
                By.Id("add-to-cart-sauce-labs-backpack")));

        button.Click();
    }

    // Add Bike Light to cart
    public void AddBikeLightToCart()
    {
        IWebElement button = wait.Until(
            d => d.FindElement(
                By.Id("add-to-cart-sauce-labs-bike-light")));

        button.Click();
    }

    // Get cart quantity
    public string GetCartCount()
    {
        IWebElement cartCount = wait.Until(
            d => d.FindElement(
                By.ClassName("shopping_cart_badge")));

        return cartCount.Text;
    }
}
