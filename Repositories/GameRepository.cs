using GameLib.Models;

namespace GameLib.Repositories
{
    public class GameRepository
    {
        private readonly ILogger<GameRepository> _logger;

        private StreamReader _sr;
        private StreamWriter _sw;
        private const string _filePath = "Datas/games.json";

        public GameRepository(ILogger<GameRepository> logger)
        {
            _logger = logger;
        }

        public List<VideoGame> Read()
        {
            _logger.LogInformation("Reading gaming devices from JSON file.");
            using (_sr = new StreamReader(_filePath))
            {
                var json = _sr.ReadToEnd();
                var games = System.Text.Json.JsonSerializer.Deserialize<List<VideoGame>>(json);
                return games ?? new List<VideoGame>();
            }
        }

        public bool Save(VideoGame game)
        {
            List<VideoGame> games = Read() ?? new List<VideoGame>();
            VideoGame existingGame = games.FirstOrDefault(g => g.Uuid == game.Uuid);
            if(existingGame != null)
            {
                return false;
            }

            games.Add(game);
            var json = System.Text.Json.JsonSerializer.Serialize(games, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }

            _logger.LogInformation("Game saved to JSON file.");
            return true;
        }

        public bool Replace(VideoGame game)
        {
            List<VideoGame> games = Read() ?? new List<VideoGame>();
            VideoGame existingGame = games.FirstOrDefault(g => g.Uuid == game.Uuid);
            if (existingGame == null)
            {
                return false;
            }
            existingGame.Update(game);
            var json = System.Text.Json.JsonSerializer.Serialize(games, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }
            _logger.LogInformation("Game updated in JSON file.");
            return true;
        }

        public void Delete(VideoGame game)
        {
            List<VideoGame> games = Read() ?? new List<VideoGame>();
            games.RemoveAll(d => d.Uuid == game.Uuid);
            var json = System.Text.Json.JsonSerializer.Serialize(games, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            using (_sw = new StreamWriter(_filePath))
            {
                _sw.Write(json);
            }
            _logger.LogInformation("Gaming device deleted from JSON file.");
        }

    }
}
