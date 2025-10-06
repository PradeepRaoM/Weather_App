namespace Weather_App_Frontend.Models
{
    public class WeatherData
    {
        public string City { get; set; }
        public string Country { get; set; }
        public float Temp { get; set; }
        public int Humidity { get; set; }
        public float WindSpeed { get; set; }
        public float WindDeg { get; set; }
        public string WindDirection { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string IconUrl { get; set; }
        public DateTimeOffset Sunrise { get; set; }
        public DateTimeOffset Sunset { get; set; }
        public string BackgroundImage { get; set; }
        public Coord Coordinates { get; set; }
        public float FeelsLike { get; set; }
        public double Visibility { get; set; }

    }
}
