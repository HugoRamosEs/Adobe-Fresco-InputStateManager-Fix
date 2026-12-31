using System.Net;
using System.Security.Cryptography;
using System.Text;
using Adobe.Fresco.Fix.Updates;

namespace Adobe.Fresco.Fix.Test;

[TestClass]
public sealed class GitHubReleasesTests
{
    private const string Releases = "https://github.com/HugoRamosEs/Adobe-Fresco-InputStateManager-Fix/releases";

    private static readonly Version s_current = new(1, 1, 0);
    private static readonly AppUpdate s_update = new(new Version(1, 2, 0), new Uri($"{Releases}/download/v1.2.0/FrescoFix-1.2.0-win-x64.zip"));
    private static readonly byte[] s_archive = [1, 2, 3];

    [TestMethod]
    public async Task FindNewer_NewerRelease_ReturnsItsArchive() => Assert.AreEqual(s_update, await FindNewerAsync("/tag/v1.2.0"));

    [TestMethod]
    [DataRow("/tag/v1.1.0", DisplayName = "Same version")]
    [DataRow("/tag/v1.0.9", DisplayName = "Older version")]
    [DataRow("/tag/nightly", DisplayName = "Tag without a version")]
    [DataRow("", DisplayName = "Nothing published")]
    public async Task FindNewer_NothingToInstall_ReturnsNull(string latest) => Assert.IsNull(await FindNewerAsync(latest));

    [TestMethod]
    public async Task FindNewer_RequestRejected_Throws()
    {
        using HttpClient http = new(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)));

        _ = await Assert.ThrowsExactlyAsync<HttpRequestException>(() => new GitHubReleases(http).FindNewerAsync(s_current));
    }

    [TestMethod]
    public async Task Download_ExpectedHash_ReturnsContentsAndReportsProgress()
    {
        string hash = Convert.ToHexString(SHA256.HashData(s_archive)).ToLowerInvariant();
        List<int> progress = [];

        Assert.AreSequenceEqual(s_archive, await DownloadAsync($"{hash}  FrescoFix-1.2.0-win-x64.zip\r\n", progress.Add));
        Assert.AreEqual(100, progress[^1]);
    }

    [TestMethod]
    public async Task Download_Canceled_Throws() =>
        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => DownloadAsync("", _ => { }, new CancellationToken(canceled: true)));

    [TestMethod]
    [DataRow("0000  FrescoFix-1.2.0-win-x64.zip", DisplayName = "Different hash")]
    [DataRow("", DisplayName = "Empty file")]
    public async Task Download_UnexpectedHash_Throws(string published) =>
        _ = await Assert.ThrowsExactlyAsync<InvalidDataException>(() => DownloadAsync(published, _ => { }));

    private static async Task<AppUpdate?> FindNewerAsync(string latest)
    {
        // HttpClient reports the last address after following the redirections.
        using HttpClient http = new(new StubHandler(request => request.RequestUri!.AbsoluteUri == $"{Releases}/latest"
            ? new HttpResponseMessage { RequestMessage = new HttpRequestMessage(HttpMethod.Head, Releases + latest) }
            : new HttpResponseMessage(HttpStatusCode.NotFound)));
        return await new GitHubReleases(http).FindNewerAsync(s_current);
    }

    private static async Task<byte[]> DownloadAsync(string published, Action<int> report, CancellationToken cancellationToken = default)
    {
        using HttpClient http = new(new StubHandler(request => new HttpResponseMessage
        {
            Content = new ByteArrayContent(
                request.RequestUri!.AbsoluteUri == $"{s_update.Archive}.sha256" ? Encoding.ASCII.GetBytes(published) : s_archive),
        }));
        return await new GitHubReleases(http).DownloadAsync(s_update, report, cancellationToken);
    }

    /// <summary>
    /// Answers every request without using the network.
    /// </summary>
    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
