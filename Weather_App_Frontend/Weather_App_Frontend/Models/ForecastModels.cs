namespace Weather_App_Frontend.Models
{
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
}
