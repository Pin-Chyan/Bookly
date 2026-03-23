namespace Bookly.Entity.DTOs
{
    public class AppointmentDto
    {
        public long Id { get; set; }

        public long ClientId { get; set; }

        public long SlotId { get; set; }

        public long ServiceId { get; set; }

        public string Status { get; set; }

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
