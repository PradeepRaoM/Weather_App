using Microsoft.AspNetCore.Mvc;
using Weather_App_Backend.Models;
using WeatherApp.Services;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : ControllerBase
    {
        private readonly WeatherService _weatherService;

        public ImageController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("{city}")]
        public async Task<ActionResult<CityImageResponse>> GetCityImage(string city)
        {
            var image = await _weatherService.GetCityImageAsync(city);
            return Ok(image);
        }
    }
}
