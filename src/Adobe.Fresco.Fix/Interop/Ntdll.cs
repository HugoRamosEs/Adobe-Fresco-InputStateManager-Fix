using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions imported from ntdll.dll. Both return an NTSTATUS, where zero means success.
/// </summary>
internal static partial class Ntdll
{
    private const string Library = "ntdll.dll";

    [LibraryImport(Library)]
    internal static partial int NtSuspendProcess(SafeProcessHandle process);

    [LibraryImport(Library)]
    internal static partial int NtResumeProcess(SafeProcessHandle process);
}
