namespace Weather_App_Frontend.Models
{
    public class MainData
    {
        public float Temp { get; set; }
        public int Humidity { get; set; }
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
        public string Dir { get; set; }
    }

    public class SysData
    {
        public long Sunrise { get; set; }
        public long Sunset { get; set; }
        public string Country { get; set; }
    }

    public class Coord
    {
        public float Lon { get; set; }
        public float Lat { get; set; }
    }
}
