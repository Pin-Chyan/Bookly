using System.ComponentModel.DataAnnotations;

namespace Bookly.Entity.DTOs
{
    public class BookableServiceDto
    {
        public long Id { get; set; }

        [Required]
        public long BranchId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int DurationMins { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
