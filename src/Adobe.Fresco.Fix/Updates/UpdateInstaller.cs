using System.Diagnostics;
using System.IO.Compression;
using Adobe.Fresco.Fix.Commands;

namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Replaces the installed executable. Windows allows renaming it while it runs, but not deleting it.
/// </summary>
/// <param name="executablePath">Path of the installed executable.</param>
internal sealed class UpdateInstaller(string executablePath)
{
    private const string ExecutableName = "FrescoFix.exe";

    private static readonly TimeSpan s_startTimeout = TimeSpan.FromSeconds(30);

    private readonly string _newPath = Path.ChangeExtension(executablePath, ".new.exe");
    private readonly string _oldPath = Path.ChangeExtension(executablePath, ".old.exe");

    /// <summary>
    /// Deletes the files left by the previous update.
    /// </summary>
    internal void DeleteLeftovers()
    {
        File.Delete(_newPath);
        File.Delete(_oldPath);
    }

    /// <summary>
    /// Installs the executable of a release archive. If anything fails, the current one stays in place.
    /// </summary>
    /// <param name="archive">Contents of the release archive.</param>
    /// <exception cref="InvalidDataException">The archive does not contain a working executable.</exception>
    internal void Install(byte[] archive)
    {
        using (ZipArchive zip = new(new MemoryStream(archive)))
        {
            ZipArchiveEntry entry = zip.GetEntry(ExecutableName)
                ?? throw new InvalidDataException($"The downloaded file does not contain {ExecutableName}.");
            entry.ExtractToFile(_newPath, overwrite: true);
        }

        CheckThatItStarts(_newPath);
        File.Move(executablePath, _oldPath, overwrite: true);
        try
        {
            File.Move(_newPath, executablePath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            File.Move(_oldPath, executablePath);
            throw;
        }
    }

    /// <summary>
    /// Runs a harmless command, because antivirus or Smart App Control can block a new executable.
    /// </summary>
    /// <param name="path">Path of the new executable.</param>
    private static void CheckThatItStarts(string path)
    {
        using Process process = Process.Start(new ProcessStartInfo(path, [StatusCommand.Option]) { CreateNoWindow = true })!;
        if (!process.WaitForExit(s_startTimeout) || process.ExitCode is < ExitCode.Success or > ExitCode.NotRunning)
        {
            throw new InvalidDataException("The new version does not start on this computer.");
        }
    }
}
