using System.Runtime.InteropServices;

namespace Adobe.Fresco.Fix.Interop;

/// <summary>
/// Functions, constants and structures imported from comctl32.dll.
/// </summary>
internal static partial class Comctl32
{
    /// <summary>
    /// TDCBF_OK_BUTTON: show the OK button.
    /// </summary>
    internal const uint ButtonOk = 0x1;

    /// <summary>
    /// TDCBF_YES_BUTTON | TDCBF_NO_BUTTON: show the Yes and No buttons.
    /// </summary>
    internal const uint ButtonsYesNo = 0x2 | 0x4;

    /// <summary>
    /// TDCBF_CANCEL_BUTTON: show the Cancel button.
    /// </summary>
    internal const uint ButtonCancel = 0x8;

    /// <summary>
    /// TDF_ALLOW_DIALOG_CANCELLATION: show the close button and, with it, the icon of the title bar.
    /// </summary>
    internal const uint FlagCloseButton = 0x0008;

    /// <summary>
    /// TDF_SHOW_PROGRESS_BAR: show a progress bar.
    /// </summary>
    internal const uint FlagProgressBar = 0x0200;

    /// <summary>
    /// TDF_CALLBACK_TIMER: call the callback about every 200 milliseconds.
    /// </summary>
    internal const uint FlagTimer = 0x0800;

    /// <summary>
    /// TDF_POSITION_RELATIVE_TO_WINDOW: center the dialog on its owner.
    /// </summary>
    internal const uint FlagCenterOnOwner = 0x1000;

    /// <summary>
    /// TDF_RTL_LAYOUT: show the dialog from right to left.
    /// </summary>
    internal const uint FlagRightToLeft = 0x2000;

    /// <summary>
    /// TD_WARNING_ICON: warning icon.
    /// </summary>
    internal const nint IconWarning = 0xFFFF;

    /// <summary>
    /// TD_INFORMATION_ICON: information icon.
    /// </summary>
    internal const nint IconInformation = 0xFFFD;

    /// <summary>
    /// TDN_CREATED: the dialog exists, but it is not visible yet.
    /// </summary>
    internal const uint NotificationCreated = 0;

    /// <summary>
    /// TDN_BUTTON_CLICKED: the user chose a button.
    /// </summary>
    internal const uint NotificationButtonClicked = 2;

    /// <summary>
    /// TDN_TIMER: the timer elapsed. It includes the milliseconds since the dialog opened.
    /// </summary>
    internal const uint NotificationTimer = 4;

    /// <summary>
    /// TDM_CLICK_BUTTON: choose a button, as if the user did it.
    /// </summary>
    internal const uint MessageClickButton = 0x0466;

    /// <summary>
    /// TDM_SET_PROGRESS_BAR_POS: move the progress bar, from 0 to 100.
    /// </summary>
    internal const uint MessageSetProgress = 0x046A;

    /// <summary>
    /// TDM_ENABLE_BUTTON: enable or disable a button.
    /// </summary>
    internal const uint MessageEnableButton = 0x046F;

    /// <summary>
    /// PFTASKDIALOGCALLBACK: function that receives the events of the dialog.
    /// </summary>
    internal delegate int DialogCallback(nint window, uint notification, nint wParam, nint lParam, nint data);

    [LibraryImport("comctl32.dll")]
    internal static partial int TaskDialogIndirect(in TaskDialogConfig config, out int button, nint radioButton, nint verification);

    /// <summary>
    /// Win32 TASKDIALOGCONFIG structure.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct TaskDialogConfig
    {
        public int Size;
        public nint Owner;
        public nint Module;
        public uint Flags;
        public uint CommonButtons;
        public nint Title;
        public nint MainIcon;
        public nint Heading;
        public nint Content;
        public uint ButtonCount;
        public nint Buttons;
        public int DefaultButton;
        public uint RadioButtonCount;
        public nint RadioButtons;
        public int DefaultRadioButton;
        public nint VerificationText;
        public nint ExpandedInformation;
        public nint ExpandedControlText;
        public nint CollapsedControlText;
        public nint FooterIcon;
        public nint Footer;
        public nint Callback;
        public nint CallbackData;
        public uint Width;
    }
}
