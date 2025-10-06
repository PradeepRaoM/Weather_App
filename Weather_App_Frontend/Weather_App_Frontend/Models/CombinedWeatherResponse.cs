namespace Weather_App_Frontend.Models
{
    public class CombinedWeatherResponse
    {
        public WeatherData Current { get; set; }
        public ForecastData Forecast { get; set; }
        public AirPollutionData Pollution { get; set; }
        public CityImageResponse CityImage { get; set; }
    }

    public class CityImageResponse
    {
        public string ImageUrl { get; set; }
    }
}
