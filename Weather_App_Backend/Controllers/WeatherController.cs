using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WeatherApp.Services;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;
        private readonly ILogger<WeatherController> _logger;
        private readonly RecommendationService _recommendationService;

        public WeatherController(WeatherService weatherService, RecommendationService recommendationService, ILogger<WeatherController> logger)
        {
            _weatherService = weatherService;
            _recommendationService = recommendationService;
            _logger = logger;
        }
        [Authorize]
        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
        {
            var weather = await _weatherService.GetCurrentWeatherAsync(city);

            var result = new
            {
                City = weather.Name,
                FeelsLike = weather.Main.Feels_Like,
                Country = weather.Sys.Country,
                Temp = weather.Main.Temp,
                Humidity = weather.Main.Humidity,
                Description = weather.Weather[0].Description,
                IconUrl = _weatherService.GetWeatherIconUrl(weather.Weather[0].Icon),
                WindSpeed = weather.Wind.Speed,
                WindDirection = _weatherService.GetWindDirection(weather.Wind.Deg),
                Visibility = Math.Round(weather.Visibility / 1000.0, 1),
                Sunrise = _weatherService.ConvertUnixTime(weather.Sys.Sunrise),
                Sunset = _weatherService.ConvertUnixTime(weather.Sys.Sunset),
                Coordinates = new
                {
                    Lat = weather.Coord.Lat,
                    Lon = weather.Coord.Lon
                }
            };

            return Ok(result);
        }

        [Authorize]
        [HttpGet("forecast/{city}")]
        public async Task<IActionResult> GetForecast(string city)
        {
            var forecast = await _weatherService.GetForecastAsync(city);
            return Ok(forecast);
        }
       
        [HttpGet("hourly/{city}")]
        public async Task<IActionResult> GetHourlyForecast(string city)
        {
            var forecast = await _weatherService.GetForecastAsync(city);
            var hourly = forecast.List.Take(24).ToList();  // next 24 hours
            return Ok(hourly);
        }
     
        [HttpGet("airpollution/{city}")]
        public async Task<IActionResult> GetAirPollution(string city)
        {
            var weather = await _weatherService.GetCurrentWeatherAsync(city);
            var pollution = await _weatherService.GetAirPollutionAsync(weather.Coord.Lat, weather.Coord.Lon);
            return Ok(pollution);
        }

        [HttpPost("recommendation")]
        public ActionResult<RecommendationResponse> GetRecommendation([FromBody] WeatherData weather)
        {
            var recommendation = _recommendationService.GetRecommendation(weather);
            return Ok(recommendation);
        }

        [HttpGet("protected")]
        [Authorize]
        public IActionResult GetProtectedData()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                Message = "This is protected data",
                UserId = userId,
                Email = email
            });
        }

        [HttpGet("public")]
        public IActionResult GetPublicData()
        {
            return Ok(new { Message = "This is public data" });
        }
    }
}
