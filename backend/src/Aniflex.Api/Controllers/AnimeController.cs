using Aniflex.Modules.Catalog.Domain;
using Aniflex.Modules.Catalog.Features.Anime.Create;
using Aniflex.Modules.Catalog.Features.Anime.GetAll;
using Aniflex.Modules.Catalog.Features.Anime.GetById;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Aniflex.Api.Controllers
{
    [Route("api/anime")]
    [ApiController]
    public class AnimeController : ControllerBase
    {
        private readonly GetAllAnimeHandler _getAllHandler;
        private readonly GetAnimeByIdHandler _getByIdHandler;
        private readonly CreateAnimeHandler _createHandler;

        public AnimeController(GetAllAnimeHandler getAllHandler, GetAnimeByIdHandler getByIdHandler, CreateAnimeHandler createHandler)
        {
            _getAllHandler = getAllHandler;
            _getByIdHandler = getByIdHandler;
            _createHandler = createHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAnime(CancellationToken ct = default)
        {
            var animes = await _getAllHandler.HandleAsync(ct);
            return Ok(animes);
        }

        [HttpGet("id")]
        public async Task<IActionResult> GetAnimeById(int id, CancellationToken ct = default)
        {
            var anime = await _getByIdHandler.HandleAsync(id, ct);
            return Ok(anime);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnime(CreateAnimeRequest req, CancellationToken ct = default)
        {
            var anime = await _createHandler.HandleAsync(req, ct);
            return Created();
        }
    }
}
