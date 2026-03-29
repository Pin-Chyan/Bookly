namespace Bookly.Entity.DTOs
{
    public class ScheduleDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }

        public long ServiceId { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public TimeOnly DayStartTime { get; set; }

        public TimeOnly DayEndTime { get; set; }

        public int SessionDurationMins { get; set; }

        public EnumRecurringDays RecurringDays { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
