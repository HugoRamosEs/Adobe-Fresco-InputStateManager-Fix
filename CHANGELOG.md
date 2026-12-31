# Changelog

Each version published in [Releases](../../releases) shows its section of this file.

## 1.3.0

- Updates: Fresco waits until you answer Yes or No, and a progress bar shows the download and the installation.
- Messages: they have the current Windows style and are sharp on every screen.

## 1.2.0

- Languages: messages appear in the language of Windows. There are 44 languages, and the rest use English.
- Messages: text and icons are sharp on screens with scaling.
- Compatibility: the updates are now tested in Fresco 5.7.1.

## 1.1.2

- Updates: FrescoFix finds new versions even if other people on the same internet connection use GitHub a lot.
- Messages: they show the FrescoFix icon in the title bar and the taskbar.

## 1.1.1

- Log: each line shows the version of FrescoFix that wrote it.
- Compatibility: the automatic start is now tested in Fresco 5.7.1.

## 1.1.0

- Background: nothing runs while Fresco is closed. Windows starts FrescoFix when Fresco opens, and it closes after applying the fix.
- Updates: when there is a new version, FrescoFix offers to install it and opens Fresco again.
- FrescoFix.exe: it has its own icon, and opening it by hand only shows a notice.
- Messages: they always appear on top of Fresco.
- Compatibility: the fix is now tested in Fresco 5.7.1 with a real pen and touch screen.
- From 1.0.0: run `Install.cmd` of this version once. FrescoFix will offer the next ones.

## 1.0.0

- Crash fix: prevents the `0xc0000409` error in `Microsoft.InputStateManager.dll` that closes Adobe Fresco when a pen and fingers touch the screen together.
- Background: starts when you sign in, waits for Fresco and uses about 0.3 MB of RAM.
- Safety: never modifies Adobe or Windows files, and changes nothing if it does not recognize the library.
- Status: `FrescoFix.exe --status` shows whether Fresco is protected.
- Installation: `Install.cmd` and `Uninstall.cmd`, without administrator rights.
- Compatibility: Windows 10 and 11 with the x64 version of Fresco. Tested only with simulated pen and touch input so far.
