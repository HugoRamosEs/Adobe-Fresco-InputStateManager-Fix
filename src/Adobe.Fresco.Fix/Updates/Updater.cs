using System.ComponentModel;
using System.Text.Json;
using Adobe.Fresco.Fix.Diagnostics;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Offers new versions of FrescoFix while Fresco is open.
/// </summary>
internal static class Updater
{
    private const string SingleInstanceName = @"Local\FrescoFix.Updater";

    private static readonly TimeSpan s_requestTimeout = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Asks the user to install a newer version, if there is one. Failures never affect Fresco.
    /// </summary>
    /// <param name="fresco">Running Fresco instance, which restarts after the update.</param>
    /// <returns>A task that ends when there is nothing left to do.</returns>
    internal static async Task OfferAsync(RunningProcess fresco)
    {
        // Only the installed copy updates itself, and only one question is shown at a time.
        using Mutex mutex = new(initiallyOwned: true, SingleInstanceName, out bool isFirstInstance);
        if (!isFirstInstance || !ProductInfo.InstalledPath.Equals(Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        UpdateInstaller installer = new(ProductInfo.InstalledPath);
        using HttpClient http = new() { Timeout = s_requestTimeout };
        GitHubReleases releases = new(http);
        if (await FindAcceptedUpdateAsync(releases, installer) is not { } update)
        {
            return;
        }

        try
        {
            installer.Install(await releases.DownloadAsync(update));
            FileLog.Default.Write($"Updated from {ProductInfo.Version} to {update.Version}.");
            if (!fresco.HasExited && !FrescoApp.Restart(fresco))
            {
                MessageDialog.ShowInformation($"FrescoFix {update.Version} is installed. Close Fresco and open it again to use it.");
            }
        }
        catch (Exception exception) when (IsExpectedFailure(exception))
        {
            FileLog.Default.Write($"The update to {update.Version} failed. {exception.Message}");
            MessageDialog.ShowWarning($"FrescoFix could not be updated to {update.Version}.\n\n{exception.Message}");
        }
    }

    /// <summary>
    /// Looks for a new version and asks the user about it.
    /// </summary>
    /// <param name="releases">Source of the published versions.</param>
    /// <param name="installer">Installer of the running copy.</param>
    /// <returns>The update that the user accepted, or <see langword="null"/>.</returns>
    private static async Task<AppUpdate?> FindAcceptedUpdateAsync(GitHubReleases releases, UpdateInstaller installer)
    {
        UpdateReminder reminder = new(Path.Combine(ProductInfo.DataDirectory, "update-later.txt"));
        try
        {
            installer.DeleteLeftovers();
            AppUpdate? update = await releases.FindNewerAsync(ProductInfo.Version);
            if (update is null || reminder.IsSnoozed(update.Version, DateTime.UtcNow))
            {
                return null;
            }

            if (MessageDialog.Confirm($"""
                FrescoFix {update.Version} is available. You have {ProductInfo.Version}.

                Do you want to update now? Fresco will close and open again, so save your work first.

                If you choose No, you will be asked again in {UpdateReminder.Days} days.
                """))
            {
                return update;
            }

            reminder.Snooze(update.Version);
        }
        catch (Exception exception) when (IsExpectedFailure(exception))
        {
            // Without a connection, for example. It is checked again the next time that Fresco opens.
            FileLog.Default.Write($"Updates could not be checked. {exception.Message}");
        }

        return null;
    }

    private static bool IsExpectedFailure(Exception exception) =>
        exception is HttpRequestException or OperationCanceledException or JsonException or IOException
            or InvalidDataException or UnauthorizedAccessException or Win32Exception or ArgumentException
            or InvalidOperationException;
}
