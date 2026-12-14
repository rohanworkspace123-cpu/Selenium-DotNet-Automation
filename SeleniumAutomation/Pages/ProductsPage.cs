
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SeleniumAutomation.Pages;

public class ProductsPage : BasePage
{
    public ProductsPage(IWebDriver driver) : base(driver)
    {
    }

    public IReadOnlyCollection<IWebElement> GetProducts()
    {
        return wait.Until(d =>
        {
            var products = d.FindElements(
                By.ClassName("inventory_item"));

            return products.Count > 0 ? products : null;
        })!;
    }

    public void SortProductsByPriceLowToHigh()
    {
        IWebElement sortDropdown = Find(
            By.ClassName("product_sort_container"));

        SelectElement select = new SelectElement(sortDropdown);

        select.SelectByValue("lohi");
    }

    public void AddBackpackToCart()
    {
        Click(By.Id("add-to-cart-sauce-labs-backpack"));
    }

    public void AddBikeLightToCart()
    {
        Click(By.Id("add-to-cart-sauce-labs-bike-light"));
    }

    public string GetCartCount()
    {
        return GetText(By.ClassName("shopping_cart_badge"));
    }
}
