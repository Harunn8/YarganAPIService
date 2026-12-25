namespace SatopsApplication.Responses
{
    public class SatellitePassResponseFromTle
    {
        public string Name { get; set; }
        public string Duration { get; set; }
        public DateTime AOS { get; set; }
        public DateTime LOS { get; set; }
        public double MaximumElevation { get; set; }
    }
}