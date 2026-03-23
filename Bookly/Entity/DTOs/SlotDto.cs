namespace Bookly.Entity.DTOs
{
    public class SlotDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }

        public long ServiceId { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int Capacity { get; set; }

        public int BookedCount { get; set; }

        public bool IsBlocked { get; set; }
    }
}
