using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    public class Services
    {
        [Column("pkServiceId")]
        public int Id { get; set; }

        [Column("fkBranchId")]
        public int BranchId { get; set; }

        public string Name { get; set; }

        public int DurationMins { get; set; }

        public bool IsActive { get; set; }
    }
}
