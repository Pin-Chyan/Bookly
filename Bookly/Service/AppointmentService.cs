using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class AppointmentService : GenericService<Appointment>, IAppointmentService
    {
        private readonly IUserContext                        userContext;
        private readonly IGenericRepository<Slot>            slotRepository;
        private readonly IGenericRepository<Branch>          branchRepository;
        private readonly IGenericRepository<BookableService> serviceRepository;

        public AppointmentService(
            IGenericRepository<Appointment>      repository,
            IUserContext                          userContext,
            IGenericRepository<Slot>             slotRepository,
            IGenericRepository<Branch>           branchRepository,
            IGenericRepository<BookableService>  serviceRepository)
            : base(repository)
        {
            this.userContext       = userContext;
            this.slotRepository   = slotRepository;
            this.branchRepository = branchRepository;
            this.serviceRepository = serviceRepository;
        }

        public override async Task<Appointment> AddAsync(Appointment entity)
        {
            if (this.userContext.IsClient)
            {
                entity.ClientId = this.userContext.UserId;
            }

            // TODO: Considering doing transactions
            var slot = await this.slotRepository.GetByIdAsync(entity.SlotId);
            if (slot != null)
            {
                slot.IsBooked = true;
                await this.slotRepository.UpdateAsync(slot);
            }

            await base.AddAsync(entity);

            if (slot != null)
            {
                var branch  = await this.branchRepository.GetByIdAsync(slot.BranchId);
                var service = await this.serviceRepository.GetByIdAsync(slot.ServiceId);

                entity.Reference = GenerateReference(branch?.BranchName, service?.ServiceName, entity.Id);
                await this.repository.UpdateAsync(entity);
            }

            return entity;
        }

        public override async Task<bool> RemoveAsync(long id)
        {
            var appointment = await this.repository.GetByIdAsync(id);
            if (appointment == null)
            {
                return false;
            }

            var slot = await this.slotRepository.GetByIdAsync(appointment.SlotId);
            if (slot != null)
            {
                slot.IsBooked = false;
                await this.slotRepository.UpdateAsync(slot);
            }

            return await base.RemoveAsync(id);
        }

        private static string GenerateReference(string? branchName, string? serviceName, long id)
        {
            var initials = $"{branchName} {serviceName}"
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(w => char.ToUpper(w[0]));

            return $"{string.Concat(initials)}-{id}";
        }
    }
}
