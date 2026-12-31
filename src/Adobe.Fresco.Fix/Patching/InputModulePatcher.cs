using System.ComponentModel;
using Adobe.Fresco.Fix.Interop;

namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// Disables the fatal checks of the input module inside a running process. Files are never modified.
/// </summary>
internal static class InputModulePatcher
{
    /// <summary>
    /// Windows App SDK module that contains the fatal checks.
    /// </summary>
    internal const string ModuleName = "Microsoft.InputStateManager.dll";

    /// <summary>
    /// Reports the state of a process without modifying it.
    /// </summary>
    /// <param name="processId">Identifier of the process to inspect.</param>
    /// <returns>The report, or <see langword="null"/> if the input module is not loaded.</returns>
    internal static PatchReport? Inspect(int processId) => Run(processId, apply: false);

    /// <summary>
    /// Patches a process. Calling it again has no effect.
    /// </summary>
    /// <param name="processId">Identifier of the process to patch.</param>
    /// <returns>The report, or <see langword="null"/> if the input module is not loaded yet.</returns>
    internal static PatchReport? Apply(int processId) => Run(processId, apply: true);

    /// <summary>
    /// Tells expected runtime failures, such as denied access, from programming errors.
    /// </summary>
    /// <param name="exception">Exception thrown by this class.</param>
    /// <returns><see langword="true"/> if the caller should report it and continue.</returns>
    internal static bool IsExpectedFailure(Exception exception) =>
        exception is Win32Exception or InvalidOperationException or UnsupportedModuleException;

    private static PatchReport? Run(int processId, bool apply)
    {
        using ProcessMemory memory = ProcessMemory.Open(processId);
        if (memory.FindModule(ModuleName) is not { } module)
        {
            return null;
        }

        byte[] image = memory.Read(module.BaseAddress, module.Size);
        PatchReport report = PatchLocator.Locate(image);
        if (!apply || report.IsProtected)
        {
            return report;
        }

        // Suspending guarantees that no thread runs a half-written instruction.
        memory.RunSuspended(() => Disable(memory, module.BaseAddress, image, report.Sites));
        return PatchLocator.Locate(memory.Read(module.BaseAddress, module.Size));
    }

    private static void Disable(ProcessMemory memory, nint baseAddress, byte[] image, IReadOnlyList<PatchSite> sites)
    {
        int length = PatchLocator.DisabledJump.Length;
        foreach (int rva in sites.Where(site => !site.IsApplied).Select(site => site.Rva))
        {
            nint address = baseAddress + rva;
            if (!memory.Read(address, length).AsSpan().SequenceEqual(image.AsSpan(rva, length)))
            {
                throw new InvalidOperationException("The input module changed while it was being analyzed.");
            }

            memory.WriteCode(address, PatchLocator.DisabledJump);
        }
    }
}
