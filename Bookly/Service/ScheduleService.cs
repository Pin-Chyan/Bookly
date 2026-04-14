using Bookly.Entity.Models;
using Bookly.Repository;
using Bookly.Service.Interfaces;

namespace Bookly.Service
{
    public class ScheduleService : GenericService<Schedule>, IScheduleService
    {
        private readonly ISlotService slotService;

        public ScheduleService(IGenericRepository<Schedule> repository, ISlotService slotService)
            : base(repository)
        {
            this.slotService = slotService;
        }

        public override async Task<Schedule> AddAsync(Schedule schedule)
        {
            await this.repository.ExecuteInTransactionAsync(async () =>
            {
                await this.repository.InsertAsync(schedule);
                await this.repository.SaveChangesAsync();

                await this.slotService.StageRangeAsync(GenerateSlots(schedule));
                await this.repository.SaveChangesAsync();
            });

            return schedule;
        }

        private static IEnumerable<Slot> GenerateSlots(Schedule schedule)
        {
            var slots = new List<Slot>();
            var current = schedule.StartDate;

            while (current <= schedule.EndDate)
            {
                if (IsRecurringDay(schedule, current.DayOfWeek))
                {
                    var slotStart = schedule.DayStartTime;

                    while (slotStart.AddMinutes(schedule.SessionDurationMins) <= schedule.DayEndTime)
                    {
                        slots.Add(new Slot
                        {
                            ScheduleId = schedule.Id,
                            BranchId   = schedule.BranchId,
                            ServiceId  = schedule.ServiceId,
                            SlotDate   = current,
                            StartTime  = slotStart,
                            EndTime    = slotStart.AddMinutes(schedule.SessionDurationMins),
                            IsBlocked  = false
                        });

                        slotStart = slotStart.AddMinutes(schedule.SessionDurationMins);
                    }
                }

                current = current.AddDays(1);
            }

            return slots;
        }

        private static bool IsRecurringDay(Schedule schedule, DayOfWeek day) => day switch
        {
            DayOfWeek.Monday    => schedule.Monday,
            DayOfWeek.Tuesday   => schedule.Tuesday,
            DayOfWeek.Wednesday => schedule.Wednesday,
            DayOfWeek.Thursday  => schedule.Thursday,
            DayOfWeek.Friday    => schedule.Friday,
            DayOfWeek.Saturday  => schedule.Saturday,
            DayOfWeek.Sunday    => schedule.Sunday,
            _                   => false
        };
    }
}
