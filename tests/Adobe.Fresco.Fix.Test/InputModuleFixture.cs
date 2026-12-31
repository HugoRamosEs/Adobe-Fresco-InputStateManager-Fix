using System.IO.Compression;
using System.Reflection;
using System.Reflection.PortableExecutable;
using Adobe.Fresco.Fix.Patching;

namespace Adobe.Fresco.Fix.Test;

/// <summary>
/// Provides the real input module from the official Windows App SDK packages.
/// </summary>
internal static class InputModuleFixture
{
    /// <summary>
    /// SDK version bundled with Fresco 5.5.5 and 5.7.1 (module 10.0.22624.1040).
    /// </summary>
    internal const string FrescoSdkVersion = "1.4.230913002";

    /// <summary>
    /// Last release of the 1.4 branch.
    /// </summary>
    internal const string LatestSdkVersion = "1.4.240802001";

    private static readonly string s_packageRoot = typeof(InputModuleFixture).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(attribute => attribute.Key == "NuGetPackageRoot").Value!;

    /// <summary>
    /// Reads the module file from a package.
    /// </summary>
    /// <param name="sdkVersion">Windows App SDK package version.</param>
    /// <returns>The contents of the DLL file.</returns>
    internal static byte[] ReadFile(string sdkVersion)
    {
        string package = Path.Combine(
            s_packageRoot, "microsoft.windowsappsdk", sdkVersion, "tools", "MSIX", "win10-x64", "Microsoft.WindowsAppRuntime.1.4.msix");
        using ZipArchive archive = ZipFile.OpenRead(package);
        using Stream source = archive.GetEntry(InputModulePatcher.ModuleName)!.Open();
        using MemoryStream file = new();
        source.CopyTo(file);
        return file.ToArray();
    }

    /// <summary>
    /// Lays out the module sections as the Windows loader does.
    /// </summary>
    /// <param name="sdkVersion">Windows App SDK package version.</param>
    /// <returns>The module image, where offsets equal RVAs.</returns>
    internal static byte[] ReadImage(string sdkVersion)
    {
        byte[] file = ReadFile(sdkVersion);
        using PEReader reader = new(new MemoryStream(file));
        PEHeader header = reader.PEHeaders.PEHeader!;

        byte[] image = new byte[header.SizeOfImage];
        file.AsSpan(0, header.SizeOfHeaders).CopyTo(image);
        foreach (SectionHeader section in reader.PEHeaders.SectionHeaders)
        {
            int size = Math.Min(section.SizeOfRawData, section.VirtualSize);
            file.AsSpan(section.PointerToRawData, size).CopyTo(image.AsSpan(section.VirtualAddress));
        }

        return image;
    }
}
