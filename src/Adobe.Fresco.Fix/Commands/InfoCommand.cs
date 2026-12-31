using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Interop;
using Adobe.Fresco.Fix.Localization;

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
        MessageDialog.ShowInformation(Messages.NotAnApp(ProductInfo.Version));
        return ExitCode.Success;
    }
}
