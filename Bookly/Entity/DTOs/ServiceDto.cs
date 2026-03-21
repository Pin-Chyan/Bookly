namespace Bookly.Entity.DTOs
{
    public class ServiceDto
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public string Name { get; set; }

        public int DurationMins { get; set; }

        public bool IsActive { get; set; }
    }
}
