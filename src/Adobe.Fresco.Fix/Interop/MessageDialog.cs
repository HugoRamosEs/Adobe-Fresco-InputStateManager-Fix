namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Shows messages to the user.
/// </summary>
internal static class MessageDialog
{
    /// <summary>
    /// Shows a warning and waits until the user closes it.
    /// </summary>
    /// <param name="text">Message to show.</param>
    internal static void ShowWarning(string text) =>
        _ = User32.MessageBox(owner: 0, text, "FrescoFix", User32.MessageBoxWarning);
}
