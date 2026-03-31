using Bookly.Entity.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bookly.Entity.DTOs
{
    public class AppointmentDto
    {
        public long Id { get; set; }

        [Required]
        public long SlotId { get; set; }

        [Required]
        public long ClientId { get; set; }

        public EnumAppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public string ConfirmationCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
