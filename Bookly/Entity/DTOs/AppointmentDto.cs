namespace Bookly.Entity.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public int SlotId { get; set; }

        public int ServiceId { get; set; }

        public string Status { get; set; }

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
