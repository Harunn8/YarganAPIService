using System.ComponentModel.DataAnnotations.Schema;
using YarganCore.Entities.Base;

namespace YarganCore.Entities
{
    public class GroundStations : BaseEntity
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; }
        
        [Column(TypeName = "timestamp without time zone")]
        public DateTime StartAt { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime EndAt { get; set; }
        
        public int MinElevation { get; set; }
        public int SetupTime { get; set; }
        public List<TleData> TleDatas { get; set; }
    }

    public class TleData : BaseEntity
    {
        public List<TleLines> TleLines { get; set; }
        public Guid GroundStationId { get; set; }
    }

    public class TleLines
    {
        public string SatelliteName { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
    }
}