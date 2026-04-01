using Bookly.Entity.Enums;
using System.Text.Json.Serialization;

namespace Bookly.Entity.DTOs
{
    public class UserDto
    {
        public long Id { get; set; }

        public long? BranchId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }

        public EnumUserRole Role { get; set; } = EnumUserRole.Client;

        public DateTime? CreatedAt { get; set; }

        public BranchDto? Branch { get; set; }
    }
}
