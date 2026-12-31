namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Published version that is newer than the running one.
/// </summary>
/// <param name="Version">Version number.</param>
/// <param name="Archive">Address of the release archive.</param>
/// <param name="Sha256">Expected hash of the archive, in hexadecimal.</param>
internal sealed record AppUpdate(Version Version, Uri Archive, string Sha256);
