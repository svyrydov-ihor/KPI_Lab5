using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace KPI_Lab5;

public class Tests
{
    IWebDriver driver;
    
    [SetUp]
    public void Setup()
    {
        driver = new EdgeDriver();
        driver.Manage().Window.Maximize();
    }

    [Test]
    public void Checkbox_ShouldBeChecked()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");

        var checkbox = driver.FindElement(By.XPath("/html/body/div[2]/div/div/form/input[1]"));
        checkbox.Click();

        Assert.That(checkbox.Selected, Is.True);
    }

    [Test]
    public void AddRemoveElements_ShouldOneRemain()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/add_remove_elements/");

        var add = driver.FindElement(By.CssSelector("button[onclick='addElement()']"));
        add.Click();
        add.Click();

        var elements = driver.FindElements(By.ClassName("added-manually"));
        elements.FirstOrDefault().Click();
        
        elements = driver.FindElements(By.ClassName("added-manually"));
        Assert.That(elements.Count, Is.EqualTo(1));
    }

    [Test]
    public void DropDown_ShouldSelectOption1()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");
        
        var dropdown = new SelectElement(driver.FindElement(By.Id("dropdown")));
        dropdown.SelectByText("Option 1");
        
        Assert.That(dropdown.SelectedOption.Text, Is.EqualTo("Option 1"));
    }

    [Test]
    public void InputNumber_ShouldBeSet()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/inputs");
        
        var number = driver.FindElement(By.CssSelector("input[type='number']"));
        number.Clear();
        number.SendKeys("123");
        
        Assert.That(number.GetAttribute("value"), Is.EqualTo("123"));
    }

    [Test]
    public void StatusCode_ShouldSwitchAndVerifyParagraph()
    {
        string originalWindow = driver.CurrentWindowHandle;
        
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/status_codes");
        
        driver.FindElement(By.LinkText("200")).Click();

        foreach (string window in driver.WindowHandles)
        {
            if (window != originalWindow)
            {
                driver.SwitchTo().Window(window);
                break;
            }
        }
        
        var paragraph = driver.FindElement(By.XPath("/html/body/div[2]/div/div/p")).Text;
        Assert.That(paragraph.Contains("200"), Is.True);
    }

    [Test]
    public void NestedFrames_ShouldSwitchAndVerifyText()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/nested_frames");
        
        driver.SwitchTo().Frame("frame-top");
        driver.SwitchTo().Frame("frame-left");
        var text = driver.FindElement(By.TagName("body")).Text;
    
        Assert.That(text.Contains("LEFT"), Is.True);
    }

    [Test]
    public void FormAuthentication_ShouldLogin()
    {
        String originalWindow = driver.CurrentWindowHandle;
        
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
        
        var username = driver.FindElement(By.Id("username"));
        username.Clear();
        username.SendKeys("tomsmith");
        
        var password = driver.FindElement(By.Id("password"));
        password.Clear();
        password.SendKeys("SuperSecretPassword!");
        
        driver.FindElement(By.ClassName("radius")).Click();

        foreach (string window in driver.WindowHandles)
        {
            if (window != originalWindow)
            {
                driver.SwitchTo().Window(window);
                break;
            }
        }
        
        Thread.Sleep(1500);
        
        var title = driver.FindElement(By.XPath("/html/body/div[2]/div/div/h2")).Text;
        
        Assert.That(title.Contains("Secure Area"), Is.True);
    }
    
    private List<string> GetDynamicTexts()
    {
        var textElements = driver.FindElements(By.CssSelector("div#content.large-centered div.large-10.columns"));
        return textElements.Select(e => e.Text).ToList();
    }
    
    [Test]
    public void DynamicContent_ShouldChangeTexts()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_content");
        
        List<string> initialTexts = GetDynamicTexts();
        
        int maxAttempts = 5;
        int attempts = 0;
        bool isContentChanged = false;
        
        while (attempts < maxAttempts && !isContentChanged)
        {
            attempts++;
            driver.Navigate().Refresh();
            List<string> newTexts = GetDynamicTexts();
            
            isContentChanged = !initialTexts.SequenceEqual(newTexts);
        }
        
        Assert.That(isContentChanged, Is.True);
    }

    [Test]
    public void DisappearingElements_ShouldChangeElementsCount()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/disappearing_elements");
        
        var liElements = driver.FindElements(By.CssSelector("div.example ul > li"));
        int childCount = liElements.Count;
        
        int maxAttempts = 10;
        int attempts = 0;
        bool isContentChanged = false;

        while (attempts < maxAttempts && !isContentChanged)
        {
            attempts++;
            driver.Navigate().Refresh();
            liElements = driver.FindElements(By.CssSelector("div.example ul > li"));
            isContentChanged = childCount != liElements.Count;
        }
        
        Assert.That(isContentChanged, Is.True);
    }

    [Test]
    public void Hover_ShouldDisplayText()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/hovers");

        var image = driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[1]/img"));
        var actions = new OpenQA.Selenium.Interactions.Actions(driver);
        actions.MoveToElement(image).Perform();
        var textElement = driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[1]/div/h5"));
        
        Assert.That(textElement.Displayed, Is.True);
    }
    
    [TearDown]
    public void TearDown()
    {
        driver.Dispose();
    }
}