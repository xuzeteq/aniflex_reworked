using Aniflex.Modules.Catalog.Contracts.Anime;
using Aniflex.Modules.Catalog.Infrastructure.Persistance;
using Aniflex.Modules.Catalog.Mappings;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aniflex.Modules.Catalog.Features.Anime.GetById
{
    public class GetAnimeByIdHandler
    {
        private readonly CatalogDbContext _dbContext;

        public GetAnimeByIdHandler(CatalogDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AnimeResponseDto> HandleAsync(int id, CancellationToken ct = default)
        {
            var anime = await _dbContext.Animes.FirstOrDefaultAsync(a => a.Id == id);

            if (anime == null) throw new Exception($"Аниме с ID: ${id} не найдено.");

            return anime.ToDto();
        }
    }
}
