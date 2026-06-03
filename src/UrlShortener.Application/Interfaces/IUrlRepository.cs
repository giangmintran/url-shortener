using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Interfaces
{
    public interface IUrlRepository
    {
        Task AddAsync(ShortUrl entity, CancellationToken cancellationToken);

        Task<ShortUrl?> GetByCodeAsync(string code, CancellationToken cancellationToken);

        Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken);

        Task IncrementClickCountAsync(long id, CancellationToken cancellationToken);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
