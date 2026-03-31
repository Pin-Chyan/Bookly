using System.ComponentModel.DataAnnotations;

namespace Bookly.Entity.DTOs
{
    public class SlotDto
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        [Required]
        public long BranchId { get; set; }

        [Required]
        public long ServiceId { get; set; }

        [Required]
        public DateOnly SlotDate { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        public bool IsBlocked { get; set; }
    }
}
