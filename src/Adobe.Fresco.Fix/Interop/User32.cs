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
    /// IDYES: the user chose Yes.
    /// </summary>
    internal const int MessageBoxResultYes = 6;

    [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial int MessageBox(nint owner, string text, string caption, uint type);
}
