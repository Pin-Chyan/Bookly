using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Schedules")]
    public class Schedule : IEntity
    {
        [Column("pkScheduleId")]
        public long Id { get; set; }

        [Column("fkBranchId")]
        public long BranchId { get; set; }

        [Column("fkServiceId")]
        public long ServiceId { get; set; }

        public Branch? Branch { get; set; }

        public BookableService? Service { get; set; }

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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
