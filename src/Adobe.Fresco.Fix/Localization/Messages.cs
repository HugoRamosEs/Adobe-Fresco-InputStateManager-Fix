using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Localization;

/// <summary>
/// Messages in the display language of Windows. The log and the command line are always in English.
/// </summary>
internal static class Messages
{
    private static readonly MessageTexts s_texts = MessageTexts.ForLanguages(Kernel32.GetDisplayLanguages());

    /// <summary>
    /// Gets a value indicating whether the messages are written from right to left.
    /// </summary>
    internal static bool RightToLeft => s_texts.RightToLeft;

    /// <summary>
    /// Explains that FrescoFix is not an application to open.
    /// </summary>
    /// <param name="current">Running version.</param>
    /// <returns>The message.</returns>
    internal static string NotAnApp(Version current) => Fill(s_texts.NotAnApp, ("{current}", current));

    /// <summary>
    /// Warns that the fix could not be applied.
    /// </summary>
    /// <param name="detail">Technical reason, usually in English.</param>
    /// <returns>The message.</returns>
    internal static string NotProtected(string detail) => $"{s_texts.NotProtected}\n\n{TechnicalDetail(detail)}";

    /// <summary>
    /// Asks whether to install a new version.
    /// </summary>
    /// <param name="latest">Version to install.</param>
    /// <param name="current">Running version.</param>
    /// <param name="days">Days until the question is asked again.</param>
    /// <returns>The message.</returns>
    internal static string UpdateAvailable(Version latest, Version current, int days) =>
        Fill(s_texts.UpdateAvailable, ("{latest}", latest), ("{current}", current), ("{days}", days));

    /// <summary>
    /// Tells that a new version is being installed.
    /// </summary>
    /// <param name="latest">Version to install.</param>
    /// <returns>The message.</returns>
    internal static string Updating(Version latest) => Fill(s_texts.Updating, ("{latest}", latest));

    /// <summary>
    /// Asks the user to restart Fresco to finish an update.
    /// </summary>
    /// <param name="latest">Installed version.</param>
    /// <returns>The message.</returns>
    internal static string UpdateInstalled(Version latest) => Fill(s_texts.UpdateInstalled, ("{latest}", latest));

    /// <summary>
    /// Warns that a new version could not be installed.
    /// </summary>
    /// <param name="latest">Version that was not installed.</param>
    /// <param name="detail">Technical reason, usually in English.</param>
    /// <returns>The message.</returns>
    internal static string UpdateFailed(Version latest, string detail) =>
        $"{Fill(s_texts.UpdateFailed, ("{latest}", latest))}\n\n{TechnicalDetail(detail)}";

    private static string TechnicalDetail(string detail) => Fill(s_texts.TechnicalDetail, ("{detail}", detail));

    private static string Fill(string text, params ReadOnlySpan<(string Name, object Value)> values)
    {
        foreach ((string name, object value) in values)
        {
            text = text.Replace(name, value.ToString(), StringComparison.Ordinal);
        }

        return text;
    }
}
