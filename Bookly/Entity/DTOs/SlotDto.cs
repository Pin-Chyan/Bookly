namespace Bookly.Entity.DTOs
{
    public class SlotDto
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public int ServiceId { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int Capacity { get; set; }

        public int BookedCount { get; set; }

        public bool IsBlocked { get; set; }
    }
}
