using Bookly.Entity.Models;
using Bookly.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookly.Repository
{
    public class ApplicationContext : DbContext
    {
        private readonly IUserContext userContext;

        public ApplicationContext(DbContextOptions<ApplicationContext> options, IUserContext userContext)
            : base(options)
        {
            this.userContext = userContext;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            this.RegisterEntities(modelBuilder);
            this.RegisterQueryFilters(modelBuilder);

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

            modelBuilder.Entity<RefreshToken>()
                .HasKey(_ => _.Id);
        }

        private void RegisterQueryFilters(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || (this.userContext.BranchId.HasValue && _.BranchId == this.userContext.BranchId.Value));

            modelBuilder.Entity<Branch>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || (this.userContext.BranchId.HasValue && _.Id == this.userContext.BranchId.Value));

            modelBuilder.Entity<Slot>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || (this.userContext.BranchId.HasValue && _.BranchId == this.userContext.BranchId.Value));

            modelBuilder.Entity<BookableService>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || (this.userContext.BranchId.HasValue && _.BranchId == this.userContext.BranchId.Value));

            modelBuilder.Entity<Schedule>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || (this.userContext.BranchId.HasValue&& _.BranchId == this.userContext.BranchId.Value));

            modelBuilder.Entity<Appointment>().HasQueryFilter(_ =>
                !this.userContext.IsClient
                || _.ClientId == this.userContext.UserId);
        }
    }
}
