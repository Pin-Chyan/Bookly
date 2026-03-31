using Bookly.Entity.Enums;

using System.Text.Json.Serialization;

namespace Bookly.Entity.DTOs
{
    public class UserDto
    {
        public long Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Email { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }

        public EnumUserRole Role { get; set; }

        public long? BranchId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
