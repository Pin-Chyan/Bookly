using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Slots")]
    public class Slot : IEntity
    {
        [Column("pkSlotId")]
        public long Id { get; set; }

        [Column("fkScheduleId")]
        public long? ScheduleId { get; set; }

        [Column("fkBranchId")]
        public long BranchId { get; set; }

        [Column("fkServiceId")]
        public long ServiceId { get; set; }

        public Branch? Branch { get; set; }

        public BookableService? Service { get; set; }

        public Schedule? Schedule { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsBlocked { get; set; }

        public bool IsBooked { get; set; }
    }
}
