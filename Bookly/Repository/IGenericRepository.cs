using Bookly.Entity.Models;

﻿namespace Bookly.Repository
{
    public interface IGenericRepository<TEntity> where TEntity : class, IEntity
    {
        Task<IQueryable<TEntity>> GetAllAsync();

        Task<TEntity?> GetByIdAsync(long id);

        Task InsertAsync(TEntity entity);

        Task InsertRangeAsync(IEnumerable<TEntity> entities);

        Task UpdateAsync(TEntity entity);

        Task DeleteAsync(long id);

        Task SaveChangesAsync();

        Task ExecuteInTransactionAsync(Func<Task> operation);
    }
}
