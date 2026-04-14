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

        public Task InsertAsync(TEntity entity)
        {
            this.context.Set<TEntity>().Add(entity);
            return Task.CompletedTask;
        }

        public Task InsertRangeAsync(IEnumerable<TEntity> entities)
        {
            this.context.Set<TEntity>().AddRange(entities);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(TEntity entity)
        {
            var tracked = this.context.ChangeTracker.Entries<TEntity>()
                .FirstOrDefault(e => e.Entity.Id == entity.Id);

            if (tracked != null)
            {
                tracked.CurrentValues.SetValues(entity);
            }
            else
            {
                this.context.Set<TEntity>().Update(entity);
            }

            return Task.CompletedTask;
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await this.context.Set<TEntity>().FindAsync(id);

            if (entity != null)
            {
                this.context.Set<TEntity>().Remove(entity);
            }
        }

        public async Task SaveChangesAsync()
        {
            await this.context.SaveChangesAsync();
        }

        public async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            await using var transaction = await this.context.Database.BeginTransactionAsync();

            await operation();
            
            await transaction.CommitAsync();
        }
    }
}
