using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml;
using MiraAPI.LocalSettings;
using MiraAPI.Translation;

namespace TouMegaChujoweExtension.Modules;

public static class ExtensionLocale
{
    private static readonly Regex LegacyTagRegex = new(@"\\+%((?:color=[^%\\]+|/color|b|/b|nl|and|player|role|time|guessCount|duration|uses))\\+%", RegexOptions.Compiled);

    public static string NormalizeTranslationText(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        if (value.Contains('['))
        {
            value = value.Replace('[', '<');
        }

        if (value.Contains(']'))
        {
            value = value.Replace(']', '>');
        }

        value = LegacyTagRegex.Replace(value, static match => $"<{match.Groups[1].Value}>");
        value = value.Replace("<nl>", "\n").Replace("<and>", "&");

        return value;
    }

    public static string Get(string name, string? defaultValue = null)
    {
        return NormalizeTranslationText(MiraLocaleManager.Get(name, defaultValue ?? string.Empty));
    }

    public static string Get(SupportedLangs language, string name, string? defaultValue = null)
    {
        return NormalizeTranslationText(MiraLocaleManager.Get((MiraLanguage)language, name, defaultValue ?? string.Empty));
    }

    public static string GetParsed(string name, string? defaultValue = null, Dictionary<string, string>? parseList = null)
    {
        return NormalizeTranslationText(MiraLocaleManager.GetParsed(name, parseList ?? [], defaultValue ?? string.Empty));
    }

    public static string GetParsed(SupportedLangs language, string name, string? defaultValue = null, Dictionary<string, string>? parseList = null)
    {
        return NormalizeTranslationText(MiraLocaleManager.GetParsed((MiraLanguage)language, name, parseList ?? [], defaultValue ?? string.Empty));
    }

    public static void LoadExternalLocale()
    {
        MiraLocaleManager.LoadExternalLocale();
        NormalizeLoadedLocales();
    }

    private static void NormalizeLoadedLocales()
    {
        foreach (var translations in MiraLocaleManager.Locale.Values)
        {
            var keys = translations.Keys.ToArray();
            foreach (var key in keys)
            {
                translations[key] = NormalizeTranslationText(translations[key]);
            }
        }
    }

    private static readonly HashSet<string> AdditionalRoleNameKeys =
    [
        "ExtensionRoleEclipsal",
        "ExtensionRoleVampire",
        "TouRoleDoomsayer",
        "TouRoleSpellslinger",
        "TownOfUsMira.Role.Doomsayer",
        "TownOfUsMira.Role.Spellslinger",
        "TownOfUsMira.Role.Revealer",
    ];

    public static void SearchInternalLocale()
    {
        SearchInternalLocale(null);
    }

    public static void SearchInternalLocale(TouExtensionLocalSettings? explicitSettings)
    {
        var assembly = Assembly.GetExecutingAssembly();

        bool forcePolish = false;
        bool translateRoleNames = false;
        try
        {
            var settings = explicitSettings ?? LocalSettingsTabSingleton<TouExtensionLocalSettings>.Instance;
            if (settings != null)
            {
                forcePolish = settings.UsePolishLanguage.Value;
                translateRoleNames = settings.TranslateRoleNames.Value;
            }
        }
        catch (System.Exception ex)
        {
            Warning($"Failed to read local language settings: {ex.Message}");
        }

        using (var enStream = assembly.GetManifestResourceStream("TouMegaChujoweExtension.Resources.Locale.en_US.xml"))
        {
            if (enStream != null)
            {
                ForceInjectTranslations(enStream, null);
            }
        }

        using (var plStream = assembly.GetManifestResourceStream("TouMegaChujoweExtension.Resources.Locale.pl_PL.xml"))
        {
            if (plStream != null)
            {
                if (forcePolish)
                {
                    ForceInjectTranslations(plStream, null);
                }
                else
                {
                    ForceInjectTranslations(plStream, MiraLanguage.Polish);
                }
            }
        }

        if (!translateRoleNames)
        {
            UseEnglishRoleNames(forcePolish ? null : MiraLanguage.Polish);
        }
    }

    private static void UseEnglishRoleNames(MiraLanguage? targetLang)
    {
        if (!MiraLocaleManager.Locale.TryGetValue(MiraLanguage.English, out var englishTranslations))
        {
            return;
        }

        var roleNames = englishTranslations
            .Where(entry => IsRoleNameKey(entry.Key, englishTranslations))
            .ToArray();

        var targetLanguages = targetLang.HasValue
            ? MiraLocaleManager.Locale.Where(entry => entry.Key == targetLang.Value)
            : MiraLocaleManager.Locale;

        foreach (var translations in targetLanguages)
        {
            foreach (var roleName in roleNames)
            {
                translations.Value[roleName.Key] = roleName.Value;
            }
        }
    }

    private static bool IsRoleNameKey(string key, Dictionary<string, string> englishTranslations)
    {
        if (!key.StartsWith("TouRole", System.StringComparison.Ordinal) &&
            !key.StartsWith("ExtensionRole", System.StringComparison.Ordinal) &&
            !key.StartsWith("TownOfUsMira.Role.", System.StringComparison.Ordinal))
        {
            return false;
        }

        return AdditionalRoleNameKeys.Contains(key) ||
               englishTranslations.ContainsKey(key + "IntroBlurb") ||
               englishTranslations.ContainsKey(key + "TabDescription") ||
               englishTranslations.ContainsKey(key + ".IntroBlurb") ||
               englishTranslations.ContainsKey(key + ".TabDescription");
    }

    private static void ForceInjectTranslations(Stream stream, MiraLanguage? targetLang)
    {
        try
        {
            using StreamReader reader = new(stream);
            string content = reader.ReadToEnd();

            XmlDocument xmlDoc = new()
            {
                XmlResolver = null
            };
            xmlDoc.LoadXml(content);

            var nodes = xmlDoc.SelectNodes("//string");

            if (nodes == null || nodes.Count == 0)
            {
                nodes = xmlDoc.SelectNodes("//entry");
            }

            if (nodes == null)
            {
                return;
            }

            foreach (XmlNode node in nodes)
            {
                string? key = node.Attributes?["name"]?.Value ?? node.Attributes?["key"]?.Value;
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }

                SetTranslationValue(key, node.InnerText, targetLang);
            }
        }
        catch (System.Exception ex)
        {
            Error($"Failed to inject locale XML: {ex.Message}");
        }
    }

    private static void SetTranslationValue(string key, string value, MiraLanguage? targetLang)
    {
        value = NormalizeTranslationText(value);

        if (targetLang.HasValue)
        {
            var langEnum = targetLang.Value;
            if (!MiraLocaleManager.Locale.TryGetValue(langEnum, out var dict))
            {
                dict = [];
                MiraLocaleManager.Locale[langEnum] = dict;
            }

            dict[key] = value;
            return;
        }

        foreach (var langEnum in MiraLocaleManager.LangList.Keys)
        {
            if (!MiraLocaleManager.Locale.TryGetValue(langEnum, out var dict))
            {
                dict = [];
                MiraLocaleManager.Locale[langEnum] = dict;
            }

            dict[key] = value;
        }
    }
}

