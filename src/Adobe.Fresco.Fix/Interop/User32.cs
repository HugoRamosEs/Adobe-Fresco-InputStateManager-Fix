using System.Runtime.InteropServices;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions and constants imported from user32.dll.
/// </summary>
internal static partial class User32
{
    /// <summary>
    /// IDOK: the user chose OK.
    /// </summary>
    internal const int ButtonOk = 1;

    /// <summary>
    /// IDCANCEL: the user chose Cancel.
    /// </summary>
    internal const int ButtonCancel = 2;

    /// <summary>
    /// IDYES: the user chose Yes.
    /// </summary>
    internal const int ButtonYes = 6;

    /// <summary>
    /// IDNO: the user chose No.
    /// </summary>
    internal const int ButtonNo = 7;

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
    /// HWND_TOPMOST: place the window on top of the rest.
    /// </summary>
    internal const nint TopMost = -1;

    /// <summary>
    /// SWP_NOSIZE | SWP_NOMOVE: change only the order of the window.
    /// </summary>
    internal const uint KeepSizeAndPosition = 0x0001 | 0x0002;

    /// <summary>
    /// SC_CLOSE: close button of the title bar.
    /// </summary>
    internal const uint CloseCommand = 0xF060;

    /// <summary>
    /// MF_GRAYED: disable an item of a menu.
    /// </summary>
    internal const uint MenuItemDisabled = 0x0001;

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    internal static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);

    [LibraryImport("user32.dll")]
    internal static partial int GetSystemMetrics(int metric);

    [LibraryImport("user32.dll", EntryPoint = "LoadImageW")]
    internal static partial nint LoadImage(nint module, nint name, uint type, int width, int height, uint options);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool IsWindowVisible(nint window);

    [LibraryImport("user32.dll")]
    internal static partial nint GetSystemMenu(nint window, [MarshalAs(UnmanagedType.Bool)] bool revert);

    [LibraryImport("user32.dll")]
    internal static partial int EnableMenuItem(nint menu, uint item, uint state);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetWindowPos(nint window, nint insertAfter, int x, int y, int width, int height, uint options);
}
