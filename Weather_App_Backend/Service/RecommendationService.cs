using Weather_App_Backend.Models;

namespace WeatherApp.Services
{
    public class RecommendationService
    {
        public RecommendationResponse GetRecommendation(WeatherData weather)
        {
            var message = "Normal weather, enjoy your day!";

            if (weather.Main.Humidity > 80)
                message = "High humidity — dress lightly and stay hydrated.";
            else if (weather.Main.Temp > 30)
                message = "Hot day — wear light clothes and apply sunscreen.";
            else if (weather.Main.Temp < 10)
                message = "Cold weather — wear warm clothes.";
            else if (weather.Weather[0].Description.Contains("rain"))
                message = "Rain expected — carry umbrella.";

            return new RecommendationResponse { Message = message };
        }
    }
}
