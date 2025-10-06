using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Weather_App_Frontend.Models;

namespace Weather_App_Frontend.Services
{
    public class UserCityService
    {
        private readonly HttpClient _httpClient;

        public UserCityService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<string>> GetFavoriteCitiesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<string>>("/api/UserCity/favorite");
        }

        public async Task<List<string>> GetRecentCitiesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<string>>("/api/UserCity/recent");
        }

        public async Task AddFavoriteCityAsync(string city)
        {
            await _httpClient.PostAsJsonAsync("/api/UserCity/favorite", city);
        }

        public async Task AddRecentCityAsync(string city)
        {
            await _httpClient.PostAsJsonAsync("/api/UserCity/recent", city);
        }

        public async Task DeleteFavoriteCityAsync(string city)
        {
            var response = await _httpClient.DeleteAsync($"/api/UserCity/favorite?city={Uri.EscapeDataString(city)}");
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteRecentCityAsync(string city)
        {
            var response = await _httpClient.DeleteAsync($"/api/UserCity/recent?city={Uri.EscapeDataString(city)}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> IsCityFavoritedAsync(string city)
        {
            var response = await _httpClient.GetAsync($"/api/UserCity/favorite/exists?city={Uri.EscapeDataString(city)}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<bool>();
            }

            return false; // Default fallback
        }
    }
}
