using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AboutThisHack.Windows;

public sealed record UpdateResult(string? Latest, string? Error)
{
    public bool NeedsUpdate => Latest is not null;
}

/// <summary>GitHub releases check, kept from the original UpdateController but without DMG handling.</summary>
public static class UpdateController
{
    public const string ReleasesUrl = "https://github.com/0xCUB3/About-This-Hack/releases";
    private const string ApiUrl = "https://api.github.com/repos/0xCUB3/About-This-Hack/releases/latest";

    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("About-This-Hack", "1.0"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return client;
    }

    public static async Task<UpdateResult> CheckAsync(Version current)
    {
        try
        {
            var json = await Client.GetStringAsync(ApiUrl);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("tag_name", out var tag)) return new(null, Loc.UpdateError);
            var raw = tag.GetString()?.Trim().TrimStart('v', 'V') ?? "";
            if (!Version.TryParse(raw.Split('-')[0], out var latest)) return new(null, Loc.UpdateError);
            return latest > current ? new(latest.ToString(), null) : new(null, null);
        }
        catch (Exception ex)
        {
            ATHLog.Warning($"Update check failed: {ex.Message}", "System");
            return new(null, Loc.UpdateError);
        }
    }
}
