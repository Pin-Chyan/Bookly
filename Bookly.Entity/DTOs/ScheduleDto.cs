using System.ComponentModel.DataAnnotations;

namespace Bookly.Entity.DTOs
{
    public class ScheduleDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }
        
        [Required]
        public long ServiceId { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        public TimeOnly DayStartTime { get; set; }

        [Required]
        public TimeOnly DayEndTime { get; set; }

        [Required]
        public int SessionDurationMins { get; set; }

        public bool Monday { get; set; }

        public bool Tuesday { get; set; }

        public bool Wednesday { get; set; }

        public bool Thursday { get; set; }

        public bool Friday { get; set; }

        public bool Saturday { get; set; }

        public bool Sunday { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
