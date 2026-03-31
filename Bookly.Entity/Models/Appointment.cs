using Bookly.Entity.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Appointments")]
    public class Appointment : IEntity
    {
        [Column("pkAppointmentId")]
        public long Id { get; set; }

        [Column("fkSlotId")]
        public long SlotId { get; set; }

        [Column("fkClientId")]
        public long ClientId { get; set; }

        public EnumAppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public string ConfirmationCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
