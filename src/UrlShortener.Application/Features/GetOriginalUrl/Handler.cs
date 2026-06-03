using UrlShortener.Application.Interfaces;

namespace UrlShortener.Application.Features.GetOriginalUrl
{
    public sealed class Handler
    {
        private const string CachePrefix = "url:";

        private readonly IUrlRepository _repository;
        private readonly ICacheService _cache;

        public Handler(IUrlRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<Response> HandleAsync(Query query, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(query.Code))
            {
                return new Response(null, false);
            }

            var code = query.Code.Trim().ToLowerInvariant();
            var cacheKey = CachePrefix + code;
            var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);

            if (!string.IsNullOrWhiteSpace(cached))
            {
                return new Response(cached, true);
            }

            var entity = await _repository.GetByCodeAsync(code, cancellationToken);

            if (entity is null)
            {
                return new Response(null, false);
            }

            await _repository.IncrementClickCountAsync(entity.Id, cancellationToken);

            var ttl = entity.ExpiredAt.HasValue
                ? entity.ExpiredAt.Value - DateTime.UtcNow
                : TimeSpan.FromHours(24);

            if (ttl > TimeSpan.Zero)
            {
                await _cache.SetStringAsync(cacheKey, entity.OriginalUrl, ttl, cancellationToken);
            }

            return new Response(entity.OriginalUrl, true);
        }
    }
}
