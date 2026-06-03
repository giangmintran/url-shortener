using UrlShortener.Application.Features.CreateShortUrl;
using UrlShortener.Contracts.Requests;
using UrlShortener.Contracts.Responses;

namespace UrlShortener.Api.Endpoints;

public static class CreateShortUrl
{
    public static RouteGroupBuilder MapCreateShortUrlEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", CreateAsync)
            .WithName("CreateShortUrl")
            .WithSummary("Create a short URL")
            .WithOpenApi();

        return group;
    }

    private static async Task<IResult> CreateAsync(
        CreateShortUrlRequest request,
        HttpContext httpContext,
        Handler handler,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var command = new Command(request.OriginalUrl, request.CustomCode, request.ExpiresAtUtc);

        var configuredBaseUrl = configuration["Shortener:BaseUrl"];
        var baseUrl = string.IsNullOrWhiteSpace(configuredBaseUrl)
            ? $"{httpContext.Request.Scheme}://{httpContext.Request.Host}"
            : configuredBaseUrl;

        var result = await handler.HandleAsync(command, baseUrl, cancellationToken);

        return Results.Created(
            $"/api/urls/{result.Code}",
            new CreateShortUrlResponse(
                result.Code,
                result.OriginalUrl,
                result.ShortUrl,
                result.CreatedAtUtc,
                result.ExpiresAtUtc));
    }
}
