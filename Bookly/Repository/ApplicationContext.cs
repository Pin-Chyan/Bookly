using Bookly.Entity.Models;

using Microsoft.EntityFrameworkCore;

namespace Bookly.Repository
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            this.RegisterEntities(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private void RegisterEntities(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Branch>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<BookableService>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Slot>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Appointment>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Schedule>()
                .HasKey(_ => _.Id);
        }
    }
}
