using GameLib.Models;
using GameLib.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLib.Controllers
{
    [Route("api/games")]
    public class GameController : ControllerBase
    {
        private readonly GameService _gameService;

        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_gameService.GetGames());
        }

        [HttpGet("{uuid}")]
        public IActionResult GetOne(string uuid)
        {
            var game = _gameService.GetOneGame(uuid);
            if (game == null)
            {
                return NotFound("No game with this uuid");
            }
            return Ok(game);
        }

        [HttpPost]
        public IActionResult Post([FromBody] VideoGame game)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var vg = _gameService.CreateGame(game);
            return Created("", vg);
        }

        [HttpPut("{uuid}")]
        public IActionResult Put([FromBody] VideoGame game, string uuid)
        {
            if (ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var res = _gameService.Update(game, uuid);
            if (res == null)
            {
                return NotFound("No Game Found");
            }
            return Ok(res);
        }

        [HttpDelete("{uuid}")]
        public IActionResult Delete(string uuid)
        {
            if (string.IsNullOrEmpty(uuid))
            {
                return NotFound("No Uuid Found in the request");
            }
            _gameService.DeleteGame(uuid);
            return NoContent();
        }

        [HttpGet("search")]
        public IActionResult Get(string search)
        {
            return Ok(_gameService.FindGames(search));
        }
    }
}
