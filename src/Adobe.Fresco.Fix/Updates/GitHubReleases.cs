using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Reads the releases published in the GitHub repository.
/// </summary>
/// <param name="http">Client used for the requests.</param>
internal sealed partial class GitHubReleases(HttpClient http)
{
    private const string ArchiveSuffix = "-win-x64.zip";
    private const string HashPrefix = "sha256:";

    // This address ignores drafts and previews.
    private static readonly Uri s_latest =
        new("https://api.github.com/repos/HugoRamosEs/Adobe-Fresco-InputStateManager-Fix/releases/latest");

    /// <summary>
    /// Looks for a version newer than the current one.
    /// </summary>
    /// <param name="current">Version of the running executable.</param>
    /// <returns>The update, or <see langword="null"/> if there is none.</returns>
    internal async Task<AppUpdate?> FindNewerAsync(Version current)
    {
        // GitHub rejects requests without a user agent.
        using HttpRequestMessage request = new(HttpMethod.Get, s_latest);
        request.Headers.UserAgent.ParseAdd("FrescoFix");
        using HttpResponseMessage response = await http.SendAsync(request);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        _ = response.EnsureSuccessStatusCode();
        await using Stream content = await response.Content.ReadAsStreamAsync();
        Release? release = await JsonSerializer.DeserializeAsync(content, ReleaseContext.Default.Release);
        Asset? archive = release?.Assets.FirstOrDefault(asset => asset.Name.EndsWith(ArchiveSuffix, StringComparison.Ordinal));
        return Version.TryParse(release?.TagName.TrimStart('v'), out Version? version)
            && version > current
            && archive?.Digest?.StartsWith(HashPrefix, StringComparison.Ordinal) == true
                ? new AppUpdate(version, archive.Address, archive.Digest[HashPrefix.Length..])
                : null;
    }

    /// <summary>
    /// Downloads the archive and checks that it is the published one.
    /// </summary>
    /// <param name="update">Update to download.</param>
    /// <returns>The contents of the archive.</returns>
    /// <exception cref="InvalidDataException">The hash does not match.</exception>
    internal async Task<byte[]> DownloadAsync(AppUpdate update)
    {
        byte[] archive = await http.GetByteArrayAsync(update.Archive);
        return Convert.ToHexString(SHA256.HashData(archive)).Equals(update.Sha256, StringComparison.OrdinalIgnoreCase)
            ? archive
            : throw new InvalidDataException("The downloaded file does not match the published one.");
    }

    /// <summary>
    /// Release published on GitHub.
    /// </summary>
    /// <param name="TagName">Name of the tag, such as "v1.1.0".</param>
    /// <param name="Assets">Published files.</param>
    internal sealed record Release(
        [property: JsonPropertyName("tag_name")] string TagName,
        [property: JsonPropertyName("assets")] IReadOnlyList<Asset> Assets);

    /// <summary>
    /// File of a release.
    /// </summary>
    /// <param name="Name">Name of the file.</param>
    /// <param name="Address">Address of the file.</param>
    /// <param name="Digest">Hash calculated by GitHub, such as "sha256:…".</param>
    internal sealed record Asset(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("browser_download_url")] Uri Address,
        [property: JsonPropertyName("digest")] string? Digest);

    [JsonSerializable(typeof(Release))]
    private sealed partial class ReleaseContext : JsonSerializerContext;
}
