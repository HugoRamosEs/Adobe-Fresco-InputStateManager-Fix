using Adobe.Fresco.Fix.Localization;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
public sealed class MessageTextsTests
{
    private static readonly IReadOnlyDictionary<string, MessageTexts> s_all = MessageTexts.LoadAll();

    public static IEnumerable<string> Languages => s_all.Keys;

    [TestMethod]
    [DataRow("es-MX es en-US en", "es", DisplayName = "Region of a translated language")]
    [DataRow("pt-PT pt en-US en", "pt-PT", DisplayName = "Region with its own texts")]
    [DataRow("ca-ES-valencia ca-ES ca es-ES es", "ca", DisplayName = "Variant")]
    [DataRow("quz-PE quz es-ES es en-US en", "es", DisplayName = "Alternative chosen by Windows")]
    [DataRow("xx-XX xx", "en", DisplayName = "Not translated")]
    [DataRow("", "en", DisplayName = "Unknown language")]
    public void ForLanguages_PreferredLanguages_ReturnsFirstTranslated(string preferred, string expected) =>
        Assert.AreEqual(s_all[expected], MessageTexts.ForLanguages(preferred.Split(' ')));

    [TestMethod]
    [DynamicData(nameof(Languages))]
    public void LoadAll_AnyLanguage_KeepsTheWordsToReplace(string language)
    {
        MessageTexts texts = s_all[language];

        Assert.Contains("{current}", texts.NotAnApp);
        Assert.Contains("Install.cmd", texts.NotAnApp);
        Assert.IsFalse(string.IsNullOrWhiteSpace(texts.NotProtected));
        Assert.Contains("{latest}", texts.UpdateAvailable);
        Assert.Contains("{current}", texts.UpdateAvailable);
        Assert.Contains("{days}", texts.UpdateAvailable);
        Assert.Contains("\n\n", texts.UpdateAvailable);
        Assert.Contains("{latest}", texts.Updating);
        Assert.Contains("\n\n", texts.Updating);
        Assert.Contains("{latest}", texts.UpdateInstalled);
        Assert.Contains("{latest}", texts.UpdateFailed);
        Assert.Contains("{detail}", texts.TechnicalDetail);
    }

    [TestMethod]
    public void Messages_AnyValues_ReplacesEveryWord()
    {
        string[] messages =
        [
            Messages.NotAnApp(new Version(1, 9, 8)),
            Messages.NotProtected("reason"),
            Messages.UpdateAvailable(new Version(2, 0, 1), new Version(1, 9, 8), days: 7),
            Messages.Updating(new Version(2, 0, 1)),
            Messages.UpdateInstalled(new Version(2, 0, 1)),
            Messages.UpdateFailed(new Version(2, 0, 1), "reason"),
        ];

        foreach (string message in messages)
        {
            Assert.DoesNotContain("{", message);
        }
    }
}
