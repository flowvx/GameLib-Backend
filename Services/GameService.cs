using GameLib.Models;
using GameLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GameLib.Services
{
    public class GameService
    {
        private readonly GameRepository _gameRepo;
        private readonly ILogger<GameService> _logger;

        public GameService(GameRepository gameRepo, ILogger<GameService> logger)
        {
            _gameRepo = gameRepo;
            _logger = logger;
            _logger.LogInformation("Instantiation du service");
        }

        public List<VideoGame> GetGames()
        {
            List<VideoGame> games = _gameRepo.Read();
            return games;
        }

        public VideoGame GetOneGame(string uuid)
        {
            List<VideoGame> games = _gameRepo.Read();
            VideoGame oneGame = games.Where(vg => vg.Uuid == uuid).FirstOrDefault();
            if (oneGame == null)
            {
                return null;
            }
            return oneGame;
        }

        public VideoGame CreateGame([FromBody] VideoGame game)
        {
            game.Uuid = Guid.NewGuid().ToString();
            _gameRepo.Save(game);
            return game;
        }

        public VideoGame Update([FromBody] VideoGame game, string uuid)
        {
            List<VideoGame> games = _gameRepo.Read();
            VideoGame gameToUpdate = games.Where(vg => vg.Uuid == uuid).FirstOrDefault();
            if (gameToUpdate == null)
            {
                return null;
            }
            gameToUpdate.Update(game);
            _gameRepo.Replace(gameToUpdate);
            return gameToUpdate;
        }

        public void DeleteGame(string uuid)
        {
            List<VideoGame> games = _gameRepo.Read();
            VideoGame gameToDelete = games.Where(vg => vg.Uuid == uuid).FirstOrDefault();
            _gameRepo.Delete(gameToDelete);
        }

        public List<VideoGame> FindGames(string search)
        {
            _logger.LogInformation("Fetching all games.");
            var games = _gameRepo.Read();
            if (search == null)
            {
                return games;
            }
            else
            {
                return games.Where(gd => gd.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || gd.Publisher.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

    }
}
