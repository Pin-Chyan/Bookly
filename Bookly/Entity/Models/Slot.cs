using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Slots")]
    public class Slot
    {
        [Column("pkSlotId")]
        public long Id { get; set; }

        [Column("fkBranchId")]
        public long BranchId { get; set; }

        [Column("fkServiceId")]
        public long ServiceId { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int Capacity { get; set; }

        public int BookedCount { get; set; }

        public bool IsBlocked { get; set; }
    }
}
