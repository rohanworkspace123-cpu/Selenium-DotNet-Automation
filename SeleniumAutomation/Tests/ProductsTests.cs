
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Core;
using SeleniumAutomation.Pages;
using System;
using System.Threading;

namespace SeleniumAutomation.Tests;

public class ProductsTests
{
    private void Pause()
    {
        Thread.Sleep(TimeSpan.FromSeconds(3));
    }

    [Test]
    public void SortAndAddProductsToCartTest()
    {
        IWebDriver driver = BrowserFactory.CreateDriver("chrome");

        try
        {
            LoginPage loginPage = new LoginPage(driver);

            loginPage.Open();
            Pause();

            loginPage.EnterUsername("standard_user");
            Pause();

            loginPage.EnterPassword("secret_sauce");
            Pause();

            loginPage.ClickLogin();
            Pause();

            ProductsPage productsPage = new ProductsPage(driver);

            productsPage.SortProductsByPriceLowToHigh();
            Pause();

            productsPage.AddBackpackToCart();
            Pause();

            productsPage.AddBikeLightToCart();
            Pause();

            string cartCount = productsPage.GetCartCount();

            Assert.That(cartCount, Is.EqualTo("2"));

            TestContext.Out.WriteLine(
                "Successfully added two products to cart.");

            Pause();

            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            driver.Quit();
        }
    }
}
