using Microsoft.Win32.SafeHandles;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Lightweight reference to a process. While it is open, Windows does not reuse the identifier.
/// </summary>
internal sealed class RunningProcess : IDisposable
{
    private const int MaxPathLength = 1024;
    private const int MaxProcessCount = 4096;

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
    internal bool HasExited => Kernel32.WaitForSingleObject(_handle, milliseconds: 0) == Kernel32.WaitObject0;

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

    /// <inheritdoc/>
    public void Dispose() => _handle.Dispose();
}
