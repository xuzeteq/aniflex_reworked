using Aniflex.Modules.Catalog.Features.Anime.Create;
using Aniflex.Modules.Catalog.Features.Anime.GetAll;
using Aniflex.Modules.Catalog.Features.Anime.GetById;
using Aniflex.Modules.Catalog.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aniflex.Modules.Catalog;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalog(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")
        ));

        services.AddScoped<GetAllAnimeHandler>();
        services.AddScoped<GetAnimeByIdHandler>();
        services.AddScoped<CreateAnimeHandler>();

        return services;
    }
}
