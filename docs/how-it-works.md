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

1. FrescoFix starts at sign-in and asks Windows to notify it when the foreground window changes. It does not poll.
2. When the new window belongs to `Fresco.exe`, it starts a second, short-lived process: `FrescoFix.exe --protect <PID>`.
3. The second process waits for the library to load, locates the checks, suspends Fresco for an instant, writes the change and verifies it. Then it exits.
4. The change disappears when Fresco closes, so every start is patched again.

The resident process never loads the library image and returns its unused memory to Windows before it sleeps. Task Manager shows about 0.3 MB.

## Safety checks

- Checks are located by imported function name and code shape, not by fixed address.
- Each jump must lead to the code that ends the process. Otherwise, nothing is written.
- The main check must match exactly once.
- The bytes are compared again just before writing.

## Validation

- Automated tests run against the official Microsoft binaries, downloaded from NuGet.
- The crash was reproduced with a WinUI 3 app that uses the same library version as Fresco 5.5.5, with simulated pen and touch input. It crashed at the same offset as Fresco (`0xa00d`) without FrescoFix, and kept running with it.
