using Microsoft.Playwright;
using Newtonsoft.Json;

namespace PlaywrightTests;
public class UseApi
{
    private IPlaywright _playwright;
    private IAPIRequestContext _requestContext;

    public UseApi()
    {

    }

    public static async Task<UseApi> CreateAsync()
    {
        var instance = new UseApi();
        await instance.InitializeAsync();
        return instance;
    }

    private async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _requestContext = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = "https://en.wikipedia.org/w/api.php",
        });
    }


    public async Task<List<string>> GetListOfDebugFeatures()
    {
        var response = await _requestContext.GetAsync("?action=parse&format=json&page=Playwright_(software)&formatversion=2");
        Assert.IsTrue(response.Ok);
        //Assert.AreEqual(200, response.Status);

        var jsonResponse = await response.JsonAsync();

        Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(jsonResponse.ToString());
        string textPartFromJson = myDeserializedClass.parse.text.ToString();

        string findSection = textPartFromJson.Remove(0, textPartFromJson.IndexOf("id=\"Debugging_features\""));
        string findList = findSection.Remove(0, findSection.IndexOf("<ul>") + "<ul>".Length);
        string onlyListElements = findList.Remove(findList.IndexOf("</ul>"));

        string[] delimiter = { "<li>", "</li>" };

        string[] listAsString = onlyListElements.Split(delimiter, StringSplitOptions.RemoveEmptyEntries);

        List<string> stringList = listAsString.ToList();

        for (int i = 0; i < stringList.Count; i++)
        {
            if (stringList[i].IndexOf("<") >= 0)
            {
                stringList[i] = stringList[i].Remove(stringList[i].IndexOf("<"));
            }
            stringList[i] = stringList[i].TrimStart().TrimEnd();
        }
        
        return stringList;
    }
}