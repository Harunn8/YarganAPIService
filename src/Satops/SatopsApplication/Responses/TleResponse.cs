namespace SatopsApplication.Responses
{
    public class TleResponse
    {
        public Guid Id { get; set; }
        public string SatelliteName { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public Guid GroundStationId { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}