using System.Net;
using System.Security.Cryptography;
using Adobe.Fresco.Fix.Updates;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
public sealed class GitHubReleasesTests
{
    private const string Archive = """
        { "name": "FrescoFix-1.2.0-win-x64.zip", "browser_download_url": "https://example.com/fix.zip", "digest": "sha256:ABCD" }
        """;

    private static readonly Version s_current = new(1, 1, 0);

    [TestMethod]
    public async Task FindNewer_NewerRelease_ReturnsItsArchive()
    {
        AppUpdate? update = await FindNewerAsync("v1.2.0", $$"""{ "name": "notes.txt", "browser_download_url": "https://example.com/notes" }, {{Archive}}""");

        Assert.AreEqual(new AppUpdate(new Version(1, 2, 0), new Uri("https://example.com/fix.zip"), "ABCD"), update);
    }

    [TestMethod]
    [DataRow("v1.1.0", Archive, DisplayName = "Same version")]
    [DataRow("v1.0.9", Archive, DisplayName = "Older version")]
    [DataRow("nightly", Archive, DisplayName = "Tag without a version")]
    [DataRow("v1.2.0", "", DisplayName = "Without files")]
    [DataRow("v1.2.0", """{ "name": "FrescoFix-1.2.0-win-x64.zip", "browser_download_url": "https://example.com/fix.zip" }""", DisplayName = "Without hash")]
    public async Task FindNewer_NothingToInstall_ReturnsNull(string tag, string assets) =>
        Assert.IsNull(await FindNewerAsync(tag, assets));

    [TestMethod]
    public async Task FindNewer_NothingPublished_ReturnsNull()
    {
        using HttpClient http = CreateClient(HttpStatusCode.NotFound, []);

        Assert.IsNull(await new GitHubReleases(http).FindNewerAsync(s_current));
    }

    [TestMethod]
    public async Task FindNewer_RequestRejected_Throws()
    {
        using HttpClient http = CreateClient(HttpStatusCode.Forbidden, []);

        _ = await Assert.ThrowsExactlyAsync<HttpRequestException>(() => new GitHubReleases(http).FindNewerAsync(s_current));
    }

    [TestMethod]
    public async Task Download_ExpectedHash_ReturnsContents()
    {
        byte[] contents = [1, 2, 3];
        using HttpClient http = CreateClient(HttpStatusCode.OK, contents);
        AppUpdate update = CreateUpdate(Convert.ToHexString(SHA256.HashData(contents)).ToLowerInvariant());

        Assert.AreSequenceEqual(contents, await new GitHubReleases(http).DownloadAsync(update));
    }

    [TestMethod]
    public async Task Download_DifferentHash_Throws()
    {
        using HttpClient http = CreateClient(HttpStatusCode.OK, [1, 2, 3]);
        AppUpdate update = CreateUpdate(Convert.ToHexString(SHA256.HashData([4])));

        _ = await Assert.ThrowsExactlyAsync<InvalidDataException>(() => new GitHubReleases(http).DownloadAsync(update));
    }

    private static async Task<AppUpdate?> FindNewerAsync(string tag, string assets)
    {
        using HttpClient http = CreateClient(HttpStatusCode.OK, """{ "tag_name": "$TAG", "assets": [$ASSETS] }"""
            .Replace("$TAG", tag, StringComparison.Ordinal)
            .Replace("$ASSETS", assets, StringComparison.Ordinal)
            .Select(character => (byte)character).ToArray());
        return await new GitHubReleases(http).FindNewerAsync(s_current);
    }

    private static AppUpdate CreateUpdate(string hash) => new(new Version(1, 2, 0), new Uri("https://example.com/fix.zip"), hash);

    private static HttpClient CreateClient(HttpStatusCode status, byte[] contents) => new(new StubHandler(status, contents));

    /// <summary>
    /// Answers every request without using the network.
    /// </summary>
    private sealed class StubHandler(HttpStatusCode status, byte[] contents) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new ByteArrayContent(contents) });
    }
}
