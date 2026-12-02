namespace Aniflex.Modules.Catalog.Contracts.Anime
{
    public class AnimeResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string OriginalTitle { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Studio { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int Episodes { get; set; }
        public int? TotalEpisodes { get; set; }
        public decimal Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
