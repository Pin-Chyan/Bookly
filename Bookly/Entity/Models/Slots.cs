using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    public class Slots
    {
        [Column("pkSlotId")]
        public int Id { get; set; }

        [Column("fkBranchId")]
        public int BranchId { get; set; }

        [Column("fkServiceId")]
        public int ServiceId { get; set; }

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int Capacity { get; set; }

        public int BookedCount { get; set; }

        public bool IsBlocked { get; set; }
    }
}
