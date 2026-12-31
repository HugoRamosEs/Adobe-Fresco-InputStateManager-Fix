namespace Adobe.Fresco.Fix.Patching;

/// <summary>
/// Location of a conditional jump that leads to a fatal check.
/// </summary>
/// <param name="Kind">Check guarded by the jump.</param>
/// <param name="Rva">Address of the jump, relative to the module base.</param>
/// <param name="IsApplied"><see langword="true"/> if the jump is already disabled.</param>
internal readonly record struct PatchSite(PatchKind Kind, int Rva, bool IsApplied);
