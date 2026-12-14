
using NUnit.Framework;
using OpenQA.Selenium;
using SeleniumAutomation.Core;
using SeleniumAutomation.Pages;
using System;
using System.Threading;

namespace SeleniumAutomation.Tests;

public class CheckoutTests
{
    private void Pause()
    {
        Thread.Sleep(TimeSpan.FromSeconds(3));
    }

    [Test]
    public void CompleteCheckoutTest()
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

            // Step 2: Add products to cart
            ProductsPage productsPage = new ProductsPage(driver);

            productsPage.AddBackpackToCart();
            Pause();

            productsPage.AddBikeLightToCart();
            Pause();

            string cartCount = productsPage.GetCartCount();

            Assert.That(cartCount, Is.EqualTo("2"));

            // Step 3: Open cart
            CartPage cartPage = new CartPage(driver);

            cartPage.OpenCart();
            Pause();

            Assert.That(cartPage.GetCartProducts().Count, Is.EqualTo(2));

            // Step 4: Start checkout
            CheckoutPage checkoutPage = new CheckoutPage(driver);

            checkoutPage.ClickCheckout();
            Pause();

            // Step 5: Enter customer details
            checkoutPage.EnterFirstName("Rohan");
            Pause();

            checkoutPage.EnterLastName("Developer");
            Pause();

            checkoutPage.EnterPostalCode("400001");
            Pause();

            checkoutPage.ClickContinue();
            Pause();

            // Step 6: Verify checkout overview
            string checkoutTitle = checkoutPage.GetCheckoutTitle();

            Assert.That(
                checkoutTitle,
                Is.EqualTo("Checkout: Overview")
            );

            // Step 7: Finish order
            checkoutPage.ClickFinish();
            Pause();

            string successMessage = checkoutPage.GetSuccessMessage();

            Assert.That(
                successMessage,
                Is.EqualTo("Thank you for your order!")
            );

            TestContext.Out.WriteLine(
                "Checkout completed successfully!"
            );

            // Keep browser open for learning
            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            // Close browser
            driver.Quit();
        }
    }
}
