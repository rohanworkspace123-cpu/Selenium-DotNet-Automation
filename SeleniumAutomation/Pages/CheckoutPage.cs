
using OpenQA.Selenium;

namespace SeleniumAutomation.Pages;

public class CheckoutPage : BasePage
{
    public CheckoutPage(IWebDriver driver) : base(driver)
    {
    }

    public void ClickCheckout()
    {
        Click(By.Id("checkout"));
    }

    public void EnterFirstName(string firstName)
    {
        Type(By.Id("first-name"), firstName);
    }

    public void EnterLastName(string lastName)
    {
        Type(By.Id("last-name"), lastName);
    }

    public void EnterPostalCode(string postalCode)
    {
        Type(By.Id("postal-code"), postalCode);
    }

    public void ClickContinue()
    {
        Click(By.Id("continue"));
    }

    public string GetCheckoutTitle()
    {
        return GetText(By.ClassName("title"));
    }

    public void ClickFinish()
    {
        Click(By.Id("finish"));
    }

    public string GetSuccessMessage()
    {
        return GetText(By.ClassName("complete-header"));
    }
}
