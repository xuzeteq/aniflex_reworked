using Aniflex.Modules.Catalog.Contracts.Anime;
using Aniflex.Modules.Catalog.Domain;
using Aniflex.Modules.Catalog.Infrastructure.Persistance;
using Aniflex.Modules.Catalog.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Aniflex.Modules.Catalog.Features.Anime.Create
{
    public class CreateAnimeHandler
    {
        private readonly CatalogDbContext _dbContext;

        public CreateAnimeHandler(CatalogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AnimeResponseDto> HandleAsync(CreateAnimeRequest req, CancellationToken ct = default)
        {
            var existedAnime = await _dbContext.Animes.FirstOrDefaultAsync(a => a.Title == req.Title);

            if (existedAnime != null) throw new Exception($"Аниме с названием ${req.Title} уже существует.");

            var anime = new AnimeItem
            {
                Title = req.Title,
                OriginalTitle = req.OriginalTitle,
                Description = req.Description,
                PosterUrl = req.PosterUrl,
                TotalEpisodes = req.TotalEpisodes,
                Author = req.Author,
                ReleaseYear = req.ReleaseYear,
                Studio = req.Studio,
                Episodes = 0,
                Rating = 0,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Animes.Add(anime);
            await _dbContext.SaveChangesAsync(ct);

            return anime.ToDto();
        }
    }
}
