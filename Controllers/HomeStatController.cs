using GameLib.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLib.Controllers
{
    [Route("api/home")]
    public class HomeStatController : ControllerBase
    {
        private readonly HomeStatService _homeService;

        public HomeStatController(HomeStatService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet("stats")]
        public IActionResult HomeStats()
        {
            return Ok(_homeService.GetStats());
        }

    }
}
