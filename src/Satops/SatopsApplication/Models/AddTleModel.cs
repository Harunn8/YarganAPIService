namespace SatopsApplication.Models
{
    public class AddTleModel
    {
        public string SatelliteName { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public Guid GroundStationId { get; set; }
    }
}