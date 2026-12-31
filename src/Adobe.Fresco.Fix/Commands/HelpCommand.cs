using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Prints usage information when the command line is not recognized.
/// </summary>
internal static class HelpCommand
{
    /// <summary>
    /// Writes the usage text to the parent console.
    /// </summary>
    /// <returns><see cref="ExitCode.InvalidArguments"/>.</returns>
    internal static int Run()
    {
        ConsoleWindow.AttachToParent();
        Console.WriteLine($"""
            FrescoFix {ProductInfo.Version}

              FrescoFix.exe                  Stay resident and protect Fresco whenever it starts.
              FrescoFix.exe --status         Report whether running Fresco instances are protected.
              FrescoFix.exe --protect <PID>  Protect one Fresco process and exit.

            Log file: {FileLog.Default.Path}
            """);
        return ExitCode.InvalidArguments;
    }
}
