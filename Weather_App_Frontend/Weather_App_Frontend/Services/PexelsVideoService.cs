using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Weather_App_Frontend.Services
{
    public class PexelsVideoService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public PexelsVideoService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            _apiKey = configuration["Pexels:ApiKey"];
            _baseUrl = configuration["Pexels:BaseUrl"];
        }

        public async Task<string> GetVideoUrlAsync(string query)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/videos/search?query={query}&per_page=1");
            request.Headers.Add("Authorization", _apiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Try extracting the first video link
            if (root.TryGetProperty("videos", out var videos) && videos.GetArrayLength() > 0)
            {
                var videoFiles = videos[0].GetProperty("video_files");
                if (videoFiles.GetArrayLength() > 0)
                {
                    var link = videoFiles[0].GetProperty("link").GetString();
                    return link ?? ""; // Will return the first video link
                }
            }

            return ""; // No video found
        }
    }
}
