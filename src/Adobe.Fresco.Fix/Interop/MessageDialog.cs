namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Messages for the user. The ones about a running application block its window until they are answered.
/// </summary>
internal static class MessageDialog
{
    /// <summary>
    /// Progress from which <see cref="RunAsync"/> does not let the user cancel.
    /// </summary>
    internal const int LastPercentToCancel = 90;

    private const int MaxAttempts = 3;
    private const int TicksAtTheEnd = 3;

    // Task Scheduler ends FrescoFix after one hour, and that would leave the application blocked.
    private static readonly TimeSpan s_answerTimeout = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan s_workTimeout = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan s_windowTimeout = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Shows a message that does not belong to any application.
    /// </summary>
    /// <param name="text">Message to show.</param>
    internal static void ShowInformation(string text) =>
        _ = new TaskDialog(owner: 0, text, Comctl32.IconInformation, Comctl32.ButtonOk).Show();

    /// <summary>
    /// Shows a message about an application.
    /// </summary>
    /// <param name="application">Application to block.</param>
    /// <param name="text">Message to show.</param>
    internal static void ShowInformation(RunningProcess application, string text) =>
        _ = Show(application, text, Comctl32.IconInformation, Comctl32.ButtonOk, User32.ButtonOk);

    /// <summary>
    /// Shows a warning about an application.
    /// </summary>
    /// <param name="application">Application to block.</param>
    /// <param name="text">Message to show.</param>
    internal static void ShowWarning(RunningProcess application, string text) =>
        _ = Show(application, text, Comctl32.IconWarning, Comctl32.ButtonOk, User32.ButtonOk);

    /// <summary>
    /// Asks a question that is answered with Yes or No. Its first paragraph is the heading.
    /// </summary>
    /// <param name="application">Application to block.</param>
    /// <param name="text">Question to show.</param>
    /// <returns>The answer, or <see langword="null"/> if there was none.</returns>
    internal static bool? Ask(RunningProcess application, string text) =>
        Show(application, text, Comctl32.IconInformation, Comctl32.ButtonsYesNo, User32.ButtonNo) switch
        {
            User32.ButtonYes => true,
            User32.ButtonNo => false,
            _ => null,
        };

    /// <summary>
    /// Shows the progress of a task until it ends. The first paragraph of the text is the heading.
    /// </summary>
    /// <param name="application">Application to block.</param>
    /// <param name="text">Message to show.</param>
    /// <param name="work">Task to run. It reports its progress, from 0 to 100.</param>
    /// <returns><see langword="false"/> if the user canceled it.</returns>
    internal static async Task<bool> RunAsync(RunningProcess application, string text, Func<Action<int>, CancellationToken, Task> work)
    {
        using CancellationTokenSource cancellation = new(s_workTimeout);
        int percent = 0;
        int ticksAtTheEnd = 0;
        bool isCanceled = false;
        Task task = Task.Run(() => work(value => Volatile.Write(ref percent, value), cancellation.Token));

        _ = new TaskDialog(application.MainWindow, text, Comctl32.IconInformation, Comctl32.ButtonCancel)
        {
            HasHeading = true,
            HasProgressBar = true,
            Tick = (dialog, _) =>
            {
                int current = Volatile.Read(ref percent);
                dialog.SetProgress(current);
                if (!task.IsCompleted)
                {
                    dialog.EnableButton(User32.ButtonCancel, !isCanceled && current < LastPercentToCancel);
                }
                else if (!task.IsCompletedSuccessfully || ticksAtTheEnd++ == TicksAtTheEnd)
                {
                    // The full bar stays for a moment, so that the user sees it.
                    dialog.EnableButton(User32.ButtonCancel, isEnabled: true);
                    dialog.Click(User32.ButtonCancel);
                }
            },
            CanClose = () =>
            {
                if (!task.IsCompleted)
                {
                    isCanceled = true;
                    cancellation.Cancel();
                }

                return task.IsCompleted;
            },
        }.Show();

        try
        {
            await task;
            return true;
        }
        catch (OperationCanceledException) when (isCanceled)
        {
            return false;
        }
    }

    /// <summary>
    /// Shows a dialog on the main window of an application.
    /// </summary>
    /// <returns>The chosen button, or zero if the application closed or nobody answered in time.</returns>
    private static int Show(RunningProcess application, string text, nint icon, uint buttons, int lastButton)
    {
        bool isQuestion = buttons == Comctl32.ButtonsYesNo;
        for (int attempt = 0; attempt < MaxAttempts && !application.HasExited; attempt++)
        {
            nint window = application.WaitForMainWindow(s_windowTimeout);
            bool isExpired = false;
            bool isWindowLost = false;
            int button = new TaskDialog(window, text, icon, buttons)
            {
                HasHeading = isQuestion,
                NeedsAnswer = isQuestion,
                Tick = (dialog, elapsed) =>
                {
                    isExpired = elapsed > s_answerTimeout;
                    isWindowLost = application.HasExited || (window != 0 && !User32.IsWindowVisible(window));
                    if (isExpired || isWindowLost)
                    {
                        dialog.Click(lastButton);
                    }
                },
            }.Show();

            if (isExpired)
            {
                return 0;
            }

            if (button != 0 && !isWindowLost)
            {
                return button;
            }

            // The window was temporary, such as a splash screen. Ask again on the next one.
        }

        return 0;
    }
}
