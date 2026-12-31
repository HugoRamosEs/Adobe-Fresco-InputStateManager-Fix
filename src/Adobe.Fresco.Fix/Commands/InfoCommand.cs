using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Default command: explains that FrescoFix is not an application to open.
/// </summary>
internal static class InfoCommand
{
    /// <summary>
    /// Shows the explanation and exits without doing anything else.
    /// </summary>
    /// <returns><see cref="ExitCode.Success"/>.</returns>
    internal static int Run()
    {
        MessageDialog.ShowInformation($"""
            FrescoFix {ProductInfo.Version} is not an app that you open. Once installed, it starts by itself when Fresco opens, applies the fix and closes.

            If you have not installed it yet, double-click Install.cmd.
            """);
        return ExitCode.Success;
    }
}
