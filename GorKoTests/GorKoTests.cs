using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace GorKoTests;

[TestFixture]
public class GorKoTests
{
    private IWebDriver driver;

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
    }

    [TearDown]
    public void Teardown()
    {
        driver?.Quit();
    }

    [Test]
    public void Test1_CheckPageTitle()
    {
        driver.Url = "https://kaliningrad.gorko.ru/";
        Assert.That(driver.Title, Does.Contain("Свадьбы в Калининграде"));
    }

    [Test]
    public void Test2_CheckElementsVisible()
    {
        driver.Url = "https://kaliningrad.gorko.ru/";

        Assert.That(
            driver.FindElement(By.XPath("//h2[contains(text(), 'Вы профессионал?')]")).Displayed,
            Is.True
        );
        Assert.That(
            driver.FindElement(By.XPath("//strong[contains(text(), '1 177')]")).Displayed,
            Is.True
        );
        Assert.That(
            driver.FindElement(By.XPath("//h2[contains(text(), 'Вдохновляйтесь!')]")).Displayed,
            Is.True
        );
        Assert.That(
            driver.FindElement(By.XPath("//strong[contains(text(), '44 813')]")).Displayed,
            Is.True
        );
    }

    [Test]
    public void Test3_ClickLinkOpensModal()
    {
        driver.Url = "https://kaliningrad.gorko.ru/";
        driver.FindElement(By.XPath("//a[contains(text(), 'Предоставляете услуги')]")).Click();
        var modal = driver.FindElement(By.Id("become-pro-modal"));
        Assert.That(modal.GetAttribute("class"), Does.Contain("show"));
    }

    [Test]
    public void Test4_SearchFieldInput()
    {
        driver.Url = "https://kaliningrad.gorko.ru/";
        driver.FindElement(By.CssSelector(".header__search-toggle")).Click();
        var input = driver.FindElement(By.CssSelector(".search__input"));
        input.SendKeys("фотограф");
        Assert.That(input.GetAttribute("value"), Is.EqualTo("фотограф"));
    }

    [Test]
    public void Test5_ClickSubmitButton()
    {
        driver.Url = "https://kaliningrad.gorko.ru/";
        driver.FindElement(By.XPath("//a[contains(text(), 'Предоставляете услуги')]")).Click();
        var button = driver.FindElement(By.XPath("//button[contains(text(), 'Отправить заявку')]"));
        button.Click();
        Assert.That(button.Displayed, Is.True);
    }
}