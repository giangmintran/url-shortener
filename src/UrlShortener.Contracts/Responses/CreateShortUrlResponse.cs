namespace UrlShortener.Contracts.Responses;

public sealed record CreateShortUrlResponse(string Code, string OriginalUrl, string ShortUrl, DateTimeOffset CreatedAtUtc, DateTimeOffset? ExpiresAtUtc);
