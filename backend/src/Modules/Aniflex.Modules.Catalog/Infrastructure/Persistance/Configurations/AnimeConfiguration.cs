using Aniflex.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Aniflex.Modules.Catalog.Infrastructure.Persistance.Configurations
{
    public class AnimeConfiguration : IEntityTypeConfiguration<AnimeItem>
    {
        public void Configure(EntityTypeBuilder<AnimeItem> builder)
        {
            builder.ToTable("animes");

            builder.Property(a => a.Id).HasColumnName("id").IsRequired();
            builder.Property(a => a.Title).HasColumnName("title").IsRequired();
            builder.Property(a => a.OriginalTitle).HasColumnName("original_title").IsRequired();
            builder.Property(a => a.PosterUrl).HasColumnName("poster_url").IsRequired();
            builder.Property(a => a.Description).HasColumnName("description").IsRequired();
            builder.Property(a => a.Episodes).HasColumnName("episodes").IsRequired();
            builder.Property(a => a.TotalEpisodes).HasColumnName("total_episodes");
            builder.Property(a => a.Rating).HasColumnName("rating").IsRequired();
            builder.Property(a => a.CreatedAt).HasColumnName("created_at").IsRequired();
            builder.Property(a => a.Studio).HasColumnName("studio").IsRequired();
            builder.Property(a => a.Author).HasColumnName("author").IsRequired();
            builder.Property(a => a.ReleaseYear).HasColumnName("release_year").IsRequired();

            builder.HasIndex(a => a.Title);
            builder.HasIndex(a => a.OriginalTitle);
        }
    }
}
