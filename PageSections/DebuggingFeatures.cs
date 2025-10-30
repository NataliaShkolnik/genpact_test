using Microsoft.Playwright;

namespace PlaywrightTests;

public class DebuggingFeatures
{
    private readonly IPage _mainPage;

    private readonly string _sectionLocator =  "#Debugging_features";
    private readonly string _sectionItemsLocator = "//html/body/div[2]/div/div[3]/main/div[3]/div[3]/div[1]/ul[2]";

    public ILocator sectionLocator;
    public DebuggingFeatures(IPage testPage)
    {
        _mainPage = testPage;
        sectionLocator = _mainPage.Locator(_sectionLocator);    
    }

    public async Task<List<string>> getListItems()
    {        
        ILocator unorderdList = _mainPage.Locator(_sectionItemsLocator);
        var itemsList = await unorderdList.Locator("li").AllTextContentsAsync();
     
        return itemsList.ToList();
    }
}