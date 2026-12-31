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
    internal static string Version { get; } =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "unknown";
}
