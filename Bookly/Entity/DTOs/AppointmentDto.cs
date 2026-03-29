using Bookly.Entity.Enums;

namespace Bookly.Entity.DTOs
{
    public class AppointmentDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }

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
