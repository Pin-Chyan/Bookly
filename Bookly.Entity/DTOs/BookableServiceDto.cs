namespace Bookly.Entity.DTOs
{
    public class BookableServiceDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }

        public string ServiceName { get; set; } = string.Empty;

        public int DurationMins { get; set; }

        public bool IsActive { get; set; } = true;

        public BranchDto? Branch { get; set; }
    }
}
