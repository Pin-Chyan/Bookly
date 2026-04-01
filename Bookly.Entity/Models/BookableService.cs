using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Services")]
    public class BookableService : IEntity
    {
        [Column("pkServiceId")]
        public long Id { get; set; }

        [Column("fkBranchId")]
        public long BranchId { get; set; }

        public string? ServiceName { get; set; }

        public int DurationMins { get; set; } // default time for schedule creation

        public bool IsActive { get; set; }

        public Branch? Branch { get; set; }
    }
}
