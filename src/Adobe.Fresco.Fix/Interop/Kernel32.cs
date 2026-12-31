using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions imported from kernel32.dll.
/// </summary>
internal static partial class Kernel32
{
    /// <summary>
    /// Identifies the parent process in <see cref="AttachConsole"/>.
    /// </summary>
    internal const uint AttachParentProcess = uint.MaxValue;

    /// <summary>
    /// LIST_MODULES_64BIT: list only 64-bit modules.
    /// </summary>
    internal const uint ListModules64Bit = 0x02;

    /// <summary>
    /// WAIT_OBJECT_0: the object is signaled. For a process, it has exited.
    /// </summary>
    internal const uint WaitObject0 = 0;

    /// <summary>
    /// ERROR_SUCCESS: the function succeeded.
    /// </summary>
    internal const int ErrorSuccess = 0;

    private const string Library = "kernel32.dll";

    [LibraryImport(Library, SetLastError = true)]
    internal static partial SafeProcessHandle OpenProcess(
        ProcessAccessRights desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, int processId);

    [LibraryImport(Library, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool ReadProcessMemory(
        SafeProcessHandle process, nint baseAddress, Span<byte> buffer, nuint size, out nuint bytesRead);

    [LibraryImport(Library, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool WriteProcessMemory(
        SafeProcessHandle process, nint baseAddress, ReadOnlySpan<byte> buffer, nuint size, out nuint bytesWritten);

    [LibraryImport(Library, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool FlushInstructionCache(SafeProcessHandle process, nint baseAddress, nuint size);

    [LibraryImport(Library, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool AttachConsole(uint processId);

    [LibraryImport(Library)]
    internal static partial uint WaitForSingleObject(SafeProcessHandle handle, uint milliseconds);

    [LibraryImport(Library)]
    internal static partial uint GetCurrentThreadId();

    [LibraryImport(Library, EntryPoint = "QueryFullProcessImageNameW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool QueryFullProcessImageName(
        SafeProcessHandle process, uint flags, Span<char> path, ref uint length);

    [LibraryImport(Library, StringMarshalling = StringMarshalling.Utf16)]
    internal static partial int GetApplicationUserModelId(SafeProcessHandle process, ref uint length, Span<char> applicationId);

    [LibraryImport(Library, EntryPoint = "K32EnumProcesses", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool EnumProcesses(Span<int> processIds, uint sizeInBytes, out uint bytesReturned);

    [LibraryImport(Library, EntryPoint = "K32EnumProcessModulesEx", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool EnumProcessModules(
        SafeProcessHandle process, Span<nint> modules, uint sizeInBytes, out uint bytesNeeded, uint filter);

    [LibraryImport(Library, EntryPoint = "K32GetModuleBaseNameW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    internal static partial uint GetModuleBaseName(SafeProcessHandle process, nint module, Span<char> name, uint length);

    [LibraryImport(Library, EntryPoint = "K32GetModuleInformation", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool GetModuleInformation(
        SafeProcessHandle process, nint module, out ModuleInformation information, uint sizeInBytes);

    /// <summary>
    /// Win32 MODULEINFO structure.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct ModuleInformation
    {
        public nint BaseAddress;
        public uint ImageSize;
        public nint EntryPoint;
    }
}
