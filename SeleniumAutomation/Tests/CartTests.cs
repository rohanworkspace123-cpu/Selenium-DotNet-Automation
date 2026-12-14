
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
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
    public void AddAndRemoveProductFromCartTest()
    {
        IWebDriver driver = new ChromeDriver();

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

            // Step 2: Add two products
            ProductsPage productsPage = new ProductsPage(driver);

            productsPage.AddBackpackToCart();
            Pause();

            productsPage.AddBikeLightToCart();
            Pause();

            // Step 3: Open cart
            CartPage cartPage = new CartPage(driver);

            cartPage.OpenCart();
            Pause();

            // Step 4: Verify cart title
            string cartTitle = cartPage.GetCartTitle();

            Assert.That(cartTitle, Is.EqualTo("Your Cart"));

            // Step 5: Verify two products
            int initialProductCount = cartPage.GetCartProducts().Count;

            Assert.That(initialProductCount, Is.EqualTo(2));

            TestContext.Out.WriteLine(
                "Two products are present in the cart.");

            Pause();

            // Step 6: Remove Backpack
            cartPage.RemoveBackpack();
            Pause();

            // Step 7: Verify one product remains
            int remainingProductCount = cartPage.GetCartProducts().Count;

            Assert.That(remainingProductCount, Is.EqualTo(1));

            string cartCount = cartPage.GetRemainingCartCount();

            Assert.That(cartCount, Is.EqualTo("1"));

            TestContext.Out.WriteLine(
                "Backpack removed successfully. One product remains.");

            // Keep browser open for learning
            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            driver.Quit();
        }
    }
}
