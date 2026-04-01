namespace Bookly.Entity.DTOs
{
    public class SlotDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        public long BranchId { get; set; }

        public long ServiceId { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsBlocked { get; set; }

        public bool IsBooked { get; set; }

        public BranchDto? Branch { get; set; }

        public BookableServiceDto? Service { get; set; }

        public ScheduleDto? Schedule { get; set; }
    }
}
