using System.Text.RegularExpressions;

namespace PlaywrightTests;

public class textHelpers
{
    public static Dictionary<string, int> countWords(List<string> itemsList)
    {
        string pattern = "[^a-zA-Z\\s]";
        char[] delimiterChars = [' ', '\t'];

        Dictionary<string, int> worldsDictionary = new Dictionary<string, int>();

        foreach (var itemText in itemsList)
        {
            string onlyWords = Regex.Replace(itemText, pattern, " ");           
            string[] sepWords = onlyWords.ToLower().Split(delimiterChars);
            foreach (var word in sepWords)
            {
                string trimmmedWord = word.Trim();
                if (trimmmedWord.Length > 0)
                {
                    if (worldsDictionary.Keys.Contains(trimmmedWord))
                    {
                        worldsDictionary[trimmmedWord]++;
                    }
                    else
                    {
                        worldsDictionary.Add(trimmmedWord, 1);
                    }
                }         
            }
        }

        // foreach (var word in worldsDictionary)
        // {
        //     Console.WriteLine($"The word: {word.Key} ,  count: {word.Value}");
        // }

        return worldsDictionary;
    }
}