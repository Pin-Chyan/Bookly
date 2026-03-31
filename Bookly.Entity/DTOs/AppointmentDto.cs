using Bookly.Entity.Enums;

namespace Bookly.Entity.DTOs
{
    public class AppointmentDto
    {
        public long Id { get; set; }

        public long SlotId { get; set; }

        public long ClientId { get; set; }

        public EnumAppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public string ConfirmationCode { get; set; } = string.Empty;

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
