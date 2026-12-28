using YarganCore.Entities;

namespace SatopsApplication.Responses
{
    public class GroundStationResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public List<TleData> TleDatas { get; set; }
        public int MinElevation { get; set; }
        public int SetupTime { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}