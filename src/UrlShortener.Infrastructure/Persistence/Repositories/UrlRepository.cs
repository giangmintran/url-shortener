using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Interfaces;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence.Repositories;

public sealed class UrlRepository : IUrlRepository
{
    private readonly AppDbContext _dbContext;

    public UrlRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(ShortUrl entity, CancellationToken cancellationToken)
        => _dbContext.ShortUrls.AddAsync(entity, cancellationToken).AsTask();

    public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken)
        => _dbContext.ShortUrls.AnyAsync(x => x.Code == code, cancellationToken);

    public Task<ShortUrl?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        return _dbContext.ShortUrls
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Code == code &&
                     x.IsActive &&
                     (!x.ExpiredAt.HasValue || x.ExpiredAt > now),
                cancellationToken);
    }

    public Task IncrementClickCountAsync(long id, CancellationToken cancellationToken)
        => _dbContext.ShortUrls
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(
                update => update.SetProperty(x => x.ClickCount, x => x.ClickCount + 1),
                cancellationToken);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
