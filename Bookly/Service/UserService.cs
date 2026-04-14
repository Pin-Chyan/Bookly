using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

using Microsoft.EntityFrameworkCore;

namespace Bookly.Service
{
    public class UserService : GenericService<User>, IUserService
    {
        private readonly IUserContext userContext;

        public UserService(IGenericRepository<User> repository, IUserContext userContext) : base(repository)
        {
            this.userContext = userContext;
        }

        public override async Task<User?> UpdateAsync(long id, User entity)
        {
            if (this.userContext.IsClient && id != this.userContext.UserId)
            {
                return null;
            }

            var existing = await this.repository.GetByIdAsync(id);
            if (existing == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(entity.PasswordHash))
            {
                entity.PasswordHash = existing.PasswordHash;
            }

            await this.repository.UpdateAsync(entity);
            await this.repository.SaveChangesAsync();
            return entity;
        }
        
        public async Task<User?> GetByEmailAsync(string email)
        {
            var query = await this.repository.GetAllAsync();

            // Not something im familiar with as we have a standalone IDP (IgnoreQueryFilters)
            return await query.IgnoreQueryFilters()
                              .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdNoFilterAsync(long id)
        {
            var query = await this.repository.GetAllAsync();

            return await query.IgnoreQueryFilters()
                              .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
