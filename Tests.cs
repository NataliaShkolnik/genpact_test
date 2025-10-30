using System.Text.RegularExpressions;
using Microsoft.Playwright.NUnit;

namespace PlaywrightTests;


[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class Tests : PageTest
{
    public const string MAINURL = "https://en.wikipedia.org";
    public const string TARGETURL = $"{MAINURL}/wiki/Playwright_(software)";

    [SetUp]
    public async Task Setup()
    {
        await Context.Tracing.StartAsync(new()
        {
            Title = $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}",
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    [TearDown]
    public async Task TearDown()
    {
        await Context.Tracing.StopAsync(new()
        {
            Path = Path.Combine(
                TestContext.CurrentContext.WorkDirectory,
                "playwright-traces",
                $"{TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name}.zip"
            )
        });
    }

    [Test]
    public async Task CompareDebuggingFeaturesListFromUIAndAPI()
    {
        Console.WriteLine("The Compare Debugging Features List From UI And API is started.");

        var runApi = await UseApi.CreateAsync();
        List<string> featuresFromApi = await runApi.GetListOfDebugFeatures();

        //Console.WriteLine("From API");
        Dictionary<string, int> worldsDictionaryAPI = textHelpers.countWords(featuresFromApi);

        await Page.GotoAsync(TARGETURL);

        DebuggingFeatures debugFeaturesSection = new DebuggingFeatures(Page);
        List<string> featuresFromUI = await debugFeaturesSection.getListItems();        
        
        //Console.WriteLine("From UI");
        Dictionary<string, int> worldsDictionaryUI = textHelpers.countWords(featuresFromUI);

        foreach (var word in worldsDictionaryAPI)
        {            
            if (worldsDictionaryUI.ContainsKey(word.Key))
            {
                Assert.That(word.Value == worldsDictionaryUI[word.Key]);
            }
            else
            {
                Assert.IsTrue(false);
            }           
        }
    }


    [Test]
    public async Task ValidateTechnologyNamesAreAllLinks()
    {
        Console.WriteLine("The Validate that all Technology Names on Microsoft development tools section are links is started.");

        await Page.GotoAsync(TARGETURL);

        MicrosoftDevelopmentTools debugFeaturesSection = new MicrosoftDevelopmentTools(Page);
        await debugFeaturesSection.ClickShowButton();

        int checkRow = 2;

        int subRows = await debugFeaturesSection.GetNumOfSubRows(checkRow);
        Console.WriteLine($"Returned {subRows}");

        string codelocator = "";
        for (int row = 1; row <= subRows; row++)
        {
            for (int i = 1; i < 6; i++)
            {
                codelocator = $"//tr[2]/td/table/tbody/tr[{row}]/td/div/ul/li[{i}]/a";
                bool isLink = await debugFeaturesSection.CheckLink(codelocator);
                Console.WriteLine($"The requested link is: {isLink}");
                Assert.That(isLink == true);
            }
        }     
    }

    [Test]
    public async Task ChangeModeToDark()
    {
        Console.WriteLine("The ChangeMode To Dark Test is started.");

        ColorRadioButtons.ColorButtonNames selectRadioButton = ColorRadioButtons.ColorButtonNames.Dark;

        await ChangeClientPrefColor(selectRadioButton);
        
    }

    //[Test]
    public async Task ChangeModeToAutomatic()
    {
        Console.WriteLine("The Change Mode To Automatic Test is started.");

        ColorRadioButtons.ColorButtonNames selectRadioButton = ColorRadioButtons.ColorButtonNames.Automatic;

        await ChangeClientPrefColor(selectRadioButton);
    }


    public async Task ChangeClientPrefColor(ColorRadioButtons.ColorButtonNames selectRadioButton)
    {
        await Page.GotoAsync(TARGETURL);

        ColorRadioButtons colorRadioButtons = new ColorRadioButtons(Page);
        ColorRadioButtons.ColorButtonNames testButton = selectRadioButton;

        bool isChangedSuccessfully = await colorRadioButtons.ClickButton(testButton);
        Console.WriteLine($"The {testButton} clicked: {isChangedSuccessfully}");       
        Assert.That(isChangedSuccessfully, $"The {testButton} still unselected.");

        isChangedSuccessfully = await colorRadioButtons.successfullClick(testButton);
        Assert.That(isChangedSuccessfully, $"One of the buttons in incorrect select state.");
        Console.WriteLine($"The only {testButton} selected: {isChangedSuccessfully} and all other buttons unselected.");

        await Expect(Page.Locator("html")).ToHaveAttributeAsync("class", new Regex(colorRadioButtons.GetSkinThem(testButton)));
    }
}