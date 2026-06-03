namespace UrlShortener.Contracts.Responses;

public sealed record ResolveShortUrlResponse(string Code, string OriginalUrl);
