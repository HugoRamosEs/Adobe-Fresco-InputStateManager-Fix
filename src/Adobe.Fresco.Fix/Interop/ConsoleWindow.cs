namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Console support for a windowed executable.
/// </summary>
internal static class ConsoleWindow
{
    /// <summary>
    /// Sends output to the console that started the process, if there is one.
    /// </summary>
    internal static void AttachToParent() => _ = Kernel32.AttachConsole(Kernel32.AttachParentProcess);
}
