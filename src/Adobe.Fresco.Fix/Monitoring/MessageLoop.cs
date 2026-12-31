using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Monitoring;

/// <summary>
/// Minimal Win32 message loop. The thread sleeps while there are no events.
/// </summary>
internal static class MessageLoop
{
    /// <summary>
    /// Dispatches messages until the thread receives WM_QUIT.
    /// </summary>
    internal static void Run()
    {
        while (User32.GetMessage(out User32.Message message, window: 0, filterMin: 0, filterMax: 0) > 0)
        {
            _ = User32.DispatchMessage(in message);
        }
    }
}
