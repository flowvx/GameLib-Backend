using GameLib.Models;
using GameLib.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameLib.Controllers
{
    [Route("api/devices")]
    public class DeviceController : ControllerBase
    {
        private readonly DeviceService _deviceService;

        public DeviceController(DeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_deviceService.GetDevices());
        }

        [HttpGet("{uuid}")]
        public IActionResult GetOne(string uuid)
        {
            var dev = _deviceService.GetOneDevice(uuid);
            if (dev == null)
            {
                return NotFound("Unknown device");
            }
            return Ok(dev);
        }

        [HttpPost]
        public IActionResult Post([FromBody] GamingDevice device)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var res = _deviceService.CreateDevice(device);
            return Created("", res);
        }

        [HttpPut("{uuid}")]
        public IActionResult Put(string uuid, [FromBody] GamingDevice device)
        {
            if (!ModelState.IsValid)
            { return BadRequest(ModelState); }

            var res = _deviceService.UpdateDevice(device, uuid);

            if (res == null)
            {
                return NotFound("Uuid introuvable");
            }

            return Ok(res);
        }

        [HttpDelete("{uuid}")]
        public IActionResult Delete(string uuid)
        {
            if (string.IsNullOrEmpty(uuid))
            {
                return NotFound("Uuid Not found");
            }
            _deviceService.DeleteDevice(uuid);
            return NoContent();
        }

        [HttpGet("search")]
        public IActionResult Get(string search)
        {
            return Ok(_deviceService.FindDevices(search));
        }
    }
}
