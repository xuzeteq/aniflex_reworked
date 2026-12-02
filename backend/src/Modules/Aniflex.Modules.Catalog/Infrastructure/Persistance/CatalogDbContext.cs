using Aniflex.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace Aniflex.Modules.Catalog.Infrastructure.Persistance
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
        {

        }

        public DbSet<AnimeItem> Animes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("catalog");

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(CatalogDbContext).Assembly
            );
        }
    }
}
