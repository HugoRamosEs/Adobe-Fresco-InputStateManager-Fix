namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Controls the physical memory used by the current process.
/// </summary>
internal static class WorkingSet
{
    /// <summary>
    /// Returns unused physical memory to Windows. Pages come back on demand, so call it only before a long wait.
    /// </summary>
    internal static void Trim() =>
        _ = Kernel32.SetProcessWorkingSetSize(Kernel32.GetCurrentProcess(), minimum: -1, maximum: -1);
}
