using System.Runtime.InteropServices;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions and constants imported from user32.dll.
/// </summary>
internal static partial class User32
{
    /// <summary>
    /// MB_YESNO: show the Yes and No buttons.
    /// </summary>
    internal const uint MessageBoxYesNo = 0x0000_0004;

    /// <summary>
    /// MB_ICONWARNING: show the warning icon.
    /// </summary>
    internal const uint MessageBoxWarning = 0x0000_0030;

    /// <summary>
    /// MB_ICONINFORMATION: show the information icon.
    /// </summary>
    internal const uint MessageBoxInformation = 0x0000_0040;

    /// <summary>
    /// MB_SETFOREGROUND | MB_SYSTEMMODAL. MB_TOPMOST is ignored while another application is opening.
    /// </summary>
    internal const uint MessageBoxOnTop = 0x0001_1000;

    /// <summary>
    /// MB_RTLREADING: show the message from right to left.
    /// </summary>
    internal const uint MessageBoxRightToLeft = 0x0010_0000;

    /// <summary>
    /// IDYES: the user chose Yes.
    /// </summary>
    internal const int MessageBoxResultYes = 6;

    /// <summary>
    /// WH_CBT: hook called when the windows of a thread are created, activated or closed.
    /// </summary>
    internal const int HookTypeCbt = 5;

    /// <summary>
    /// HCBT_ACTIVATE: a window is about to be activated.
    /// </summary>
    internal const int HookWindowActivated = 5;

    /// <summary>
    /// WM_SETICON: change the icon of a window.
    /// </summary>
    internal const uint SetIconMessage = 0x0080;

    /// <summary>
    /// ICON_SMALL: icon of the title bar.
    /// </summary>
    internal const nint SmallIconType = 0;

    /// <summary>
    /// ICON_BIG: icon of the taskbar and Alt+Tab.
    /// </summary>
    internal const nint LargeIconType = 1;

    /// <summary>
    /// SM_CXSMICON: size of the small icons.
    /// </summary>
    internal const int SmallIconSize = 49;

    /// <summary>
    /// SM_CXICON: size of the large icons.
    /// </summary>
    internal const int LargeIconSize = 11;

    /// <summary>
    /// IMAGE_ICON: the image to load is an icon.
    /// </summary>
    internal const uint ImageTypeIcon = 1;

    /// <summary>
    /// Resource id that the compiler gives to the icon of the executable.
    /// </summary>
    internal const nint ApplicationIcon = 32512;

    /// <summary>
    /// HOOKPROC: function that Windows calls before each event of the hook.
    /// </summary>
    internal delegate nint HookCallback(int code, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial int MessageBox(nint owner, string text, string caption, uint type);

    [LibraryImport("user32.dll", EntryPoint = "SetWindowsHookExW")]
    internal static partial nint SetWindowsHookEx(int type, HookCallback callback, nint module, uint threadId);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool UnhookWindowsHookEx(nint hook);

    [LibraryImport("user32.dll")]
    internal static partial nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    internal static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    internal static partial int GetSystemMetrics(int metric);

    [LibraryImport("user32.dll", EntryPoint = "LoadImageW")]
    internal static partial nint LoadImage(nint module, nint name, uint type, int width, int height, uint options);
}
