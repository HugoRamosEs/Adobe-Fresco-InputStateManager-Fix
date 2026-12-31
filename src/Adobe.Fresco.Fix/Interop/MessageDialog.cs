using System.Runtime.InteropServices;
using Adobe.Fresco.Fix.Localization;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Shows messages to the user, always on top because Fresco usually covers the screen.
/// </summary>
internal static class MessageDialog
{
    private static readonly nint s_smallIcon = LoadIcon(User32.SmallIconSize);
    private static readonly nint s_largeIcon = LoadIcon(User32.LargeIconSize);
    private static readonly User32.HookCallback s_onWindowEvent = OnWindowEvent;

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

    private static int Show(string text, uint type)
    {
        uint direction = Messages.RightToLeft ? User32.MessageBoxRightToLeft : 0;

        // A message box has no icon of its own, so it is set when Windows activates it.
        nint hook = User32.SetWindowsHookEx(User32.HookTypeCbt, s_onWindowEvent, module: 0, Kernel32.GetCurrentThreadId());
        try
        {
            return User32.MessageBox(owner: 0, text, "FrescoFix", type | direction | User32.MessageBoxOnTop);
        }
        finally
        {
            _ = User32.UnhookWindowsHookEx(hook);
        }
    }

    private static nint OnWindowEvent(int code, nint window, nint details)
    {
        if (code == User32.HookWindowActivated)
        {
            _ = User32.SendMessage(window, User32.SetIconMessage, User32.SmallIconType, s_smallIcon);
            _ = User32.SendMessage(window, User32.SetIconMessage, User32.LargeIconType, s_largeIcon);
        }

        return User32.CallNextHookEx(hook: 0, code, window, details);
    }

    private static nint LoadIcon(int sizeMetric)
    {
        int size = User32.GetSystemMetrics(sizeMetric);
        return User32.LoadImage(NativeLibrary.GetMainProgramHandle(), User32.ApplicationIcon, User32.ImageTypeIcon, size, size, options: 0);
    }
}
