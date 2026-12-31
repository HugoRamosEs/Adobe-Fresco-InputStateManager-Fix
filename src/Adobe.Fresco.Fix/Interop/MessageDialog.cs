namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Shows messages to the user, always on top because Fresco usually covers the screen.
/// </summary>
internal static class MessageDialog
{
    /// <summary>
    /// Shows a message and waits until the user closes it.
    /// </summary>
    /// <param name="text">Message to show.</param>
    internal static void ShowInformation(string text) => _ = Show(text, User32.MessageBoxInformation);

    /// <summary>
    /// Shows a warning and waits until the user closes it.
    /// </summary>
    /// <param name="text">Message to show.</param>
    internal static void ShowWarning(string text) => _ = Show(text, User32.MessageBoxWarning);

    /// <summary>
    /// Asks a question that is answered with Yes or No.
    /// </summary>
    /// <param name="text">Question to show.</param>
    /// <returns><see langword="true"/> if the user chose Yes.</returns>
    internal static bool Confirm(string text) =>
        Show(text, User32.MessageBoxYesNo | User32.MessageBoxInformation) == User32.MessageBoxResultYes;

    private static int Show(string text, uint type) =>
        User32.MessageBox(owner: 0, text, "FrescoFix", type | User32.MessageBoxOnTop);
}
