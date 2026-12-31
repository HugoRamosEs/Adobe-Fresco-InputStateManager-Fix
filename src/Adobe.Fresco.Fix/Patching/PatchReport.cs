namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// State of the input module in one process.
/// </summary>
/// <param name="ModuleVersion">File version of the module.</param>
/// <param name="Sites">Patch sites found in the module.</param>
internal sealed record PatchReport(Version ModuleVersion, IReadOnlyList<PatchSite> Sites)
{
    /// <summary>
    /// Gets a value indicating whether every site is patched.
    /// </summary>
    internal bool IsProtected => Sites.All(site => site.IsApplied);

    /// <inheritdoc/>
    public override string ToString()
    {
        string state = IsProtected ? "PROTECTED" : "NOT PROTECTED";
        string sites = string.Join(", ", Sites.Select(site => $"{site.Kind}@0x{site.Rva:X}"));
        return $"{state} (input module {ModuleVersion}; {sites})";
    }
}
