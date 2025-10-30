// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
using Newtonsoft.Json;

public class Category
{
    public string sortkey { get; set; }
    public string category { get; set; }
    public bool hidden { get; set; }
}

public class Langlink
{
    public string lang { get; set; }
    public string url { get; set; }
    public string langname { get; set; }
    public string autonym { get; set; }
    public string title { get; set; }
}

public class Link
{
    public int ns { get; set; }
    public string title { get; set; }
    public bool exists { get; set; }
}

public class Parse
{
    public string title { get; set; }
    public int pageid { get; set; }
    public int revid { get; set; }
    public string text { get; set; }
    public List<Langlink> langlinks { get; set; }
    public List<Category> categories { get; set; }
    public List<Link> links { get; set; }
    public List<Template> templates { get; set; }
    public List<string> images { get; set; }
    public List<string> externallinks { get; set; }
    public List<Section> sections { get; set; }
    public bool showtoc { get; set; }
    public List<object> parsewarnings { get; set; }
    public string displaytitle { get; set; }
    public List<object> iwlinks { get; set; }
    public Properties properties { get; set; }
}

public class Properties
{
    [JsonProperty("wikibase-shortdesc")]
    public string wikibaseshortdesc { get; set; }
    public string wikibase_item { get; set; }
}

public class Root
{
    public Parse parse { get; set; }
}

public class Section
{
    public int toclevel { get; set; }
    public string level { get; set; }
    public string line { get; set; }
    public string number { get; set; }
    public string index { get; set; }
    public string fromtitle { get; set; }
    public int byteoffset { get; set; }
    public string anchor { get; set; }
    public string linkAnchor { get; set; }
}

public class Template
{
    public int ns { get; set; }
    public string title { get; set; }
    public bool exists { get; set; }
}