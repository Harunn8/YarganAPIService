namespace SatopsApplication.Responses
{
    public class MultiStationSchedulesResponse
    {
        public Guid StationId { get; set; }
        public IEnumerable<SatellitePassResponseFromTle> Passes { get; set; } = Enumerable.Empty<SatellitePassResponseFromTle>();
    }
}