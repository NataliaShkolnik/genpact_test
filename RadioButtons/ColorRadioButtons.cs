using System.Collections;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using Microsoft.VisualBasic;
using NUnit.Framework;


namespace PlaywrightTests;
public class ColorRadioButtons
{
    public enum ColorButtonNames
    {
        Automatic,
        Light,
        Dark
    }    

    private readonly Dictionary<ColorButtonNames, string> _colorButtonsLocatorIds = new Dictionary<ColorButtonNames, string>
    {
        {ColorButtonNames.Automatic, "#skin-client-pref-skin-theme-value-os" },
        {ColorButtonNames.Light, "#skin-client-pref-skin-theme-value-day" },
        {ColorButtonNames.Dark, "#skin-client-pref-skin-theme-value-night" }
    };

    private readonly Dictionary<ColorButtonNames, ILocator> _colorButtonsLocators = new Dictionary<ColorButtonNames, ILocator>();

    private Dictionary<ColorButtonNames, bool> _currentStatusOfcolorButtons = new Dictionary<ColorButtonNames, bool>();

    private Dictionary<ColorButtonNames, string> _colorButtonsThemSkin = new Dictionary<ColorButtonNames, string>
    {
        {ColorButtonNames.Automatic, "skin-theme-clientpref-os" },
        {ColorButtonNames.Light, "skin-theme-clientpref-day" },
        {ColorButtonNames.Dark, "skin-theme-clientpref-night" }
    };

    public string GetSkinThem(ColorButtonNames buttonName)
    {
        return _colorButtonsThemSkin[buttonName];
    }

    private readonly IPage _mainPage;


    public ColorRadioButtons(IPage testPage)
    {
        _mainPage = testPage;

        foreach (KeyValuePair<ColorButtonNames, string> button in _colorButtonsLocatorIds)
        {
           ILocator currentButtonLocator = _mainPage.Locator(button.Value); 
           _colorButtonsLocators.Add(button.Key, currentButtonLocator);            
        }
    }

    public async Task currentStateOfColorButtons()
    {
        foreach (KeyValuePair<ColorButtonNames, ILocator> button in _colorButtonsLocators)
        {
            bool currentStatusOfButton = await button.Value.IsCheckedAsync(); 
            _currentStatusOfcolorButtons.Add(button.Key, currentStatusOfButton);
        }     
    }

    public async Task<bool> isButtonChecked(ILocator buttonToChek)
    {
        bool statusOfButton = await  buttonToChek.IsCheckedAsync();
       
        Console.WriteLine($"The Autobutton is: {statusOfButton}");
     
        return statusOfButton;
    }

    public async Task<bool> ClickButton(ColorButtonNames buttonName)
    {
        Console.WriteLine($"Click on {buttonName}");
        bool clickStatus = false;

        await _colorButtonsLocators[buttonName].ClickAsync();
        clickStatus = true; 

        return clickStatus;

    }

    public async Task<bool> successfullClick(ColorButtonNames buttonName)
    {
        Console.WriteLine($"Check if only requiered {buttonName} is selected");
        bool clickStatus = false;

        await currentStateOfColorButtons();

        foreach (KeyValuePair<ColorButtonNames, bool> curButton in _currentStatusOfcolorButtons)
        {
            bool correctStatus = false;

            if (curButton.Key == buttonName)
            {
                correctStatus = true;
            }

            if (!curButton.Value == correctStatus)
            {
                return clickStatus;
            }
        }
        clickStatus = true;

        return clickStatus;
    }
    
}