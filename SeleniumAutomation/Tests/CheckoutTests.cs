
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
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
    public void CompleteShoppingCheckoutTest()
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            // 1. Login
            LoginPage loginPage = new LoginPage(driver);

            loginPage.Open();
            Pause();

            loginPage.EnterUsername("standard_user");
            Pause();

            loginPage.EnterPassword("secret_sauce");
            Pause();

            loginPage.ClickLogin();
            Pause();

            // 2. Add products
            ProductsPage productsPage = new ProductsPage(driver);

            productsPage.AddBackpackToCart();
            Pause();

            productsPage.AddBikeLightToCart();
            Pause();

            // 3. Open cart
            CartPage cartPage = new CartPage(driver);

            cartPage.OpenCart();
            Pause();

            Assert.That(
                cartPage.GetCartProducts().Count,
                Is.EqualTo(2));

            // 4. Open checkout
            CheckoutPage checkoutPage = new CheckoutPage(driver);

            checkoutPage.ClickCheckout();
            Pause();

            // 5. Enter customer details
            checkoutPage.EnterFirstName("Rohan");
            Pause();

            checkoutPage.EnterLastName("Developer");
            Pause();

            checkoutPage.EnterPostalCode("400001");
            Pause();

            checkoutPage.ClickContinue();
            Pause();

            // 6. Verify checkout overview
            string checkoutTitle = checkoutPage.GetCheckoutTitle();

            Assert.That(
                checkoutTitle,
                Is.EqualTo("Checkout: Overview"));

            // 7. Finish order
            checkoutPage.ClickFinish();
            Pause();

            // 8. Verify successful order
            string successMessage =
                checkoutPage.GetSuccessMessage();

            Assert.That(
                successMessage,
                Is.EqualTo("Thank you for your order!"));

            TestContext.Out.WriteLine(
                "Shopping checkout completed successfully!");

            // Keep browser open for observation
            Thread.Sleep(TimeSpan.FromSeconds(20));
        }
        finally
        {
            driver.Quit();
        }
    }
}
