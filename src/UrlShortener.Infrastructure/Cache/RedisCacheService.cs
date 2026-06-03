using Microsoft.Extensions.Caching.Distributed;
using UrlShortener.Application.Interfaces;

namespace UrlShortener.Infrastructure.Cache
{
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public Task<string?> GetStringAsync(string key, CancellationToken cancellationToken)
            => _cache.GetStringAsync(key, cancellationToken);

        public Task SetStringAsync(string key, string value, TimeSpan ttl, CancellationToken cancellationToken)
            => _cache.SetStringAsync(
                key,
                value,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = ttl
                },
                cancellationToken);

        public Task RemoveAsync(string key, CancellationToken cancellationToken)
            => _cache.RemoveAsync(key, cancellationToken);
    }
}
