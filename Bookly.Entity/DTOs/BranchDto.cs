namespace Bookly.Entity.DTOs
{
    public class BranchDto
    {
        public long Id { get; set; }

        public string? BranchName { get; set; } = string.Empty;

        public string? Address { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? CreatedAt { get; set; }
    }
}
