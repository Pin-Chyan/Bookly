using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class GenericService<TEntity> : IGenericService<TEntity> where TEntity : class, IEntity
    {
        protected readonly IGenericRepository<TEntity> repository;

        public GenericService(IGenericRepository<TEntity> repository)
        {
            this.repository = repository;
        }

        public virtual async Task<IQueryable<TEntity>> GetAllAsync()
        {
            return await this.repository.GetAllAsync();
        }

        public virtual async Task<TEntity?> GetByIdAsync(long id)
        {
            return await this.repository.GetByIdAsync(id);
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            await this.repository.InsertAsync(entity);
            await this.repository.SaveChangesAsync();

            return entity;
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await this.repository.InsertRangeAsync(entities);
            await this.repository.SaveChangesAsync();
        }

        public async Task StageRangeAsync(IEnumerable<TEntity> entities)
        {
            await this.repository.InsertRangeAsync(entities);
        }

        public virtual async Task<TEntity?> UpdateAsync(long id, TEntity entity)
        {
            var existing = await this.repository.GetByIdAsync(id);
            if (existing == null)
            {
                return null;
            }

            await this.repository.UpdateAsync(entity);
            await this.repository.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<bool> RemoveAsync(long id)
        {
            var existing = await this.repository.GetByIdAsync(id);
            if (existing == null)
            {
                return false;
            }

            await this.repository.DeleteAsync(id);
            await this.repository.SaveChangesAsync();
            return true;
        }
    }
}
