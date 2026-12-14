
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAutomation.Pages;
using System;
using System.Threading;

namespace SeleniumAutomation.Tests;

public class ProductsTests
{
    // Pause for 3 seconds between browser actions
    private void Pause()
    {
        Thread.Sleep(TimeSpan.FromSeconds(3));
    }

    [Test]
    public void SortAndAddProductsToCartTest()
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            // Step 1: Create LoginPage object
            LoginPage loginPage = new LoginPage(driver);

            // Step 2: Open SauceDemo website
            loginPage.Open();
            Pause();

            // Step 3: Enter username
            loginPage.EnterUsername("standard_user");
            Pause();

            // Step 4: Enter password
            loginPage.EnterPassword("secret_sauce");
            Pause();

            // Step 5: Click Login
            loginPage.ClickLogin();
            Pause();

            // Step 6: Create ProductsPage object
            ProductsPage productsPage = new ProductsPage(driver);

            // Step 7: Sort products by price (Low to High)
            productsPage.SortProductsByPriceLowToHigh();
            Pause();

            // Step 8: Add Backpack to cart
            productsPage.AddBackpackToCart();
            Pause();

            // Step 9: Add Bike Light to cart
            productsPage.AddBikeLightToCart();
            Pause();

            // Step 10: Verify cart count
            string cartCount = productsPage.GetCartCount();

            Assert.That(cartCount, Is.EqualTo("2"));

            TestContext.Out.WriteLine(
                "Successfully added two products to cart.");

            Pause();

            // Step 11: Keep Chrome open for 20 seconds
            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            // Step 12: Close Chrome
            driver.Quit();
        }
    }
}
