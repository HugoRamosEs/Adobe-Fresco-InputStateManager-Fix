using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Monitoring;

namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Default command: stays resident and protects Fresco each time it starts.
/// </summary>
internal static class MonitorCommand
{
    private const string SingleInstanceName = @"Local\FrescoFix.Monitor";

    /// <summary>
    /// Runs until the user session ends. Exits at once if another instance is running.
    /// </summary>
    /// <returns><see cref="ExitCode.Success"/>.</returns>
    internal static int Run()
    {
        using Mutex mutex = new(initiallyOwned: true, SingleInstanceName, out bool isFirstInstance);
        if (isFirstInstance)
        {
            FileLog.Default.Write($"FrescoFix {ProductInfo.Version} started.");
            new FrescoMonitor(StartProtection).Run();
        }

        return ExitCode.Success;
    }

    /// <summary>
    /// Protects an instance from a short-lived process, so that this one never holds the memory it needs.
    /// </summary>
    /// <param name="processId">Identifier of the Fresco process.</param>
    private static void StartProtection(int processId)
    {
        try
        {
            string[] arguments = [ProtectCommand.Option, processId.ToString(CultureInfo.InvariantCulture)];
            Process.Start(Environment.ProcessPath!, arguments).Dispose();
        }
        catch (Win32Exception exception)
        {
            FileLog.Default.Write($"PID {processId}: NOT PROTECTED. {exception.Message}");
        }
    }
}
