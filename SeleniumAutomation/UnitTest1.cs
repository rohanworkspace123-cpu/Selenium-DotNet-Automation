
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumAutomation.Core;
using SeleniumAutomation.Pages;
using System;
using System.Threading;

namespace SeleniumAutomation;

public class LoginTests
{
    [Test]
    public void ValidLoginTest()
    {
        IWebDriver driver = BrowserFactory.CreateDriver("chrome");

        try
        {
            // Create Login Page object
            LoginPage loginPage = new LoginPage(driver);

            // Open SauceDemo website
            loginPage.Open();

            // Enter valid credentials
            loginPage.EnterUsername("standard_user");
            loginPage.EnterPassword("secret_sauce");

            // Click Login
            loginPage.ClickLogin();

            // Wait for Products heading
            WebDriverWait wait = new WebDriverWait(
                driver, TimeSpan.FromSeconds(10));

            IWebElement headingElement = wait.Until(
                d => d.FindElement(By.ClassName("title")));

            string heading = headingElement.Text;

            Assert.That(heading, Is.EqualTo("Products"));

            // Wait for Add to Cart button
            IWebElement addToCartButton = wait.Until(
                d => d.FindElement(
                    By.Id("add-to-cart-sauce-labs-backpack")));

            addToCartButton.Click();

            // Wait for shopping cart link
            IWebElement cartLink = wait.Until(
                d => d.FindElement(
                    By.ClassName("shopping_cart_link")));

            cartLink.Click();

            // Wait for cart item
            IWebElement cartItem = wait.Until(
                d => d.FindElement(By.ClassName("cart_item")));

            string cartProduct = cartItem.FindElement(
                By.ClassName("inventory_item_name")).Text;

            Assert.That(
                cartProduct,
                Is.EqualTo("Sauce Labs Backpack"));

            TestContext.Out.WriteLine(
                "Valid login and cart verification successful.");

            Thread.Sleep(TimeSpan.FromSeconds(30));
        }
        finally
        {
            driver.Quit();
        }
    }

    [Test]
    public void InvalidLoginTest()
    {
        IWebDriver driver = BrowserFactory.CreateDriver("chrome");

        try
        {
            // Create Login Page object
            LoginPage loginPage = new LoginPage(driver);

            // Open SauceDemo website
            loginPage.Open();

            // Enter invalid credentials
            loginPage.EnterUsername("invalid_user");
            loginPage.EnterPassword("invalid_password");

            // Click Login
            loginPage.ClickLogin();

            // Get error message
            string errorMessage = loginPage.GetErrorMessage();

            TestContext.Out.WriteLine(errorMessage);

            // Verify error message
            Assert.That(
                errorMessage,
                Is.EqualTo(
                    "Epic sadface: Username and password do not match any user in this service"));

            Thread.Sleep(TimeSpan.FromSeconds(30));
        }
        finally
        {
            driver.Quit();
        }
    }
}
