using System.ComponentModel;
using System.Diagnostics;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix;

/// <summary>
/// Facts about Adobe Fresco and actions on the whole application.
/// </summary>
internal static class FrescoApp
{
    /// <summary>
    /// File name of the Adobe Fresco executable.
    /// </summary>
    internal const string ExecutableName = "Fresco.exe";

    private static readonly TimeSpan s_closeTimeout = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Closes Fresco as its close button does, so that it can save, and opens it again.
    /// </summary>
    /// <param name="process">Running instance.</param>
    /// <returns><see langword="false"/> if Fresco stayed open or cannot be opened again.</returns>
    internal static bool Restart(RunningProcess process)
    {
        if (process.ApplicationId is not { } applicationId)
        {
            return false;
        }

        try
        {
            process.RequestClose();
            if (!process.WaitForExit(s_closeTimeout))
            {
                return false;
            }

            Process.Start(new ProcessStartInfo($@"shell:AppsFolder\{applicationId}") { UseShellExecute = true })?.Dispose();
            return true;
        }
        catch (Exception exception) when (exception is Win32Exception or ArgumentException or InvalidOperationException)
        {
            // The process exited while it was being closed, or Windows could not open the application.
            return false;
        }
    }
}
