namespace Bookly.Entity.DTOs
{
    public class BookableServiceDto
    {
        public long Id { get; set; }

        public long BranchId { get; set; }

        public string? Name { get; set; }

        public int DurationMins { get; set; }

        public bool IsActive { get; set; }
    }
}
