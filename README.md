# FrescoFix

[![CI](../../actions/workflows/ci.yml/badge.svg?branch=develop)](../../actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

Stops Adobe Fresco from crashing on Windows when a pen and fingers touch the screen together.

## Is this your crash?

Open **Event Viewer > Windows Logs > Application** and look for an error with these values:

| Field | Value |
| --- | --- |
| Faulting application | `Fresco.exe` |
| Faulting module | `Microsoft.InputStateManager.dll` |
| Exception code | `0xc0000409` |

If the faulting module is different, this tool does not fix your problem.

## Install

1. Download the latest `.zip` from [Releases](../../releases/latest) and extract it.
2. Double-click `Install.cmd`. Administrator rights are not needed.
3. Open Fresco and check that `%LOCALAPPDATA%\FrescoFix\FrescoFix.log` contains `PROTECTED`.

FrescoFix starts when you sign in. To remove it, double-click `Uninstall.cmd`.

> [!NOTE]
> The executable is not code-signed, so SmartScreen may show a warning. Smart App Control may block it.

## How it works

Fresco includes a Microsoft library that closes the app on purpose when it asks for data about a touch that Windows has already discarded. This is [microsoft-ui-xaml#8813](https://github.com/microsoft/microsoft-ui-xaml/issues/8813), open since 2023. Newer versions of the library still contain the same check.

FrescoFix waits for Fresco to open and disables that check in memory, so the library carries on without the missing data. It never modifies Adobe or Windows files. If it does not recognize the library, it changes nothing and warns you.

See [How it works](docs/how-it-works.md) for the technical details.

| State | What FrescoFix does | Typical cost |
| --- | --- | --- |
| Fresco is closed | Sleeps until a window comes to the foreground | No measurable CPU, about 0.3 MB of RAM |
| Fresco opens | Starts a second process that patches it once and exits | A fraction of a second |
| Fresco is open | Sleeps again | No measurable CPU, about 0.3 MB of RAM |

## Limitations

- Windows 10 and 11, x64 version of Fresco only.
- Tested with simulated pen and touch input on the same library version that Fresco 5.5.5 uses. If you try it on a real device, please [share the result](../../issues).
- Do not run Fresco as administrator: FrescoFix could not access it.

## Build

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and the **Desktop development with C++** workload.

```powershell
dotnet test --solution Adobe.Fresco.Fix.slnx
.\scripts\Publish.ps1
.\scripts\Install.ps1
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Pull requests go to `develop`. To report a vulnerability, see [SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE). This is an unofficial project, not affiliated with or endorsed by Adobe or Microsoft. Adobe and Fresco are trademarks of Adobe Inc.
