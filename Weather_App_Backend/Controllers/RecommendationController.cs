using Microsoft.AspNetCore.Mvc;
using WeatherApp.Services;
using Weather_App_Backend.Models;

namespace Weather_App_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationController : ControllerBase
    {
        private readonly WeatherService _weatherService;
        private readonly RecommendationService _recommendationService;

        public RecommendationController(WeatherService weatherService, RecommendationService recommendationService)
        {
            _weatherService = weatherService;
            _recommendationService = recommendationService;
        }

        [HttpPost]
        public ActionResult<RecommendationResponse> GetRecommendation([FromBody] WeatherData weather)
        {
            var recommendation = _recommendationService.GetRecommendation(weather);
            return Ok(recommendation);
        }

        [HttpGet("{city}")]
        public async Task<ActionResult<RecommendationResponse>> GetRecommendationByCity(string city)
        {
            var weather = await _weatherService.GetCurrentWeatherAsync(city);
            var recommendation = _recommendationService.GetRecommendation(weather);
            return Ok(recommendation);
        }
    }
}
