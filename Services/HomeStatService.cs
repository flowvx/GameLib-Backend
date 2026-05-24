using GameLib.Models;
using GameLib.Repositories;

namespace GameLib.Services
{
    public class HomeStatService
    {       
        private readonly GamingDeviceRepository _deviceRepo;
        private readonly GameRepository _gameRepo;

        public HomeStatService(GamingDeviceRepository deviceRepo, GameRepository gameRepo)
        {
            _deviceRepo = deviceRepo;
            _gameRepo = gameRepo;
        }
       
        public HomeStats GetStats()
        {
            List<VideoGame> games = _gameRepo.Read();
            List<GamingDevice> devices = _deviceRepo.Read();
            int completedGamesCount = games.Count(vg => vg.Completed);

            return new HomeStats()
            {
                GameCount = games.Count,
                GamingDeviceCount = devices.Count,
                CompletedGamesCount = completedGamesCount,
                CompletionRateAvg = (int)Math.Round((double)completedGamesCount / games.Count * 100)
            };
        }
    }
}
