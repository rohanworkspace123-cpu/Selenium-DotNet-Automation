
using OpenQA.Selenium;

namespace SeleniumAutomation.Pages;

public class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void Open()
    {
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    }

    public void EnterUsername(string username)
    {
        Type(By.Id("user-name"), username);
    }

    public void EnterPassword(string password)
    {
        Type(By.Id("password"), password);
    }

    public void ClickLogin()
    {
        Click(By.Id("login-button"));
    }

    public string GetErrorMessage()
    {
        return GetText(By.ClassName("error-message-container"));
    }
}
