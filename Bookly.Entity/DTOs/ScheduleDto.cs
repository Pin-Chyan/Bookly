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

        public bool Monday { get; set; }

        public bool Tuesday { get; set; }

        public bool Wednesday { get; set; }

        public bool Thursday { get; set; }

        public bool Friday { get; set; }

        public bool Saturday { get; set; }

        public bool Sunday { get; set; }

        public DateTime? CreatedAt { get; set; }

        public BranchDto? Branch { get; set; }

        public BookableServiceDto? Service { get; set; }
    }
}
