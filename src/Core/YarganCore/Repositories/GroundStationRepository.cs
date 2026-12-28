using Microsoft.EntityFrameworkCore;
using YarganCore.AppDbContext;
using YarganCore.Entities;

namespace YarganCore.Repositories
{
    public class GroundStationRepository : Repository<GroundStations>
    {
        private readonly YarganAppDbContext _dbContext;

        public GroundStationRepository(YarganAppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<GroundStations>> GetAllStations() => await _dbContext.Set<GroundStations>().Where(x => !x.IsDeleted).Include(x => x.TleDatas).ToListAsync();

        public async Task<GroundStations> GetStationById(Guid id) => await _dbContext.Set<GroundStations>().Where(x => x.Id == id).Include(x => x.TleDatas).FirstOrDefaultAsync();
    }
}