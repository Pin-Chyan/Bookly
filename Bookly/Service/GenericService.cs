using Bookly.Repository;

namespace Bookly.Service
{
    public class GenericService<TEntity> : IGenericService<TEntity> where TEntity : class
    {
        protected readonly IGenericRepository<TEntity> repository;

        public GenericService(IGenericRepository<TEntity> repository)
        {
            this.repository = repository;
        }

        public async Task<IQueryable<TEntity>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<TEntity?> GetByIdAsync(long id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            await repository.InsertAsync(entity);
            return entity;
        }

        public async Task<TEntity?> UpdateAsync(long id, TEntity entity)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null) return null;

            await repository.UpdateAsync(entity);
            return entity;
        }

        public async Task<bool> RemoveAsync(long id)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null) return false;

            await repository.DeleteAsync(id);
            return true;
        }
    }
}
