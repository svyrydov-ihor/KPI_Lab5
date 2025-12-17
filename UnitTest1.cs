using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace KPI_Lab5;

public class Tests
{
    private IWebDriver driver;
    
    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
    }

    [Test]
    public void Checkbox_ShouldBeChecked()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");
        Thread.Sleep(1000);
        
        var checkbox = driver.FindElement(By.CssSelector("#checkboxes input[type='checkbox']:first-of-type"));
        
        Assert.That(checkbox.Selected, Is.False, "Pre-condition failed. Checkbox should be unchecked initially.");
        
        checkbox.Click();
        Thread.Sleep(500);

        Assert.That(checkbox.Selected, Is.True);
    }

    [Test]
    public void AddRemoveElements_ShouldOneRemain()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/add_remove_elements/");
        Thread.Sleep(1000);
        
        var addButton = driver.FindElement(By.CssSelector("button[onclick='addElement()']"));
        
        var existingElements = driver.FindElements(By.ClassName("added-manually"));
        Assert.That(existingElements, Is.Empty, "Pre-condition failed: List should be empty initially.");
        
        addButton.Click();
        addButton.Click();

        var deleteButtons = driver.FindElements(By.ClassName("added-manually"));
        Assert.That(deleteButtons.Count, Is.EqualTo(2), "Two elements should be present.");
        
        deleteButtons.First().Click();
        Thread.Sleep(500);
        
        var remainingElements = driver.FindElements(By.ClassName("added-manually"));
        Assert.That(remainingElements.Count, Is.EqualTo(1));
    }

    [Test]
    public void DropDown_ShouldSelectOption1()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");
        Thread.Sleep(1000);
        
        var dropdown = new SelectElement(driver.FindElement(By.Id("dropdown")));
        
        Assert.That(dropdown.SelectedOption.Text, Does.Contain("Please select"), "Pre-condition failed: Default option mismatch.");
        
        dropdown.SelectByText("Option 1");
        Thread.Sleep(500);
        
        Assert.That(dropdown.SelectedOption.Text, Is.EqualTo("Option 1"));
        Assert.That(dropdown.SelectedOption.GetAttribute("value"), Is.EqualTo("1"));
    }

    [Test]
    public void InputNumber_ShouldBeSet()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/inputs");
        Thread.Sleep(1000);
        
        var number = driver.FindElement(By.CssSelector("input[type='number']"));
        number.Clear();
        
        Assert.That(number.GetAttribute("value"), Is.Empty, "Input should be empty initially.");
        
        number.SendKeys("123");
        Thread.Sleep(500);
        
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
        
        var paragraph = driver.FindElement(By.CssSelector(".example p")).Text;
        Assert.That(paragraph.Contains("200"), Is.True);
    }

    [Test]
    public void NestedFrames_ShouldSwitchAndVerifyText()
    {
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/nested_frames");
        Thread.Sleep(1000);
        
        driver.SwitchTo().Frame("frame-top");
        driver.SwitchTo().Frame("frame-left");
        
        var body = driver.FindElement(By.TagName("body"));
        Assert.That(body.Text, Does.Contain("LEFT").IgnoreCase);
        
        driver.SwitchTo().DefaultContent();
    }

    [Test]
    public void FormAuthentication_ShouldLogin()
    {
        String originalWindow = driver.CurrentWindowHandle;
        
        driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");
        Thread.Sleep(1000);
        
        var username = driver.FindElement(By.Id("username"));
        var password = driver.FindElement(By.Id("password"));
        var loginBtn = driver.FindElement(By.CssSelector("button[type='submit']"));
        
        username.SendKeys("tomsmith");
        password.SendKeys("SuperSecretPassword!");
        loginBtn.Click();
        
        Thread.Sleep(2000);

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
        Thread.Sleep(1000);
        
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
        Thread.Sleep(1000);
        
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
        Thread.Sleep(1000);

        var image = driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[1]/img"));
        var actions = new OpenQA.Selenium.Interactions.Actions(driver);
        actions.MoveToElement(image).Perform();
        
        Thread.Sleep(500);
        
        var caption = driver.FindElement(By.CssSelector(".figure:first-of-type .figcaption h5"));
        
        Assert.That(caption.Displayed, Is.True);
        Assert.That(caption.Text, Is.EqualTo("name: user1"));
    }
    
    [TearDown]
    public void TearDown()
    {
        driver.Dispose();
    }
}