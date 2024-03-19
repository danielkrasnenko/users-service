using System.ComponentModel;
using SharedKernel.Enums;
using SharedKernel.Extensions;

namespace UsersService.Core.UnitTests.Common.Helpers;

public class TestsHelper
{
    private readonly Random _random = new();

    private const string EnglishChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxuz";

    private const string RussianChars = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЫЪЬЭЮЯабвгдеёдзийлдмнопрстуфхцчшщыъьэюя";

    private const string GreekChars = "ΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩαβγδεζηθικλμνξοπρσςτυφχψω";

    private const string ArabicChars = "بتثجحخدذرزسشصضطظعغفقكلمنهوي";

    private const string ChineseChars = "国会这来对开关门时个书长万边东车爱儿讠钅饣纟门语银饭纪问";

    public int GenerateRandomNumber(int exclusiveMaxValue) => _random.Next(exclusiveMaxValue);

    public int GenerateRandomNumber(int inclusiveMinValue, int exclusiveMaxValue) => _random.Next(inclusiveMinValue, exclusiveMaxValue);

    public string GenerateRandomString(int length, ProfileLanguage language = ProfileLanguage.En)
    {
        var (characters, maxLength) = GetLanguageCharacters(language);

        return new string(Enumerable.Range(1, length).Select(_ => characters[_random.Next(maxLength)]).ToArray());
    }

    public string GenerateRandomStringWithRandomLanguage(int length)
    {
        var lang = (ProfileLanguage)_random.Next(1, 5);

        return GenerateRandomString(length, lang);
    }

    public Dictionary<ProfileLanguage, string> GenerateLanguageToRandomStringMap(int length, int numberOfLanguages = 5, bool random = false)
    {
        var languageToStringMap = new Dictionary<ProfileLanguage, string>();

        foreach (var language in GetLanguages(numberOfLanguages, random))
        {
            var str = GenerateRandomString(length, language);

            languageToStringMap.Add(language, str);
        }

        return languageToStringMap;
    }
    
    public Dictionary<string, string> GenerateLanguageStringToRandomStringMap(int length, int numberOfLanguages = 5, bool random = false)
    {
        var languageToStringMap = new Dictionary<string, string>();

        foreach (var language in GetLanguages(numberOfLanguages, random))
        {
            var str = GenerateRandomString(length, language);

            languageToStringMap.Add(language.GetDescription(), str);
        }

        return languageToStringMap;
    }

    public Dictionary<string, string> GenerateLanguageToRandomStringHstoreMap(int length, int numberOfLanguages = 5, bool random = false)
    {
        var hstoreNames = new Dictionary<string, string>();
        
        foreach (var language in GetLanguages(numberOfLanguages, random))
        {
            var str = GenerateRandomString(length, language);
            
            hstoreNames.Add(language.GetDescription(), str);
        }

        return hstoreNames;
    }

    private ProfileLanguage[] GetLanguages(int numberOfLanguages, bool random = false)
    {
        var allLanguages = Enum.GetValues<ProfileLanguage>().ToList();

        if (allLanguages.Count < numberOfLanguages)
        {
            throw new InvalidEnumArgumentException(nameof(numberOfLanguages));
        }

        if (!random)
        {
            return allLanguages.Take(numberOfLanguages).ToArray();
        }

        var randomLanguages = new List<ProfileLanguage>();

        for (var i = 0; i < numberOfLanguages; i++)
        {
            var lanPosition = _random.Next(0, allLanguages.Count);
            randomLanguages.Add(allLanguages[lanPosition]);
            allLanguages.RemoveAt(lanPosition);
        }

        return randomLanguages.ToArray();
    }

    private (string characters, int length) GetLanguageCharacters(ProfileLanguage language) => language switch
    {
        ProfileLanguage.En => (EnglishChars, 52),
        ProfileLanguage.Ru => (RussianChars, 66),
        ProfileLanguage.El => (GreekChars, 49),
        ProfileLanguage.Ar => (ArabicChars, 27),
        ProfileLanguage.Zh => (ChineseChars, 28),
        _ => (EnglishChars, 52)
    };
}