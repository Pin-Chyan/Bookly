using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class AppointmentService : GenericService<Appointment>, IAppointmentService
    {
        private readonly ISlotService slotService;

        public AppointmentService(IGenericRepository<Appointment> repository, ISlotService slotService)
            : base(repository)
        {
            this.slotService = slotService;
        }

        public override async Task<Appointment> AddAsync(Appointment appointment)
        {
            await this.repository.InsertAsync(appointment);
            await this.slotService.AddRangeAsync(GenerateSlots(appointment));
            return appointment;
        }

        private static IEnumerable<Slot> GenerateSlots(Appointment appointment)
        {
            var slots = new List<Slot>();
            var current = appointment.StartTime;

            while (current.AddMinutes(appointment.SessionDurationMins) <= appointment.EndTime)
            {
                slots.Add(new Slot
                {
                    AppointmentId = appointment.Id,
                    BranchId = appointment.BranchId,
                    ServiceId = appointment.ServiceId,
                    SlotDate = appointment.AppointmentDate,
                    StartTime = current,
                    EndTime = current.AddMinutes(appointment.SessionDurationMins),
                    IsBlocked = false
                });

                current = current.AddMinutes(appointment.SessionDurationMins);
            }

            return slots;
        }
    }
}
