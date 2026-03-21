namespace Bookly.Service
{
    public interface IGenericService<TEntity> where TEntity : class
    {
        Task<IQueryable<TEntity>> GetAllAsync();

        Task<TEntity?> GetByIdAsync(long id);

        Task<TEntity> AddAsync(TEntity entity);

        Task<TEntity?> UpdateAsync(long id, TEntity entity);

        Task<bool> RemoveAsync(long id);
    }
}