
using OpenQA.Selenium;

namespace SeleniumAutomation.Pages;

public class CartPage : BasePage
{
    public CartPage(IWebDriver driver) : base(driver)
    {
    }

    public void OpenCart()
    {
        Click(By.ClassName("shopping_cart_link"));
    }

    public string GetCartTitle()
    {
        return GetText(By.ClassName("title"));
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
        Click(By.Id("remove-sauce-labs-backpack"));
    }

    public string GetRemainingCartCount()
    {
        var badges = FindAll(By.ClassName("shopping_cart_badge"));

        return badges.Count > 0 ? badges.First().Text : "0";
    }
}
