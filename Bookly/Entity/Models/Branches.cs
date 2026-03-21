using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    public class Branches
    {
        [Column("pkBranchId")]
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
