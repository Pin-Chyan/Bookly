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

        public string? Reference { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public SlotDto? Slot { get; set; }

        public UserDto? Client { get; set; }
    }
}
