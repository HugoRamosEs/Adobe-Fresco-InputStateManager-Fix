namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Subset of the Win32 process access rights.
/// </summary>
[Flags]
internal enum ProcessAccessRights : uint
{
    /// <summary>
    /// PROCESS_VM_OPERATION: change memory protection.
    /// </summary>
    VirtualMemoryOperation = 0x0008,

    /// <summary>
    /// PROCESS_VM_READ: read memory.
    /// </summary>
    VirtualMemoryRead = 0x0010,

    /// <summary>
    /// PROCESS_VM_WRITE: write memory.
    /// </summary>
    VirtualMemoryWrite = 0x0020,

    /// <summary>
    /// PROCESS_QUERY_INFORMATION: list the loaded modules.
    /// </summary>
    QueryInformation = 0x0400,

    /// <summary>
    /// PROCESS_SUSPEND_RESUME: suspend and resume all threads.
    /// </summary>
    SuspendResume = 0x0800,

    /// <summary>
    /// PROCESS_QUERY_LIMITED_INFORMATION: read the executable path.
    /// </summary>
    QueryLimitedInformation = 0x1000,

    /// <summary>
    /// SYNCHRONIZE: detect that the process has exited.
    /// </summary>
    Synchronize = 0x0010_0000,
}
