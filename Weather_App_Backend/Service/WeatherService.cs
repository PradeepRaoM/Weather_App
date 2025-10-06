using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Weather_App_Backend.Models;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherService> _logger;
        private readonly string _apiKey;
        private readonly string _unsplashKey;

        public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiKey = configuration["OpenWeatherMap:ApiKey"];
            _unsplashKey = configuration["Unsplash:ApiKey"];
        }

        // ----------- CURRENT WEATHER -----------
        public async Task<WeatherData> GetCurrentWeatherAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
            return await FetchData<WeatherData>(url);
        }


        // ----------- 5-DAY FORECAST (3-hr interval) -----------
        public async Task<ForecastData> GetForecastAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={_apiKey}&units=metric";
            return await FetchData<ForecastData>(url);
        }

        // ----------- HOURLY FORECAST (alias of 3-hour intervals) -----------
        public async Task<HourlyForecastData> GetHourlyForecastAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={_apiKey}&units=metric";
            return await FetchData<HourlyForecastData>(url);
        }

        // ----------- AIR POLLUTION -----------
        public async Task<AirPollutionData> GetAirPollutionAsync(float lat, float lon)
        {
            var url = $"https://api.openweathermap.org/data/2.5/air_pollution?lat={lat}&lon={lon}&appid={_apiKey}";
            return await FetchData<AirPollutionData>(url);
        }

        // ----------- CITY IMAGE FROM UNSPLASH -----------
        public async Task<CityImageResponse> GetCityImageAsync(string city)
        {
            var url = $"https://api.unsplash.com/photos/random?query={city}&client_id=J_tpKmsKEw_cvlePb2ENMWe0O2_65Yl8pxWTPzlrTr0";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Unsplash API request failed with status code: {response.StatusCode}");

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("urls", out var urlsElement))
                throw new KeyNotFoundException("The 'urls' property was not found in the Unsplash response.");

            var imageUrl = urlsElement.GetProperty("regular").GetString();

            return new CityImageResponse { ImageUrl = imageUrl };
        }



        // ----------- GENERIC FETCH -----------
        private async Task<T> FetchData<T>(string url)
        {
            _logger.LogInformation("Fetching data from: {url}", url);
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return data ?? throw new InvalidOperationException("Failed to parse data");
        }

        // ----------- UTILITIES -----------

        public string GetWindDirection(float deg)
        {
            string[] directions = { "N", "NE", "E", "SE", "S", "SW", "W", "NW", "N" };
            return directions[(int)Math.Round(((double)deg % 360) / 45)];
        }

        public DateTime ConvertUnixTime(long unixTime)
        {
            return DateTimeOffset.FromUnixTimeSeconds(unixTime).LocalDateTime;
        }



        public string GetWeatherIconUrl(string icon)
        {
            return $"https://openweathermap.org/img/wn/{icon}@2x.png";
        }
    }
}
