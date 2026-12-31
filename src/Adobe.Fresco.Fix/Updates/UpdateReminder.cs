namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Remembers the version that the user declined, so that Fresco does not ask every time it opens.
/// </summary>
/// <param name="path">File that stores the declined version.</param>
internal sealed class UpdateReminder(string path)
{
    /// <summary>
    /// Days without asking again about the same version.
    /// </summary>
    internal const int Days = 7;

    /// <summary>
    /// Tells whether the user declined this version recently.
    /// </summary>
    /// <param name="version">Version to offer.</param>
    /// <param name="now">Current time, in UTC.</param>
    /// <returns><see langword="true"/> if it must not be offered yet.</returns>
    internal bool IsSnoozed(Version version, DateTime now) =>
        File.Exists(path)
        && File.ReadAllText(path).Trim() == version.ToString()
        && now < File.GetLastWriteTimeUtc(path).AddDays(Days);

    /// <summary>
    /// Records that the user declined a version.
    /// </summary>
    /// <param name="version">Declined version.</param>
    internal void Snooze(Version version) => File.WriteAllText(path, version.ToString());
}
