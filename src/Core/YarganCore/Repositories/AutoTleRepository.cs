using YarganCore.AppDbContext;
using YarganCore.Entities;

namespace YarganCore.Repositories
{
    public class AutoTleRepository : Repository<AutoTleInformations>
    {
        public AutoTleRepository(YarganAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}