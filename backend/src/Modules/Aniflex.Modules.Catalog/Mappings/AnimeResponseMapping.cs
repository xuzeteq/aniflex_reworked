using Aniflex.Modules.Catalog.Contracts.Anime;
using Aniflex.Modules.Catalog.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aniflex.Modules.Catalog.Mappings
{
    public static class AnimeResponseMapping
    {
        public static AnimeResponseDto ToDto(this AnimeItem anime)
        {
            return new AnimeResponseDto
            {
                Id = anime.Id,
                Title = anime.Title,
                OriginalTitle = anime.OriginalTitle,
                Description = anime.Description,
                TotalEpisodes = anime.TotalEpisodes,
                Episodes = anime.Episodes,
                PosterUrl = anime.PosterUrl,
                ReleaseYear = anime.ReleaseYear,
                Author = anime.Author,
                Rating = anime.Rating,
                Studio = anime.Studio,
                CreatedAt = anime.CreatedAt
            };
        }
    }
}
