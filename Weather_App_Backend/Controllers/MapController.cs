// Weather_App_Backend/Controllers/MapController.cs
using Microsoft.AspNetCore.Mvc;
using Weather_App_Backend.Services;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/map")]
    public class MapController : ControllerBase
    {
        private readonly WeatherMapService _weatherMapService;

        public MapController(WeatherMapService service)
        {
            _weatherMapService = service;
        }

        [HttpGet("tile")]
        public IActionResult GetTileUrl([FromQuery] string layer, [FromQuery] int z, [FromQuery] int x, [FromQuery] int y)
        {
            var url = _weatherMapService.GetTileUrl(layer, z, x, y);
            return Ok(new { tileUrl = url });
        }
    }
}
