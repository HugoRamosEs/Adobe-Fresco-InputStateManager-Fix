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

Some computers do not record that error. Instead, Windows shows the message *"The system detected an overrun of a stack-based buffer in this application"* and records it in **Windows Logs > System**, source `Application Popup`. That record does not name the module, so other problems can look the same.

## Install

1. Download the latest `.zip` from [Releases](../../releases/latest) and extract it.
2. Double-click `Install.cmd`. Administrator rights are not needed.
3. Open Fresco and check that `%LOCALAPPDATA%\FrescoFix\FrescoFix.log` contains `PROTECTED`.

There is no app to open: Windows runs FrescoFix when Fresco opens, and nothing runs while Fresco is closed. To remove it, double-click `Uninstall.cmd`.

## Update

When there is a new version, FrescoFix asks if you want to install it the next time that Fresco opens. If you accept, it downloads the version from this repository, checks it and restarts Fresco.

Version 1.0.0 cannot update itself: download the latest release and run `Install.cmd` once.

> [!NOTE]
> The executable is not code-signed, so SmartScreen may show a warning. Smart App Control may block it.

## How it works

Fresco includes a Microsoft library that closes the app on purpose when it asks for data about a touch that Windows has already discarded. This is [microsoft-ui-xaml#8813](https://github.com/microsoft/microsoft-ui-xaml/issues/8813), open since 2023. Newer versions of the library still contain the same check.

When Fresco opens, FrescoFix disables that check in memory, so the library carries on without the missing data. It never modifies Adobe or Windows files. If it does not recognize the library, it changes nothing and warns you.

See [How it works](docs/how-it-works.md) for the technical details.

| State | What FrescoFix does |
| --- | --- |
| Fresco is closed | Nothing. It is not running |
| Fresco opens | Applies the fix once, looks for a new version and closes |
| Fresco is open | Nothing. It is not running |

## Limitations

- Windows 10 and 11, x64 version of Fresco only.
- Tested in Fresco 5.7.1 on one Windows 11 laptop with a pen and touch screen. If you try it on another device, please [share the result](../../issues).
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
