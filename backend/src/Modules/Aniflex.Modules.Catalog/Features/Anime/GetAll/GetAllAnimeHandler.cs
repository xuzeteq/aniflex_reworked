using Aniflex.Modules.Catalog.Contracts.Anime;
using Aniflex.Modules.Catalog.Domain;
using Aniflex.Modules.Catalog.Infrastructure.Persistance;
using Aniflex.Modules.Catalog.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Aniflex.Modules.Catalog.Features.Anime.GetAll
{
    public class GetAllAnimeHandler
    {
        private readonly CatalogDbContext _dbContext;

        public GetAllAnimeHandler(CatalogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<AnimeResponseDto>> HandleAsync(CancellationToken ct = default)
        {
            return await _dbContext.Animes.AsNoTracking().Select(a => a.ToDto()).ToListAsync(ct);
        }
    }
}
