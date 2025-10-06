using System.Net.Http.Json;
using Weather_App_Frontend.Models;

namespace Weather_App_Frontend.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WeatherData> GetCurrentWeatherAsync(string city)
        {
            var response = await _httpClient.GetFromJsonAsync<WeatherData>($"api/Weather/{city}");
            if (response == null)
                throw new Exception("No weather data received from the server");
            return response;
        }

        public async Task<ForecastData> GetForecastAsync(string city)
        {
            var response = await _httpClient.GetFromJsonAsync<ForecastData>($"api/Weather/forecast/{city}");
            if (response == null)
                throw new Exception("No forecast data received from the server");
            return response;
        }

        public async Task<AirPollutionData> GetAirPollutionAsync(string city)
        {
            var response = await _httpClient.GetFromJsonAsync<AirPollutionData>($"api/Weather/airpollution/{city}");
            if (response == null)
                throw new Exception("No air pollution data received from the server");
            return response;
        }

        public async Task<RecommendationResponse> GetRecommendationAsync(string city)
        {
            var recommendation = await _httpClient.GetFromJsonAsync<RecommendationResponse>($"api/Recommendation/{city}");
            if (recommendation == null)
                throw new Exception("No recommendation data received from the server");

            return recommendation;
        }

        public async Task<CityImageResponse> GetCityImageAsync(string city)
        {
            var response = await _httpClient.GetFromJsonAsync<CityImageResponse>($"api/image/{city}");
            if (response == null)
                throw new Exception("No city image received from the server");
            return response;
        }
    }
}
