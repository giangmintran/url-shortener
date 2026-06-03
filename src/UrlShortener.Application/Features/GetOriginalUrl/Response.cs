namespace UrlShortener.Application.Features.GetOriginalUrl
{
    public sealed record Response(string? OriginalUrl, bool Found);
}
