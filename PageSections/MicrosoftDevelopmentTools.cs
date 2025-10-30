using Microsoft.Playwright;

namespace PlaywrightTests;

public class MicrosoftDevelopmentTools
{
    private readonly IPage _mainPage;

    private readonly string _sectionNameLocator =  "Microsoft development tools";
    private readonly string _sectionTableLocator = "//div[1]/div[16]/table";

    public ILocator sectionLocator;
    public ILocator tableLocator;

    private int[] _multSubRows = { 2, 4, 5 };
 
    public MicrosoftDevelopmentTools(IPage testPage)
    {
        _mainPage = testPage;
        sectionLocator = _mainPage.GetByRole(AriaRole.Table, new() { Name = $"{_sectionNameLocator}" });
        tableLocator = _mainPage.Locator(_sectionTableLocator);
    }

    public async Task ClickShowButton()
    {    
        await tableLocator.GetByText("show").ClickAsync();
    }


    public async Task<bool> CheckLink(string wlocator)
    {
        ILocator wordLocator = _mainPage.Locator(wlocator);
        var isLink = await wordLocator.GetAttributeAsync("href");
        Console.WriteLine($"IsLink: {isLink}");

        return isLink is null ? false : true;
    }

    public async Task<int> GetNumOfSubRows(int checkRow)
    {
        string tbodylocator = "";
        string searchLocator = "";

        int _chekRow = checkRow;
        int rowCount = 1;

        if (_multSubRows.Contains(checkRow))
        {
            tbodylocator = $"//tr[{checkRow}]/td/table/tbody";
            searchLocator = "tr";
            ILocator tableBodyLocator = _mainPage.Locator(tbodylocator);
            var allTRs = await tableBodyLocator.Locator(searchLocator).AllAsync();        
            rowCount = allTRs.Count;
        }
        // else
        // {
        //     tbodylocator = $"//tr[{checkRow}]/td/div";
        //     searchLocator = "ul";
        // }
        
        Console.WriteLine($"Number of the rows in row {checkRow} is: {rowCount}");
       
        return rowCount;             
    }     
}