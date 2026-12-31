using System.Runtime.InteropServices;

namespace Adobe.Fresco.TestTarget;

/// <summary>
/// Functions imported from kernel32.dll.
/// </summary>
internal static partial class NativeMethods
{
    internal const uint DontResolveDllReferences = 0x0000_0001;

    [LibraryImport("kernel32.dll", EntryPoint = "LoadLibraryExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial nint LoadLibraryEx(string fileName, nint reserved, uint flags);
}
