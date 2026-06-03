using Microsoft.Extensions.DependencyInjection;
using UrlShortener.Application.Features.CreateShortUrl;
using UrlShortener.Application.Features.GetOriginalUrl;

namespace UrlShortener.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<UrlShortener.Application.Features.CreateShortUrl.Handler>();
        services.AddScoped<UrlShortener.Application.Features.GetOriginalUrl.Handler>();

        return services;
    }
}
