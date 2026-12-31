# How it works

## The crash

Fresco ships its own copy of the Windows App SDK 1.4. One of its files, `Microsoft.InputStateManager.dll`, handles pen, touch and mouse input.

Windows can discard a pointer at any time, for example when a pen gets close to the screen while fingers are touching it. If the library then calls `GetRawPointerDeviceData` for that pointer, the call fails and the library ends the process:

```text
InProcInputHandler::PopulateContactInFrame
    call  GetRawPointerDeviceData
    test  eax, eax
    je    fatal            ; ends the process with 0xC0000409
```

Event Viewer describes `0xC0000409` as a stack buffer overrun, but no buffer is overrun. Windows uses the same code when a program ends itself on purpose.

Replacing the library with a newer version does not help. The same check is still present in Windows App SDK 2.7.2.

## The fix

FrescoFix replaces up to three conditional jumps with a no-operation instruction of the same length:

| Check | Why it is safe to continue |
| --- | --- |
| `RawPointerData` | The output buffer is already zeroed. In another code path, the library logs this same failure and continues. |
| `ClientToScreen` | The offset is already zero. Windows App SDK 2.7.2 ignores this failure too. |
| `ManipulationResponse` | The next instruction removes the discarded pointer from a pending list, which is the correct action. |

Position, pressure and tilt come from a different call, so strokes are not affected.

## When it runs

1. Fresco is a packaged app. Each time that one opens, Windows writes event 201 to the `Microsoft-Windows-AppModel-Runtime/Admin` log, with the process identifier and the name of the executable.
2. `Install.ps1` creates a scheduled task for the current user that reacts to that event only when the executable is `Fresco.exe`. The task runs `FrescoFix.exe --protect <PID>`.
3. FrescoFix waits for the library to load, locates the checks, suspends Fresco for an instant, writes the change and verifies it.
4. It looks for a new version and exits.
5. The change disappears when Fresco closes, so every start is patched again.

Nothing runs while Fresco is closed. Opening `FrescoFix.exe` by hand only shows a notice.

Fresco can also open a helper process that ends at once. Task Scheduler then shows the result `0x2`, which only means that there was nothing to protect.

## Updates

1. FrescoFix opens the address of the latest release of this repository, which redirects to its version. It does not use the GitHub API, because its limit of requests is shared by everyone on the same internet connection. If the version is newer, it asks the user, and Fresco does not accept input until there is an answer. After a No, it does not ask about that version again for 7 days. After 30 minutes without an answer, the question closes and appears again the next time that Fresco opens.
2. It downloads the archive and compares its SHA-256 hash with the `.sha256` file of the same release. A progress bar shows the real progress, and the user can cancel until the installation starts.
3. It runs the new executable once with `--status`, in case antivirus or Smart App Control blocks it.
4. It replaces the installed executable. If any step fails, the current version stays in place. The new version deletes the previous one the first time that it runs.
5. It closes Fresco as its close button does, so that Fresco can save, and opens it again. The new version applies the fix.

## Safety checks

- Checks are located by imported function name and code shape, not by fixed address.
- Each jump must lead to the code that ends the process. Otherwise, nothing is written.
- The main check must match exactly once.
- The bytes are compared again just before writing.

## Validation

- Automated tests run against the official Microsoft binaries, downloaded from NuGet.
- The crash was reproduced with a WinUI 3 app that uses the same library version as Fresco 5.5.5 and 5.7.1, with simulated pen and touch input. It crashed at the same offset as Fresco (`0xa00d`) without FrescoFix, and kept running with it.
- FrescoFix 1.0.0 was tested in Fresco 5.7.1.1466 on a Windows 11 laptop with a pen and touch screen:

  | Test | Without FrescoFix | With FrescoFix |
  | --- | --- | --- |
  | Drawing with a real pen while zooming with two fingers | Closed with `0xC0000409` | Stayed open |
  | Simulated input, up to 100 strokes and 100 gestures, two sessions each | Closed in both sessions | Completed both sessions |

  A memory dump of another simulated crash placed it at `Microsoft.InputStateManager.dll+0xA00D`, the same offset.
- FrescoFix 1.1.0 was tested in Fresco 5.7.1 on the same laptop. Windows started it when Fresco opened, it applied the fix and closed. Fresco stayed open during 60 strokes and 60 touch gestures at the same time.
- The update from 1.1.0 to 1.1.2 was tested in Fresco 5.7.1 on the same laptop. So were the messages of version 1.3.0, which block Fresco until the user answers.

These tests do not measure long-term stability or pen accuracy.
