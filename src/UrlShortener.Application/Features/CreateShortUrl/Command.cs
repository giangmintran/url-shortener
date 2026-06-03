namespace UrlShortener.Application.Features.CreateShortUrl
{
    public sealed record Command(string OriginalUrl, string? CustomCode, DateTimeOffset? ExpiresAtUtc);
}
