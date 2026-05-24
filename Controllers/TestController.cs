using Microsoft.AspNetCore.Mvc;

namespace GameLib.Controllers
{
    [Route("test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTest()
        {
            return BadRequest("I'm not feeling good.");
        }
    }
}
