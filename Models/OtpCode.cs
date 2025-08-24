using System;

namespace ProductManagement.API.Models
{
    public class OtpCode
    {
        public int Id { get; set; }
        public required string UserId { get; set; }
        public required string Code { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ApplicationUser User { get; set; } = null!;
    }
}