using Bookly.Entity.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Appointments")]
    public class Appointment
    {
        [Column("pkAppointmentId")]
        public long Id { get; set; }

        [Column("fkClientId")]
        public long ClientId { get; set; }

        [Column("fkSlotId")]
        public long SlotId { get; set; }

        [Column("fkServiceId")]
        public long ServiceId { get; set; }

        public EnumAppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
