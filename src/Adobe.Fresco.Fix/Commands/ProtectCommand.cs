using System.ComponentModel;
using System.Diagnostics;
using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Interop;
using Adobe.Fresco.Fix.Localization;
using Adobe.Fresco.Fix.Patching;
using Adobe.Fresco.Fix.Updates;

namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Implements <c>--protect</c>: patches one Fresco instance, offers updates and exits.
/// </summary>
internal static class ProtectCommand
{
    /// <summary>
    /// Command-line option that selects this command. A process identifier must follow it.
    /// </summary>
    internal const string Option = "--protect";

    private static readonly TimeSpan s_retryInterval = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan s_startupTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan s_moduleLoadTimeout = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Protects the process first, and only then looks for a new version of FrescoFix.
    /// </summary>
    /// <param name="processId">Identifier of the Fresco process.</param>
    /// <returns>An <see cref="ExitCode"/> value.</returns>
    internal static async Task<int> RunAsync(int processId)
    {
        using RunningProcess? process = RunningProcess.TryOpen(processId, FrescoApp.ExecutableName);
        if (process is null)
        {
            return ExitCode.NotRunning;
        }

        int exitCode = Protect(process);
        if (!process.HasExited)
        {
            await Updater.OfferAsync(process);
        }

        return exitCode;
    }

    /// <summary>
    /// Patches the process and records the result.
    /// </summary>
    /// <param name="process">Process to protect.</param>
    /// <returns>An <see cref="ExitCode"/> value.</returns>
    private static int Protect(RunningProcess process)
    {
        try
        {
            PatchReport? report = WaitAndApply(process);
            if (report is not null)
            {
                FileLog.Default.Write($"PID {process.Id}: {report}");
                return ExitCode.Success;
            }

            if (!process.HasExited)
            {
                FileLog.Default.Write($"PID {process.Id}: this version of Fresco does not load {InputModulePatcher.ModuleName}.");
            }

            return ExitCode.NotRunning;
        }
        catch (Exception exception) when (InputModulePatcher.IsExpectedFailure(exception))
        {
            FileLog.Default.Write($"PID {process.Id}: NOT PROTECTED. {exception.Message}");
            MessageDialog.ShowWarning(process, Messages.NotProtected(exception.Message));
            return ExitCode.NotProtected;
        }
    }

    /// <summary>
    /// Retries until the module is patched, the process exits or the module load timeout expires.
    /// </summary>
    /// <param name="process">Process to protect.</param>
    /// <returns>The report, or <see langword="null"/> if there was nothing to patch.</returns>
    private static PatchReport? WaitAndApply(RunningProcess process)
    {
        long start = Stopwatch.GetTimestamp();
        while (!process.HasExited && Stopwatch.GetElapsedTime(start) < s_moduleLoadTimeout)
        {
            try
            {
                if (InputModulePatcher.Apply(process.Id) is { } report)
                {
                    return report;
                }
            }
            catch (Win32Exception) when (process.HasExited || Stopwatch.GetElapsedTime(start) < s_startupTimeout)
            {
                // Reading a process that is starting or closing can fail.
            }

            Thread.Sleep(s_retryInterval);
        }

        return null;
    }
}
