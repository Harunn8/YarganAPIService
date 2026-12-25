using YarganCore.AppDbContext;
using YarganCore.Entities;

namespace YarganCore.Repositories
{
    public class RoleRepository : Repository<Role>
    {
        public RoleRepository(YarganAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}