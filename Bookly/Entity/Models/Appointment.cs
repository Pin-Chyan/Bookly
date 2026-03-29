using Bookly.Entity.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("Appointments")]
    public class Appointment
    {
        [Column("pkAppointmentId")]
        public long Id { get; set; }

        [Column("fkBranchId")]
        public long BranchId { get; set; }

        [Column("fkServiceId")]
        public long ServiceId { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int SessionDurationMins { get; set; }

        public EnumAppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
