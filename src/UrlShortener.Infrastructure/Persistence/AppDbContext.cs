using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var shortUrl = modelBuilder.Entity<ShortUrl>();

            shortUrl.ToTable("ShortUrls");
            shortUrl.HasKey(x => x.Id);

            shortUrl.Property(x => x.Code)
                .HasMaxLength(16)
                .IsRequired();

            shortUrl.HasIndex(x => x.Code)
                .IsUnique();

            shortUrl.Property(x => x.OriginalUrl)
                .HasMaxLength(2048)
                .IsRequired();

            shortUrl.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .IsRequired();

            shortUrl.Property(x => x.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            shortUrl.Property(x => x.ClickCount)
                .HasDefaultValue(0)
                .IsRequired();
        }
    }
}
