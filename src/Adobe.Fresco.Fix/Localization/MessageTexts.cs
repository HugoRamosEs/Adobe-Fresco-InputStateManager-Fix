using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adobe.Fresco.Fix.Localization;

/// <summary>
/// Texts of one language in messages.json. Words in braces, such as {latest}, are replaced by <see cref="Messages"/>.
/// </summary>
/// <param name="NotAnApp">Explains that FrescoFix is not an application to open.</param>
/// <param name="NotProtected">Warns that the fix could not be applied.</param>
/// <param name="UpdateAvailable">Asks whether to install a new version.</param>
/// <param name="Updating">Tells that the new version is being installed.</param>
/// <param name="UpdateInstalled">Asks the user to restart Fresco to finish an update.</param>
/// <param name="UpdateFailed">Warns that a new version could not be installed.</param>
/// <param name="TechnicalDetail">Introduces the reason of a failure.</param>
/// <param name="RightToLeft">Whether the language is written from right to left.</param>
internal sealed partial record MessageTexts(
    string NotAnApp,
    string NotProtected,
    string UpdateAvailable,
    string Updating,
    string UpdateInstalled,
    string UpdateFailed,
    string TechnicalDetail,
    bool RightToLeft = false)
{
    private const string FileName = "messages.json";
    private const string DefaultLanguage = "en";

    /// <summary>
    /// Reads the texts of every language.
    /// </summary>
    /// <returns>The texts by language name, such as "es" or "pt-PT".</returns>
    internal static IReadOnlyDictionary<string, MessageTexts> LoadAll()
    {
        using Stream file = Assembly.GetExecutingAssembly().GetManifestResourceStream(FileName)!;
        return JsonSerializer.Deserialize(file, FileContext.Default.DictionaryStringMessageTexts)!;
    }

    /// <summary>
    /// Chooses the first language that is translated.
    /// </summary>
    /// <param name="languages">Language names, in order of preference.</param>
    /// <returns>The texts in that language, or in English if there is none.</returns>
    internal static MessageTexts ForLanguages(IEnumerable<string> languages)
    {
        IReadOnlyDictionary<string, MessageTexts> all = LoadAll();
        return all[languages.FirstOrDefault(all.ContainsKey) ?? DefaultLanguage];
    }

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)]
    [JsonSerializable(typeof(Dictionary<string, MessageTexts>))]
    private sealed partial class FileContext : JsonSerializerContext;
}
