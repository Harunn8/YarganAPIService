using SatopsApplication.Responses;
using SGPdotNET.CoordinateSystem;
using SGPdotNET.Observation;
using SGPdotNET.Util;

namespace SatopsApplication.GhostPass
{
    /// <summary>Geçiş boyunca antenin izleyeceği açıları hesaplar.</summary>
    public static class GhostTrackCalculator
    {
        private const double SpeedOfLightKmS = 299792.458;
        private const int PointCount = 121;

        public static GhostPassItem WithTrack(GhostPassItem pass, TleResponse? tle)
        {
            var duration = (pass.OriginalLosUtc - pass.OriginalAosUtc).TotalSeconds;
            var times = Enumerable.Range(0, PointCount).Select(i => duration * i / (PointCount - 1)).ToList();
            var data = tle?.TleData?.FirstOrDefault(x => string.Equals(x.SatelliteName?.Trim(), pass.Name.Trim(), StringComparison.OrdinalIgnoreCase));

            if (tle != null && data != null)
            {
                try
                {
                    var station = new GroundStation(new GeodeticCoordinate(Angle.FromDegrees(tle.Latitude), Angle.FromDegrees(tle.Longitude), tle.Altitude));
                    var satellite = new Satellite(data.SatelliteName, data.Line1, data.Line2);

                    double Range(DateTime at) => station.Observe(satellite, at).Range;

                    var track = times.Select(t =>
                    {
                        var at = pass.OriginalAosUtc.AddSeconds(t);
                        var look = station.Observe(satellite, at);
                        // Uzaklaşma hızı: bir saniyelik merkezi fark (km/s).
                        var rangeRate = Range(at.AddSeconds(0.5)) - Range(at.AddSeconds(-0.5));

                        return Point(t, look.Azimuth.Degrees, look.Elevation.Degrees, look.Range, rangeRate);
                    }).ToList();

                    return pass with { Track = track, TrackSource = "tle" };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ghost pass track could not be calculated for {pass.Name}. See details ---> {ex.Message}");
                }
            }

            // Elle eklenen geçişlerin TLE'si olmayabilir: tepe yüksekliğini koruyan basit bir yay kullanılır.
            var synthetic = times.Select(t =>
            {
                var x = duration > 0 ? t / duration : 0;
                var elevation = Math.Max(pass.MaxElevation, 1) * Math.Sin(Math.PI * x);
                return Point(t, 200 + 140 * x, elevation, 2200 - 1500 * Math.Sin(Math.PI * x), -6 * Math.Cos(Math.PI * x));
            }).ToList();

            return pass with { Track = synthetic, TrackSource = "synthetic" };
        }

        private static GhostTrackPoint Point(double t, double azimuth, double elevation, double range, double rangeRate) =>
            new(Math.Round(t, 1), Math.Round((azimuth % 360 + 360) % 360, 2), Math.Round(elevation, 2), Math.Round(range, 1), Math.Round(-rangeRate / SpeedOfLightKmS, 9));
    }
}
