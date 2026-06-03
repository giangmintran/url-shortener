using UrlShortener.Application.Interfaces;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Features.CreateShortUrl
{
    public sealed class Handler
    {
        private const int GeneratedCodeLength = 8;
        private const int MaxCodeGenerationAttempts = 8;
        private const string CachePrefix = "url:";

        private readonly IUrlRepository _repository;
        private readonly IShortCodeGenerator _shortCodeGenerator;
        private readonly ICacheService _cache;

        public Handler(IUrlRepository repository, IShortCodeGenerator shortCodeGenerator, ICacheService cache)
        {
            _repository = repository;
            _shortCodeGenerator = shortCodeGenerator;
            _cache = cache;
        }

        public async Task<Response> HandleAsync(Command command, string shortUrlBase, CancellationToken cancellationToken)
        {
            var errors = Validator.Validate(command);

            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errors));
            }

            var code = await ResolveCodeAsync(command, cancellationToken);
            var createdAtUtc = DateTimeOffset.UtcNow;

            var entity = new ShortUrl
            {
                Code = code,
                OriginalUrl = command.OriginalUrl.Trim(),
                CreatedAt = createdAtUtc.UtcDateTime,
                ExpiredAt = command.ExpiresAtUtc?.UtcDateTime,
                ClickCount = 0,
                IsActive = true
            };

            await _repository.AddAsync(entity, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            var ttl = command.ExpiresAtUtc.HasValue
                ? command.ExpiresAtUtc.Value - createdAtUtc
                : TimeSpan.FromHours(24);

            if (ttl > TimeSpan.Zero)
            {
                await _cache.SetStringAsync(CachePrefix + code, entity.OriginalUrl, ttl, cancellationToken);
            }

            var normalizedBase = shortUrlBase.TrimEnd('/');

            return new Response(
                code,
                entity.OriginalUrl,
                $"{normalizedBase}/{code}",
                createdAtUtc,
                command.ExpiresAtUtc);
        }

        private async Task<string> ResolveCodeAsync(Command command, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(command.CustomCode))
            {
                var customCode = command.CustomCode.Trim().ToLowerInvariant();

                if (await _repository.ExistsByCodeAsync(customCode, cancellationToken))
                {
                    throw new InvalidOperationException("CustomCode already exists.");
                }

                return customCode;
            }

            for (var i = 0; i < MaxCodeGenerationAttempts; i++)
            {
                var generated = _shortCodeGenerator.Generate(GeneratedCodeLength).ToLowerInvariant();

                if (!await _repository.ExistsByCodeAsync(generated, cancellationToken))
                {
                    return generated;
                }
            }

            throw new InvalidOperationException("Could not generate unique short code. Try again.");
        }
    }
}
