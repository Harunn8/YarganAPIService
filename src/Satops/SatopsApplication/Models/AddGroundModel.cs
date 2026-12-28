namespace SatopsApplication.Models
{
    public class AddGroundModel
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; }
        public List<TleFormat> TleDatas { get; set; }
        public int MinElevation { get; set; }
        public int SetupTime { get; set; }
    }

    public class TleFormat
    {
        public string SatelliteName { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
    }
}