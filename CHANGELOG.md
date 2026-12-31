# Changelog

Each version published in [Releases](../../releases) shows its section of this file.

## 1.0.0

- Crash fix: prevents the `0xc0000409` error in `Microsoft.InputStateManager.dll` that closes Adobe Fresco when a pen and fingers touch the screen together.
- Background: starts when you sign in, waits for Fresco and uses about 0.3 MB of RAM.
- Safety: never modifies Adobe or Windows files, and changes nothing if it does not recognize the library.
- Status: `FrescoFix.exe --status` shows whether Fresco is protected.
- Installation: `Install.cmd` and `Uninstall.cmd`, without administrator rights.
- Compatibility: Windows 10 and 11 with the x64 version of Fresco. Tested only with simulated pen and touch input so far.
