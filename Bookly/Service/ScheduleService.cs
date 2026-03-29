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
            await this.repository.InsertAsync(schedule);
            await this.slotService.AddRangeAsync(GenerateSlots(schedule));
            return schedule;
        }

        private static IEnumerable<Slot> GenerateSlots(Schedule schedule)
        {
            var slots = new List<Slot>();
            var current = schedule.StartDate;

            while (current <= schedule.EndDate)
            {
                var dayFlag = MapDayOfWeek(current.DayOfWeek);

                if (dayFlag != EnumRecurringDays.None && schedule.RecurringDays.HasFlag(dayFlag))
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

        private static EnumRecurringDays MapDayOfWeek(DayOfWeek day) => day switch
        {
            DayOfWeek.Monday    => EnumRecurringDays.Monday,
            DayOfWeek.Tuesday   => EnumRecurringDays.Tuesday,
            DayOfWeek.Wednesday => EnumRecurringDays.Wednesday,
            DayOfWeek.Thursday  => EnumRecurringDays.Thursday,
            DayOfWeek.Friday    => EnumRecurringDays.Friday,
            DayOfWeek.Saturday  => EnumRecurringDays.Saturday,
            DayOfWeek.Sunday    => EnumRecurringDays.Sunday,
            _                   => EnumRecurringDays.None
        };
    }
}
