using System.Linq.Expressions;
using YarganCore.Entities.Base;

namespace YarganCore.Repositories.Base
{
    public interface IRepository<T> where T : BaseEntity 
    {
        public Task<T> AddAsync(T entity);
        public Task<List<T>> AddRangeAsyncWithReturn(IEnumerable<T> entities);
        public Task<List<T>> GetAllAsync();
        public Task<T> GetById(Guid id);
        public Task<T> GetAsync(Expression<Func<T, bool>> filter, bool disableTracking = true);
        public Task<List<T>> GetQueryable(Expression<Func<T, bool>> filter, bool disableTracking = true);
        public Task<bool> Delete(Guid id);
        public Task<bool> DeleteAll();
        public Task<T> UpdateAsync(T entity);

        public Task<List<T>> UpdateRange(List<T> entity);
    }
}