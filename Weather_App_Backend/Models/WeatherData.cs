using System.Text.Json.Serialization;

namespace Weather_App_Backend.Models
{
    // ---------------- CURRENT WEATHER DATA ----------------
    public class WeatherData
    {
        public MainData Main { get; set; }
        public List<WeatherInfo> Weather { get; set; }
        public WindData Wind { get; set; }
        public SysData Sys { get; set; }
        public Coord Coord { get; set; }
        public int Visibility { get; set; }
        public string Name { get; set; }
    }

    public class MainData
    {
        public float Temp { get; set; }
        public int Humidity { get; set; }
        public float Feels_Like { get; set; }
    }

    public class WeatherInfo
    {
        public string Description { get; set; }
        public string Icon { get; set; }
    }

    public class WindData
    {
        public float Speed { get; set; }
        public float Deg { get; set; }
        public string Dir { get; set; }  // Optional: handled in service
    }

    public class SysData
    {
        public long Sunrise { get; set; }
        public long Sunset { get; set; }
        public string Country { get; set; }
    }

    public class Coord
    {
        public float Lat { get; set; }
        public float Lon { get; set; }
    }

    // ---------------- FORECAST DATA ----------------
    public class ForecastData
    {
        public List<ForecastItem> List { get; set; }
        public CityInfo City { get; set; }
    }

    public class ForecastItem
    {
        public long Dt { get; set; }
        public MainData Main { get; set; }
        public List<WeatherInfo> Weather { get; set; }
        public WindData Wind { get; set; }
        public DateTime DateTime => DateTimeOffset.FromUnixTimeSeconds(Dt).DateTime;
    }

    public class CityInfo
    {
        public string Name { get; set; }
        public string Country { get; set; }
    }

    // ---------------- HOURLY FORECAST (can reuse ForecastItem) ----------------
    public class HourlyForecastData
    {
        public List<ForecastItem> List { get; set; }
    }

    // ---------------- AIR POLLUTION DATA ----------------
    public class AirPollutionData
    {
        public List<AirPollutionItem> List { get; set; }
    }

    public class AirPollutionItem
    {
        public AirPollutionMain Main { get; set; }
        public AirPollutionComponents Components { get; set; }
    }

    public class AirPollutionMain
    {
        public int Aqi { get; set; }
    }

    public class AirPollutionComponents
    {
        public float Pm2_5 { get; set; }
        public float Pm10 { get; set; }
        public float Co { get; set; }
        public float No2 { get; set; }
    }

    // ---------------- AUTHENTICATION DATA ----------------
    
        public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        
        public string? AccessToken { get; set; }
        
        public string Username { get; set; }
        public UserModel User { get; set; }
    }

    // ---------------- RECOMMENDATIONS ----------------
    public class RecommendationResponse
    {
        public string Message { get; set; }
    }

    // ---------------- CITY IMAGE ----------------
    public class CityImageResponse
    {
        public string ImageUrl { get; set; }
    }

   
}
