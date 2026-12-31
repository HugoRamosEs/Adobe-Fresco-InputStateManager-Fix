namespace Adobe.Fresco.Fix.Commands;

/// <summary>
/// Process exit codes returned by every command.
/// </summary>
internal static class ExitCode
{
    /// <summary>
    /// The command completed and Fresco, if it was checked, is protected.
    /// </summary>
    internal const int Success = 0;

    /// <summary>
    /// At least one running Fresco instance is not protected.
    /// </summary>
    internal const int NotProtected = 1;

    /// <summary>
    /// Fresco is not running.
    /// </summary>
    internal const int NotRunning = 2;

    /// <summary>
    /// The command line is not valid.
    /// </summary>
    internal const int InvalidArguments = 64;
}
