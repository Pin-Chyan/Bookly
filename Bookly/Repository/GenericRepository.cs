using Bookly.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookly.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, IEntity
    {
        private readonly ApplicationContext context;

        public GenericRepository(ApplicationContext context)
        {
            this.context = context;
        }

        public Task<IQueryable<TEntity>> GetAllAsync()
        {
            var query = this.context.Set<TEntity>().AsQueryable();

            return Task.FromResult(query);
        }

        public async Task<TEntity?> GetByIdAsync(long id)
        {
            return await this.context.Set<TEntity>()
                .AsNoTracking()
                .FirstOrDefaultAsync(_ => _.Id == id);
        }

        public async Task InsertAsync(TEntity entity)
        {
            this.context.Set<TEntity>().Add(entity);
            await this.context.SaveChangesAsync();
        }

        public async Task InsertRangeAsync(IEnumerable<TEntity> entities)
        {
            this.context.Set<TEntity>().AddRange(entities);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            this.context.Set<TEntity>().Update(entity);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await this.context.Set<TEntity>().FindAsync(id);

            if (entity != null)
            {
                this.context.Set<TEntity>().Remove(entity);

                await this.context.SaveChangesAsync();
            }
        }
    }
}
