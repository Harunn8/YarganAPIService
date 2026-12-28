using Microsoft.EntityFrameworkCore;
using YarganCore.AppDbContext;
using YarganCore.Entities;

namespace YarganCore.Repositories
{
    public class SatellitePassesRepository : Repository<SatellitePasses>
    {
        private readonly YarganAppDbContext _dbContext;

        public SatellitePassesRepository(AppDbContext.YarganAppDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<List<SatellitePasses>> AddPasses(List<SatellitePasses> passes)
        {
            var response = _dbContext.Set<SatellitePasses>().AddRangeAsync(passes);

            await _dbContext.SaveChangesAsync();

            return passes;
        }

        // Gelen geçişlerin ait olduğu istasyonların eski geçişlerini siler ve yenilerini tek seferde kaydeder. Diğer istasyonlara dokunmaz.
        public async Task<List<SatellitePasses>> ReplacePassesByStations(List<SatellitePasses> passes)
        {
            var stationIds = passes.Select(x => x.GroundStationId).Distinct().ToList();

            var oldPasses = await _dbContext.Set<SatellitePasses>().Where(x => stationIds.Contains(x.GroundStationId)).ToListAsync();

            _dbContext.Set<SatellitePasses>().RemoveRange(oldPasses);

            _dbContext.Set<SatellitePasses>().AddRange(passes);

            await _dbContext.SaveChangesAsync();

            return passes;
        }

        public async Task<IEnumerable<SatellitePasses>> GetPassesByStationId(Guid stationId)
        {
            var response = await _dbContext.Set<SatellitePasses>().Where(x => x.GroundStationId == stationId).ToListAsync();

            return response;
        }
    }
}