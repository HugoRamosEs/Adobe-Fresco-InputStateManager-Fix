using System.ComponentModel;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Monitoring;

/// <summary>
/// Reports which process owns the foreground window each time it changes.
/// </summary>
internal sealed class ForegroundWatcher : IDisposable
{
    private readonly Action<int> _onChanged;
    private readonly User32.WinEventCallback _callback;
    private readonly nint _hook;

    /// <summary>
    /// Starts watching. The calling thread must run a message loop.
    /// </summary>
    /// <param name="onChanged">Receives the identifier of the foreground process.</param>
    /// <exception cref="Win32Exception">The event hook could not be installed.</exception>
    internal ForegroundWatcher(Action<int> onChanged)
    {
        _onChanged = onChanged;
        _callback = OnWinEvent;
        _hook = User32.SetWinEventHook(
            User32.EventSystemForeground,
            User32.EventSystemForeground,
            module: 0,
            _callback,
            processId: 0,
            threadId: 0,
            User32.WinEventOutOfContext | User32.WinEventSkipOwnProcess);

        if (_hook == 0)
        {
            throw new Win32Exception("The foreground event hook could not be installed.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _ = User32.UnhookWinEvent(_hook);

        // Native code uses the delegate until the hook is removed.
        GC.KeepAlive(_callback);
    }

    private void OnWinEvent(
        nint hook, uint eventType, nint window, int objectId, int childId, uint threadId, uint timestamp)
    {
        if (User32.GetWindowThreadProcessId(window, out int processId) != 0)
        {
            _onChanged(processId);
        }
    }
}
