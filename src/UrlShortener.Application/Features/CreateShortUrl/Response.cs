namespace UrlShortener.Application.Features.CreateShortUrl
{
    public sealed record Response(string Code, string OriginalUrl, string ShortUrl, DateTimeOffset CreatedAtUtc, DateTimeOffset? ExpiresAtUtc);
}
