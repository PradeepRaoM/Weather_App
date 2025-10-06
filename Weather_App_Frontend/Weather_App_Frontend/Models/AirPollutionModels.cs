namespace Weather_App_Frontend.Models
{
    public class AirPollutionData
    {
        public List<AirPollutionItem> List { get; set; }
    }

    public class AirPollutionItem
    {
        public AirMain Main { get; set; }
        public AirComponents Components { get; set; }
    }

    public class AirMain
    {
        public int Aqi { get; set; }
    }

    public class AirComponents
    {
        public float Co { get; set; }
        public float No { get; set; }
        public float No2 { get; set; }
        public float O3 { get; set; }
        public float So2 { get; set; }
        public float Pm2_5 { get; set; }
        public float Pm10 { get; set; }
        public float Nh3 { get; set; }
    }
}
