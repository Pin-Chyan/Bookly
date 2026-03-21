using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    public class Appointments
    {
        [Column("pkAppointmentId")]
        public int Id { get; set; }

        [Column("fkClientId")]
        public int ClientId { get; set; }

        [Column("fkSlotId")]
        public int SlotId { get; set; }

        [Column("fkServiceId")]
        public int ServiceId { get; set; }

        public string Status { get; set; }

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
