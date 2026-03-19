using Bookly.Entity.Models;

using Microsoft.EntityFrameworkCore;

namespace Bookly.Repository
{
    public class ApplicationContext : DbContext
    {
        // Constructor to configure the DbContext
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        // Additional configuration and customization can be added here
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Entity
            this.RegisterEntities(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private void RegisterEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .HasKey(_ => _.Id);
        }
    }
}
