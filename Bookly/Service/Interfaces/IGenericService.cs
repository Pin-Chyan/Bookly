using Bookly.Entity.Models;

namespace Bookly.Service.Interfaces
{
    public interface IGenericService<TEntity> where TEntity : class, IEntity
    {
        Task<IQueryable<TEntity>> GetAllAsync();

        Task<TEntity?> GetByIdAsync(long id);

        Task<TEntity> AddAsync(TEntity entity);

        Task AddRangeAsync(IEnumerable<TEntity> entities);

        Task StageRangeAsync(IEnumerable<TEntity> entities);

        Task<TEntity?> UpdateAsync(long id, TEntity entity);

        Task<bool> RemoveAsync(long id);
    }
}
