using System.Security.Cryptography;

namespace Adobe.Fresco.Fix.Updates;

/// <summary>
/// Reads the releases published in the GitHub repository. It does not use the GitHub API, because its limit of
/// requests is shared by everyone on the same internet connection.
/// </summary>
/// <param name="http">Client used for the requests. It must follow redirections.</param>
internal sealed class GitHubReleases(HttpClient http)
{
    private const int BufferSize = 64 * 1024;
    private const string Releases = "https://github.com/HugoRamosEs/Adobe-Fresco-InputStateManager-Fix/releases";

    /// <summary>
    /// Looks for a version newer than the current one.
    /// </summary>
    /// <param name="current">Version of the running executable.</param>
    /// <returns>The update, or <see langword="null"/> if there is none.</returns>
    internal async Task<AppUpdate?> FindNewerAsync(Version current)
    {
        // This address ignores previews and redirects to the page of the latest release, such as "/releases/tag/v1.1.2".
        using HttpRequestMessage request = new(HttpMethod.Head, $"{Releases}/latest");
        using HttpResponseMessage response = await http.SendAsync(request);
        string? tag = response.EnsureSuccessStatusCode().RequestMessage?.RequestUri?.Segments[^1];
        return Version.TryParse(tag?.TrimStart('v'), out Version? version) && version > current
            ? new AppUpdate(version, new Uri($"{Releases}/download/{tag}/FrescoFix-{version}-win-x64.zip"))
            : null;
    }

    /// <summary>
    /// Downloads the archive and checks it with the hash published next to it.
    /// </summary>
    /// <param name="update">Update to download.</param>
    /// <param name="report">Receives the downloaded percentage, from 0 to 100.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The contents of the archive.</returns>
    /// <exception cref="InvalidDataException">The hash does not match.</exception>
    internal async Task<byte[]> DownloadAsync(AppUpdate update, Action<int> report, CancellationToken cancellationToken)
    {
        // The file contains the hash, two spaces and the name of the archive.
        string published = await http.GetStringAsync(new Uri($"{update.Archive}.sha256"), cancellationToken);
        byte[] archive = await DownloadAsync(update.Archive, report, cancellationToken);
        return Convert.ToHexString(SHA256.HashData(archive)).Equals(published.Split(' ')[0], StringComparison.OrdinalIgnoreCase)
            ? archive
            : throw new InvalidDataException("The downloaded file does not match the published one.");
    }

    private async Task<byte[]> DownloadAsync(Uri address, Action<int> report, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await http.GetAsync(address, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        long? length = response.EnsureSuccessStatusCode().Content.Headers.ContentLength;
        await using Stream content = await response.Content.ReadAsStreamAsync(cancellationToken);
        using MemoryStream archive = new();
        byte[] buffer = new byte[BufferSize];
        int read;
        while ((read = await content.ReadAsync(buffer, cancellationToken)) > 0)
        {
            await archive.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
            if (length > 0)
            {
                report((int)(archive.Length * 100 / length.Value));
            }
        }

        return archive.ToArray();
    }
}
