namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// Finds the jumps to disable by API name and code shape, never by fixed offsets.
/// </summary>
internal static class PatchLocator
{
    private const int CallLength = 6;
    private const int JumpLength = 6;
    private const int MaxDistanceFromCallToTest = 24;
    private const int MaxSourceLine = 0x2000;

    /// <summary>
    /// Gets the six-byte NOP that replaces each jump.
    /// </summary>
    internal static ReadOnlySpan<byte> DisabledJump => [0x66, 0x0F, 0x1F, 0x44, 0x00, 0x00];

    // call qword ptr [rip+disp32]
    private static ReadOnlySpan<byte> IndirectCall => [0xFF, 0x15];

    // test eax, eax
    private static ReadOnlySpan<byte> TestResult => [0x85, 0xC0];

    // je rel32
    private static ReadOnlySpan<byte> JumpIfZero => [0x0F, 0x84];

    // lea r8, [rip+disp32]
    private static ReadOnlySpan<byte> LoadSourceFile => [0x4C, 0x8D, 0x05];

    // cmp esi, 2
    private static ReadOnlySpan<byte> CompareDecision => [0x83, 0xFE, 0x02];

    // lea rdx, [rbp-80h] / mov rcx, rdi / call rel32
    private static ReadOnlySpan<byte> ErasePointer => [0x48, 0x8D, 0x55, 0x80, 0x48, 0x8B, 0xCF, 0xE8];

    /// <summary>
    /// Locates every patch site in the input module.
    /// </summary>
    /// <param name="moduleBytes">Module image copied from memory.</param>
    /// <returns>The module version and its sites. <see cref="PatchKind.RawPointerData"/> is always included.</returns>
    /// <exception cref="UnsupportedModuleException">The module does not have the expected code.</exception>
    internal static PatchReport Locate(byte[] moduleBytes)
    {
        try
        {
            LoadedImage image = new(moduleBytes);
            return new PatchReport(image.GetFileVersion(), FindSites(image));
        }
        catch (Exception exception) when (exception is BadImageFormatException or ArgumentOutOfRangeException)
        {
            throw new UnsupportedModuleException("The input module could not be parsed.", exception);
        }
    }

    private static List<PatchSite> FindSites(LoadedImage image)
    {
        List<PatchSite> rawPointerData = FindChecksAfterCall(image, PatchKind.RawPointerData, "GetRawPointerDeviceData", image.CodeRanges);
        if (rawPointerData.Count != 1)
        {
            throw new UnsupportedModuleException(
                $"Unknown input module: expected 1 raw pointer data check, found {rawPointerData.Count}.");
        }

        // The remaining checks only exist in some versions, so an absent or ambiguous match is skipped.
        List<PatchSite> sites = [.. rawPointerData];
        if (image.FindFunction(rawPointerData[0].Rva) is { } function)
        {
            AddIfUnique(sites, FindChecksAfterCall(image, PatchKind.ClientToScreen, "ClientToScreen", [function]));
        }

        AddIfUnique(sites, FindManipulationChecks(image));
        return sites;
    }

    private static void AddIfUnique(List<PatchSite> sites, List<PatchSite> candidates)
    {
        if (candidates.Count == 1)
        {
            sites.Add(candidates[0]);
        }
    }

    /// <summary>
    /// Finds <c>call [function]; test eax, eax; je fatal</c> sequences.
    /// </summary>
    /// <param name="image">Module to search.</param>
    /// <param name="kind">Kind assigned to the matches.</param>
    /// <param name="functionName">Imported function being called.</param>
    /// <param name="ranges">Code ranges to search.</param>
    /// <returns>Every matching site.</returns>
    private static List<PatchSite> FindChecksAfterCall(
        LoadedImage image, PatchKind kind, string functionName, IReadOnlyList<Range> ranges)
    {
        List<PatchSite> sites = [];
        if (image.FindImportSlot(functionName) is not { } slot)
        {
            return sites;
        }

        foreach (int call in FindAll(image, IndirectCall, ranges))
        {
            int next = call + CallLength;
            if (next + MaxDistanceFromCallToTest > image.Bytes.Length || next + image.ReadInt32(call + IndirectCall.Length) != slot)
            {
                continue;
            }

            int test = image.Bytes.Slice(next, MaxDistanceFromCallToTest).IndexOf(TestResult);
            if (test >= 0 && TryCreateSite(image, kind, next + test + TestResult.Length) is { } site)
            {
                sites.Add(site);
            }
        }

        return sites;
    }

    /// <summary>
    /// Finds <c>cmp esi, 2; je fatal</c> followed by the removal of the pointer from the pending set.
    /// </summary>
    /// <param name="image">Module to search.</param>
    /// <returns>Every matching site.</returns>
    private static List<PatchSite> FindManipulationChecks(LoadedImage image)
    {
        List<PatchSite> sites = [];
        foreach (int compare in FindAll(image, CompareDecision, image.CodeRanges))
        {
            int jump = compare + CompareDecision.Length;
            if (image.Matches(jump + JumpLength, ErasePointer)
                && TryCreateSite(image, PatchKind.ManipulationResponse, jump) is { } site)
            {
                sites.Add(site);
            }
        }

        return sites;
    }

    private static PatchSite? TryCreateSite(LoadedImage image, PatchKind kind, int jump)
    {
        if (image.Matches(jump, DisabledJump))
        {
            return new PatchSite(kind, jump, IsApplied: true);
        }

        return image.Matches(jump, JumpIfZero) && IsFatalStub(image, jump + JumpLength + image.ReadInt32(jump + JumpIfZero.Length))
            ? new PatchSite(kind, jump, IsApplied: false)
            : null;
    }

    /// <summary>
    /// Recognizes <c>lea r8, file; mov edx, line; call FailFast</c>, the stub that ends the process.
    /// </summary>
    /// <param name="image">Module to search.</param>
    /// <param name="rva">Jump target.</param>
    /// <returns><see langword="true"/> if the target is a fail-fast stub.</returns>
    private static bool IsFatalStub(LoadedImage image, int rva) =>
        image.Matches(rva, LoadSourceFile)
        && image.Matches(rva + 7, [0xBA])
        && image.ReadInt32(rva + 8) is > 0 and < MaxSourceLine
        && image.Matches(rva + 12, [0xE8]);

    private static List<int> FindAll(LoadedImage image, ReadOnlySpan<byte> pattern, IReadOnlyList<Range> ranges)
    {
        List<int> matches = [];
        foreach (Range range in ranges)
        {
            ReadOnlySpan<byte> code = image.Bytes[range];
            int start = range.Start.Value;
            for (int offset = 0, found; (found = code[offset..].IndexOf(pattern)) >= 0; offset += found + 1)
            {
                matches.Add(start + offset + found);
            }
        }

        return matches;
    }
}
