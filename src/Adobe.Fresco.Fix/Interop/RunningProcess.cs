using System.Diagnostics;
using Microsoft.Win32.SafeHandles;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Lightweight reference to a process. While it is open, Windows does not reuse the identifier.
/// </summary>
internal sealed class RunningProcess : IDisposable
{
    private const int MaxPathLength = 1024;
    private const int MaxProcessCount = 4096;
    private const int MaxApplicationIdLength = 130;

    private static readonly TimeSpan s_windowInterval = TimeSpan.FromSeconds(1);

    private readonly SafeProcessHandle _handle;

    private RunningProcess(int id, SafeProcessHandle handle)
    {
        Id = id;
        _handle = handle;
    }

    /// <summary>
    /// Gets the process identifier.
    /// </summary>
    internal int Id { get; }

    /// <summary>
    /// Gets a value indicating whether the process has exited.
    /// </summary>
    internal bool HasExited => WaitForExit(TimeSpan.Zero);

    /// <summary>
    /// Gets the identifier that opens the packaged application, or <see langword="null"/> if it is not packaged.
    /// </summary>
    internal string? ApplicationId
    {
        get
        {
            // The returned length includes the null terminator.
            Span<char> id = stackalloc char[MaxApplicationIdLength];
            uint length = MaxApplicationIdLength;
            return Kernel32.GetApplicationUserModelId(_handle, ref length, id) == Kernel32.ErrorSuccess
                ? new string(id[..((int)length - 1)])
                : null;
        }
    }

    /// <summary>
    /// Gets the main window, or zero if there is none or it does not respond.
    /// </summary>
    internal nint MainWindow
    {
        get
        {
            try
            {
                using Process process = Process.GetProcessById(Id);
                return process.MainWindowHandle != 0 && process.Responding ? process.MainWindowHandle : 0;
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
            {
                // The process has just exited.
                return 0;
            }
        }
    }

    /// <summary>
    /// Opens a process if it runs the given executable.
    /// </summary>
    /// <param name="processId">Identifier of the process.</param>
    /// <param name="executableName">Expected file name, compared without case.</param>
    /// <returns>The process, or <see langword="null"/> if it does not match or cannot be opened.</returns>
    internal static RunningProcess? TryOpen(int processId, string executableName)
    {
        SafeProcessHandle handle = Kernel32.OpenProcess(
            ProcessAccessRights.QueryLimitedInformation | ProcessAccessRights.Synchronize, inheritHandle: false, processId);

        Span<char> path = stackalloc char[MaxPathLength];
        uint length = MaxPathLength;
        if (!handle.IsInvalid
            && Kernel32.QueryFullProcessImageName(handle, flags: 0, path, ref length)
            && Path.GetFileName(path[..(int)length]).Equals(executableName, StringComparison.OrdinalIgnoreCase))
        {
            return new RunningProcess(processId, handle);
        }

        handle.Dispose();
        return null;
    }

    /// <summary>
    /// Opens every process that runs the given executable.
    /// </summary>
    /// <param name="executableName">File name, compared without case.</param>
    /// <returns>The matching processes. The caller must dispose them.</returns>
    internal static List<RunningProcess> FindAll(string executableName)
    {
        Span<int> processIds = stackalloc int[MaxProcessCount];
        _ = Kernel32.EnumProcesses(processIds, MaxProcessCount * sizeof(int), out uint size);

        List<RunningProcess> processes = [];
        foreach (int processId in processIds[..((int)size / sizeof(int))])
        {
            if (TryOpen(processId, executableName) is { } process)
            {
                processes.Add(process);
            }
        }

        return processes;
    }

    /// <summary>
    /// Waits until the main window is open and responds. It must be the same one twice in a row.
    /// </summary>
    /// <param name="timeout">Longest time to wait.</param>
    /// <returns>The handle of the window, or zero if there is none.</returns>
    internal nint WaitForMainWindow(TimeSpan timeout)
    {
        long start = Stopwatch.GetTimestamp();
        nint previous = 0;
        while (!HasExited && Stopwatch.GetElapsedTime(start) < timeout)
        {
            nint window = MainWindow;
            if (window != 0 && window == previous)
            {
                return window;
            }

            previous = window;
            Thread.Sleep(s_windowInterval);
        }

        return 0;
    }

    /// <summary>
    /// Asks the main window to close. The application can still ask the user to save.
    /// </summary>
    internal void RequestClose()
    {
        using Process process = Process.GetProcessById(Id);
        _ = process.CloseMainWindow();
    }

    /// <summary>
    /// Waits until the process exits.
    /// </summary>
    /// <param name="timeout">Longest time to wait.</param>
    /// <returns><see langword="true"/> if the process has exited.</returns>
    internal bool WaitForExit(TimeSpan timeout) =>
        Kernel32.WaitForSingleObject(_handle, (uint)timeout.TotalMilliseconds) == Kernel32.WaitObject0;

    /// <inheritdoc/>
    public void Dispose() => _handle.Dispose();
}
