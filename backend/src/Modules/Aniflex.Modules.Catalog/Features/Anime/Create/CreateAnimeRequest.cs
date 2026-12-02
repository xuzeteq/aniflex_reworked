namespace Aniflex.Modules.Catalog.Features.Anime.Create
{
    public class CreateAnimeRequest
    {
        public string Title { get; set; } = string.Empty;
        public string OriginalTitle { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Studio { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int? TotalEpisodes { get; set; }
    }
}
