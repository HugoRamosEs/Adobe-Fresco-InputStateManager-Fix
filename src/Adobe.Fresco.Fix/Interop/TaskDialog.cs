using System.Runtime.InteropServices;
using Adobe.Fresco.Fix.Localization;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Windows task dialog. While it is open, its owner does not accept input.
/// </summary>
/// <param name="owner">Window that the dialog blocks, or zero to stay on top of every window.</param>
/// <param name="text">Text of the dialog.</param>
/// <param name="icon">One of the icons of <see cref="Comctl32"/>.</param>
/// <param name="buttons">Buttons of <see cref="Comctl32"/>.</param>
internal sealed class TaskDialog(nint owner, string text, nint icon, uint buttons)
{
    private const string Title = "FrescoFix";
    private const string ParagraphBreak = "\n\n";
    private const int Handled = 0;
    private const int KeepOpen = 1;

    private static readonly nint s_smallIcon = LoadIcon(User32.SmallIconSize);
    private static readonly nint s_largeIcon = LoadIcon(User32.LargeIconSize);

    private nint _window;

    /// <summary>
    /// Gets a value indicating whether the first paragraph is shown as a heading.
    /// </summary>
    internal bool HasHeading { get; init; }

    /// <summary>
    /// Gets a value indicating whether the dialog has a progress bar.
    /// </summary>
    internal bool HasProgressBar { get; init; }

    /// <summary>
    /// Gets the action that runs about every 200 milliseconds. It receives the time since the dialog opened.
    /// </summary>
    internal Action<TaskDialog, TimeSpan>? Tick { get; init; }

    /// <summary>
    /// Gets a value indicating whether the close button and the Esc key are ignored.
    /// </summary>
    internal bool NeedsAnswer { get; init; }

    /// <summary>
    /// Gets the function that decides whether the dialog closes after choosing a button.
    /// </summary>
    internal Func<bool>? CanClose { get; init; }

    /// <summary>
    /// Shows the dialog and waits until it closes.
    /// </summary>
    /// <returns>The chosen button, or zero if Windows closed the dialog together with its owner.</returns>
    internal int Show()
    {
        string[] parts = HasHeading ? text.Split(ParagraphBreak, count: 2) : [string.Empty, text];
        nint title = Marshal.StringToCoTaskMemUni(Title);
        nint heading = Marshal.StringToCoTaskMemUni(parts[0]);
        nint content = Marshal.StringToCoTaskMemUni(parts[^1]);
        Comctl32.DialogCallback callback = OnNotification;
        try
        {
            Comctl32.TaskDialogConfig config = new()
            {
                Size = Marshal.SizeOf<Comctl32.TaskDialogConfig>(),
                Owner = owner,
                Flags = Comctl32.FlagTimer
                    | Comctl32.FlagCloseButton
                    | Comctl32.FlagCenterOnOwner
                    | (HasProgressBar ? Comctl32.FlagProgressBar : 0)
                    | (Messages.RightToLeft ? Comctl32.FlagRightToLeft : 0),
                CommonButtons = buttons,
                Title = title,
                MainIcon = icon,
                Heading = heading,
                Content = content,
                Callback = Marshal.GetFunctionPointerForDelegate(callback),
            };
            return Comctl32.TaskDialogIndirect(config, out int button, radioButton: 0, verification: 0) == 0 ? button : 0;
        }
        finally
        {
            GC.KeepAlive(callback);
            Marshal.FreeCoTaskMem(title);
            Marshal.FreeCoTaskMem(heading);
            Marshal.FreeCoTaskMem(content);
        }
    }

    /// <summary>
    /// Chooses a button, as if the user did it.
    /// </summary>
    /// <param name="button">Identifier of the button.</param>
    internal void Click(int button) => _ = User32.SendMessage(_window, Comctl32.MessageClickButton, button, 0);

    /// <summary>
    /// Enables or disables a button.
    /// </summary>
    /// <param name="button">Identifier of the button.</param>
    /// <param name="isEnabled">Whether the user can choose it.</param>
    internal void EnableButton(int button, bool isEnabled) =>
        _ = User32.SendMessage(_window, Comctl32.MessageEnableButton, button, isEnabled ? 1 : 0);

    /// <summary>
    /// Moves the progress bar.
    /// </summary>
    /// <param name="percent">Position, from 0 to 100.</param>
    internal void SetProgress(int percent) => _ = User32.SendMessage(_window, Comctl32.MessageSetProgress, percent, 0);

    private static nint LoadIcon(int sizeMetric)
    {
        int size = User32.GetSystemMetrics(sizeMetric);
        return User32.LoadImage(NativeLibrary.GetMainProgramHandle(), User32.ApplicationIcon, User32.ImageTypeIcon, size, size, options: 0);
    }

    private int OnNotification(nint window, uint notification, nint wParam, nint lParam, nint data)
    {
        switch (notification)
        {
            case Comctl32.NotificationCreated:
                Prepare(window);
                return Handled;
            case Comctl32.NotificationTimer:
                Tick?.Invoke(this, TimeSpan.FromMilliseconds(wParam));
                return Handled;
            case Comctl32.NotificationButtonClicked:
                return (NeedsAnswer && wParam == User32.ButtonCancel) || CanClose?.Invoke() == false ? KeepOpen : Handled;
            default:
                return Handled;
        }
    }

    private void Prepare(nint window)
    {
        _window = window;
        _ = User32.SendMessage(window, User32.SetIconMessage, User32.SmallIconType, s_smallIcon);
        _ = User32.SendMessage(window, User32.SetIconMessage, User32.LargeIconType, s_largeIcon);
        if (NeedsAnswer)
        {
            _ = User32.EnableMenuItem(User32.GetSystemMenu(window, revert: false), User32.CloseCommand, User32.MenuItemDisabled);
        }

        if (owner == 0)
        {
            _ = User32.SetWindowPos(window, User32.TopMost, 0, 0, 0, 0, User32.KeepSizeAndPosition);
        }
    }
}
