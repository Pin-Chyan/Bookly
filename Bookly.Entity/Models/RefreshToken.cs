using System.ComponentModel.DataAnnotations.Schema;

namespace Bookly.Entity.Models
{
    [Table("RefreshTokens")]
    public class RefreshToken : IEntity
    {
        [Column("pkRefreshTokenId")]
        public long Id { get; set; }

        [Column("fkUserId")]
        public long UserId { get; set; }

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsRevoked { get; set; }
    }
}
