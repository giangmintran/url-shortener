namespace UrlShortener.Contracts.Requests;

public sealed record CreateShortUrlRequest(string OriginalUrl, string? CustomCode, DateTimeOffset? ExpiresAtUtc);
