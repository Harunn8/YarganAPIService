using Microsoft.EntityFrameworkCore;
using YarganCore.AppDbContext;
using YarganCore.Entities;

namespace YarganCore.Repositories
{
    public class TleRepository : Repository<TleData>
    {
        private readonly YarganAppDbContext _dbContext;

        public TleRepository(YarganAppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TleData>> GetAllTle() => await _dbContext.Set<TleData>().Where(x => !x.IsDeleted).ToListAsync();
    }
}