
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Core;
using SeleniumAutomation.Pages;
using System;
using System.Threading;

namespace SeleniumAutomation.Tests;

public class CartTests
{
    private void Pause()
    {
        Thread.Sleep(TimeSpan.FromSeconds(3));
    }

    [Test]
    public void RemoveProductFromCartTest()
    {
        IWebDriver driver = BrowserFactory.CreateDriver("chrome");

        try
        {
            // Step 1: Login
            LoginPage loginPage = new LoginPage(driver);

            loginPage.Open();
            Pause();

            loginPage.EnterUsername("standard_user");
            Pause();

            loginPage.EnterPassword("secret_sauce");
            Pause();

            loginPage.ClickLogin();
            Pause();

            // Step 2: Add products
            ProductsPage productsPage = new ProductsPage(driver);

            productsPage.AddBackpackToCart();
            Pause();

            productsPage.AddBikeLightToCart();
            Pause();

            // Step 3: Open cart
            CartPage cartPage = new CartPage(driver);

            cartPage.OpenCart();
            Pause();

            Assert.That(
                cartPage.GetCartTitle(),
                Is.EqualTo("Your Cart")
            );

            Assert.That(
                cartPage.GetCartProducts().Count,
                Is.EqualTo(2)
            );

            // Step 4: Remove Backpack
            cartPage.RemoveBackpack();
            Pause();

            // Step 5: Verify remaining cart count
            string remainingCount = cartPage.GetRemainingCartCount();

            Assert.That(remainingCount, Is.EqualTo("1"));

            TestContext.Out.WriteLine(
                "Backpack removed successfully. One product remains."
            );

            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            driver.Quit();
        }
    }
}
