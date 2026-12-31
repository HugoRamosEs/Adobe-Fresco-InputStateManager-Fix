using Adobe.Fresco.Fix.Interop;
using Adobe.Fresco.Fix.Patching;

namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Implements <c>--status</c>: reports whether running Fresco instances are protected.
/// </summary>
internal static class StatusCommand
{
    /// <summary>
    /// Command-line option that selects this command.
    /// </summary>
    internal const string Option = "--status";

    /// <summary>
    /// Inspects every running Fresco instance without modifying it.
    /// </summary>
    /// <returns>An <see cref="ExitCode"/> value describing the overall state.</returns>
    internal static int Run()
    {
        ConsoleWindow.AttachToParent();

        List<RunningProcess> processes = RunningProcess.FindAll(FrescoApp.ExecutableName);
        if (processes.Count == 0)
        {
            Console.WriteLine("Fresco is not running.");
            return ExitCode.NotRunning;
        }

        bool allProtected = true;
        foreach (RunningProcess process in processes)
        {
            using (process)
            {
                allProtected &= Report(process.Id);
            }
        }

        return allProtected ? ExitCode.Success : ExitCode.NotProtected;
    }

    /// <summary>
    /// Prints the state of one process.
    /// </summary>
    /// <param name="processId">Identifier of the Fresco process.</param>
    /// <returns><see langword="true"/> if the process is protected.</returns>
    private static bool Report(int processId)
    {
        try
        {
            PatchReport? report = InputModulePatcher.Inspect(processId);
            Console.WriteLine($"PID {processId}: {report?.ToString() ?? "input module not loaded"}");
            return report is { IsProtected: true };
        }
        catch (Exception exception) when (InputModulePatcher.IsExpectedFailure(exception))
        {
            Console.WriteLine($"PID {processId}: {exception.Message}");
            return false;
        }
    }
}
