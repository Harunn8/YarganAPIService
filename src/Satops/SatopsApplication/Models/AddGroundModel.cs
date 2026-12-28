using YarganCore.Entities;

namespace SatopsApplication.Models
{
    public class AddGroundModel
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; }
        public List<TleData> TleDatas { get; set; }
        public int MinElevation { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public int SetupTime { get; set; }
    }
}