using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Weather_App_Frontend.Services
{
    public class UnsplashService
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessKey = "J_tpKmsKEw_cvlePb2ENMWe0O2_65Yl8pxWTPzlrTr0"; // ✅ Your actual Unsplash API key

        public UnsplashService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ✅ For weather background fallback
        public async Task<string?> GetRandomWeatherImageUrl()
        {
            try
            {
                var url = $"https://api.unsplash.com/photos/random?query=weather&orientation=landscape&client_id={_accessKey}";
                var response = await _httpClient.GetFromJsonAsync<UnsplashImageResponse>(url);
                return response?.Urls?.Full;
            }
            catch
            {
                return null;
            }
        }

        // ✅ New: Fetch city-specific image
        public async Task<string?> GetCityImageUrlAsync(string city)
        {
            try
            {
                var url = $"https://api.unsplash.com/search/photos?query={city}&orientation=landscape&per_page=1&client_id={_accessKey}";
                var json = await _httpClient.GetStringAsync(url);
                var data = JsonDocument.Parse(json);

                if (data.RootElement.TryGetProperty("results", out var results) && results.GetArrayLength() > 0)
                {
                    return results[0].GetProperty("urls").GetProperty("regular").GetString();
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        public class UnsplashImageResponse
        {
            [JsonPropertyName("urls")]
            public ImageUrlSet Urls { get; set; }
        }

        public class ImageUrlSet
        {
            [JsonPropertyName("full")]
            public string Full { get; set; }
        }
    }
}
