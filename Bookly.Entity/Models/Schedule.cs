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

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public TimeOnly DayStartTime { get; set; }

        public TimeOnly DayEndTime { get; set; }

        public int SessionDurationMins { get; set; }

        public EnumRecurringDays RecurringDays { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
