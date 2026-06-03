using UrlShortener.Application.Features.GetOriginalUrl;
using UrlShortener.Contracts.Responses;

namespace UrlShortener.Api.Endpoints;

public static class RedirectShortUrl
{
    public static IEndpointRouteBuilder MapRedirectShortUrlEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{code:regex(^[a-zA-Z0-9_-]+$)}", RedirectAsync)
            .WithName("RedirectShortUrl")
            .WithSummary("Redirect short URL to original URL")
            .WithOpenApi();

        app.MapGet("/api/urls/{code:regex(^[a-zA-Z0-9_-]+$)}", ResolveAsync)
            .WithName("ResolveShortUrl")
            .WithSummary("Resolve short URL without redirect")
            .WithOpenApi();

        return app;
    }

    private static async Task<IResult> RedirectAsync(string code, Handler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new Query(code), cancellationToken);

        return result.Found
            ? Results.Redirect(result.OriginalUrl!, permanent: false)
            : Results.NotFound(new { message = "Short URL not found or expired." });
    }

    private static async Task<IResult> ResolveAsync(string code, Handler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new Query(code), cancellationToken);

        return result.Found
            ? Results.Ok(new ResolveShortUrlResponse(code, result.OriginalUrl!))
            : Results.NotFound(new { message = "Short URL not found or expired." });
    }
}
