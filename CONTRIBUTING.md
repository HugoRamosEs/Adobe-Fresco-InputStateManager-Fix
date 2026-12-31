# Contributing

Bug reports, test results from real devices and pull requests are welcome.

## Report a problem

Open an [issue](../../issues/new/choose) and include `%LOCALAPPDATA%\FrescoFix\FrescoFix.log` and the Event Viewer entry. Remove any personal data first.

## Set up

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Install the **Desktop development with C++** workload, needed only for `Publish.ps1`.
3. Run the tests:

   ```powershell
   dotnet test --solution Adobe.Fresco.Fix.slnx
   ```

The first run downloads about 160 MB of official SDK packages from NuGet.

## Project layout

| Path | Contents |
| --- | --- |
| `src/Adobe.Fresco.Fix/Commands` | Command-line entry points |
| `src/Adobe.Fresco.Fix/Patching` | Locates and disables the fatal checks |
| `src/Adobe.Fresco.Fix/Updates` | Looks for new versions and installs them |
| `src/Adobe.Fresco.Fix/Localization` | Messages in every language |
| `src/Adobe.Fresco.Fix/Interop` | Windows API declarations and wrappers |
| `src/Adobe.Fresco.Fix/Diagnostics` | Log and version information |
| `tests` | Automated tests and the process they patch |
| `scripts` | Publish, install and uninstall |

## Translations

All the messages are in [messages.json](src/Adobe.Fresco.Fix/Localization/messages.json). To correct a language, edit its texts. To add one, copy the `en` block and use the Windows language name, such as `sw` or `pt-PT`. Keep the words in braces, such as `{latest}`, and the name of the No button as Windows shows it.

Corrections from native speakers are very welcome.

## Send a change

1. For a large change, open an issue first so we can agree on it.
2. Fork the repository and create a branch from `develop`, such as `fix/pen-crash`.
3. Open a pull request against `develop`. The ones opened against `main` are moved to `develop` automatically.

Only the maintainer reviews and merges pull requests.

## Pull request rules

- Keep each pull request focused on one change, and add tests for new behavior.
- Run `dotnet format` before committing. Warnings are treated as errors.
- Write code, comments and documentation in English. Keep comments to one or two lines.
- Put `<summary>` tags on their own lines, and fix every SonarQube warning.
- Add changes that users notice to the next version of [CHANGELOG.md](CHANGELOG.md), in one short line each.
- Never commit Adobe or Microsoft binaries.

### Changes to the patching code

This code edits another process, so it must fail safely:

- Do not use fixed addresses.
- Do not write anything unless the surrounding code matches exactly.
- Explain in the pull request why it is safe to continue after the disabled check.

## Branches and releases

| Branch | Purpose |
| --- | --- |
| `develop` | Development and testing. Every push is built and tested. |
| `main` | Published versions only. |

To publish a version, the maintainer updates `Version` in `Directory.Build.props`, adds its section to [CHANGELOG.md](CHANGELOG.md) and merges `develop` into `main`. GitHub Actions then creates the tag and the release. Without a new version number, nothing is published.
