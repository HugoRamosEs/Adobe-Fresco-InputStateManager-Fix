using System.Globalization;

namespace Adobe.Fresco.Fix.Diagnostics;

/// <summary>
/// Size-capped text log.
/// </summary>
/// <param name="path">Full path of the log file.</param>
internal sealed class FileLog(string path)
{
    private const long MaxSizeInBytes = 256 * 1024;

    /// <summary>
    /// Gets the log of the current user.
    /// </summary>
    internal static FileLog Default { get; } = new(System.IO.Path.Combine(ProductInfo.DataDirectory, "FrescoFix.log"));

    /// <summary>
    /// Gets the full path of the log file.
    /// </summary>
    internal string Path { get; } = path;

    /// <summary>
    /// Appends a line with the time and the version of FrescoFix. Logging failures never affect the caller.
    /// </summary>
    /// <param name="message">Text to record.</param>
    internal void Write(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        try
        {
            FileInfo file = new(Path);
            file.Directory?.Create();
            if (file.Exists && file.Length > MaxSizeInBytes)
            {
                file.Delete();
            }

            File.AppendAllText(Path, $"{timestamp} [{ProductInfo.Version}] {message}{Environment.NewLine}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Protecting Fresco matters more than recording it.
        }
    }
}
