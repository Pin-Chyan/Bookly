using Bookly.Entity.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Users")]
    public class User : IEntity
    {
        [Column("pkUserId")]
        public long Id { get; set; }

        [Column("fkBranchId")]
        public long? BranchId { get; set; }

        public Branch? Branch { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public EnumUserRole Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
