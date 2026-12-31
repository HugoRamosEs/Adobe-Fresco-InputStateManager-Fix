using System.Runtime.InteropServices;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions, types and constants imported from user32.dll.
/// </summary>
internal static partial class User32
{
    /// <summary>
    /// EVENT_SYSTEM_FOREGROUND: the foreground window changed.
    /// </summary>
    internal const uint EventSystemForeground = 0x0003;

    /// <summary>
    /// WINEVENT_OUTOFCONTEXT: deliver events to this process instead of injecting a DLL.
    /// </summary>
    internal const uint WinEventOutOfContext = 0x0000;

    /// <summary>
    /// WINEVENT_SKIPOWNPROCESS: ignore events raised by this process.
    /// </summary>
    internal const uint WinEventSkipOwnProcess = 0x0002;

    /// <summary>
    /// MB_ICONWARNING | MB_SETFOREGROUND.
    /// </summary>
    internal const uint MessageBoxWarning = 0x0001_0030;

    private const string Library = "user32.dll";

    /// <summary>
    /// Receives events registered with <see cref="SetWinEventHook"/>.
    /// </summary>
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    internal delegate void WinEventCallback(
        nint hook, uint eventType, nint window, int objectId, int childId, uint threadId, uint timestamp);

    [LibraryImport(Library)]
    internal static partial nint SetWinEventHook(
        uint eventMin, uint eventMax, nint module, WinEventCallback callback, uint processId, uint threadId, uint flags);

    [LibraryImport(Library)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool UnhookWinEvent(nint hook);

    [LibraryImport(Library)]
    internal static partial uint GetWindowThreadProcessId(nint window, out int processId);

    [LibraryImport(Library, EntryPoint = "GetMessageW", SetLastError = true)]
    internal static partial int GetMessage(out Message message, nint window, uint filterMin, uint filterMax);

    [LibraryImport(Library, EntryPoint = "DispatchMessageW")]
    internal static partial nint DispatchMessage(in Message message);

    [LibraryImport(Library, EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial int MessageBox(nint owner, string text, string caption, uint type);

    /// <summary>
    /// Win32 MSG structure.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Message
    {
        public nint Window;
        public uint Id;
        public nuint WParam;
        public nint LParam;
        public uint Time;
        public int PointX;
        public int PointY;
        public uint Private;
    }
}
