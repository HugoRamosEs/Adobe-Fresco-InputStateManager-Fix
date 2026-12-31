using System.Reflection;

namespace Adobe.Fresco.Fix.Diagnostics;

/// <summary>
/// Build information about the running executable.
/// </summary>
internal static class ProductInfo
{
    /// <summary>
    /// Gets the product version as <c>major.minor.patch</c>.
    /// </summary>
    internal static Version Version { get; } =
        System.Version.Parse(Assembly.GetExecutingAssembly().GetName().Version!.ToString(fieldCount: 3));

    /// <summary>
    /// Gets the folder with the log and the update reminder of the current user.
    /// </summary>
    internal static string DataDirectory { get; } = Environment.ExpandEnvironmentVariables(@"%LOCALAPPDATA%\FrescoFix");

    /// <summary>
    /// Gets the path where Install.ps1 places the executable.
    /// </summary>
    internal static string InstalledPath { get; } =
        Environment.ExpandEnvironmentVariables(@"%LOCALAPPDATA%\Programs\FrescoFix\FrescoFix.exe");
}
