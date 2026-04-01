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

            modelBuilder.Entity<User>()
                .HasOne(_ => _.Branch)
                .WithMany()
                .HasForeignKey(_ => _.BranchId);

            modelBuilder.Entity<Branch>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<BookableService>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<BookableService>()
                .HasOne(_ => _.Branch)
                .WithMany()
                .HasForeignKey(_ => _.BranchId);

            modelBuilder.Entity<Slot>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Slot>()
                .HasOne(_ => _.Branch)
                .WithMany()
                .HasForeignKey(_ => _.BranchId);

            modelBuilder.Entity<Slot>()
                .HasOne(_ => _.Service)
                .WithMany()
                .HasForeignKey(_ => _.ServiceId);

            modelBuilder.Entity<Slot>()
                .HasOne(_ => _.Schedule)
                .WithMany()
                .HasForeignKey(_ => _.ScheduleId);

            modelBuilder.Entity<Appointment>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Appointment>()
                .HasOne(_ => _.Slot)
                .WithMany()
                .HasForeignKey(_ => _.SlotId);

            modelBuilder.Entity<Appointment>()
                .HasOne(_ => _.Client)
                .WithMany()
                .HasForeignKey(_ => _.ClientId);

            modelBuilder.Entity<Schedule>()
                .HasKey(_ => _.Id);

            modelBuilder.Entity<Schedule>()
                .HasOne(_ => _.Branch)
                .WithMany()
                .HasForeignKey(_ => _.BranchId);

            modelBuilder.Entity<Schedule>()
                .HasOne(_ => _.Service)
                .WithMany()
                .HasForeignKey(_ => _.ServiceId);

            modelBuilder.Entity<RefreshToken>()
                .HasKey(_ => _.Id);
        }

        private void RegisterQueryFilters(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || _.BranchId == this.userContext.BranchId);

            modelBuilder.Entity<Branch>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || _.Id == this.userContext.BranchId);

            modelBuilder.Entity<Slot>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || _.BranchId == this.userContext.BranchId);

            modelBuilder.Entity<BookableService>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || _.BranchId == this.userContext.BranchId);

            modelBuilder.Entity<Schedule>().HasQueryFilter(_ =>
                !this.userContext.IsOperator
                || _.BranchId == this.userContext.BranchId);

            modelBuilder.Entity<Appointment>().HasQueryFilter(_ =>
                !this.userContext.IsClient
                || _.ClientId == this.userContext.UserId);
        }
    }
}
