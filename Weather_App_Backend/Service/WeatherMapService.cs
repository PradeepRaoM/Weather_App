// Weather_App_Backend/Services/WeatherMapService.cs
namespace Weather_App_Backend.Services
{
    public class WeatherMapService
    {
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public WeatherMapService(IConfiguration configuration)
        {
            _configuration = configuration;
            _apiKey = _configuration["OpenWeatherMap:ApiKey"];
        }

        public string GetTileUrl(string layer, int z, int x, int y)
        {
            return $"https://tile.openweathermap.org/map/{layer}/{z}/{x}/{y}.png?appid={_apiKey}";
        }
    }
}
