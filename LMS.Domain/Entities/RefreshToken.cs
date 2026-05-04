using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserType { get; set; } = string.Empty; // Student or Instructor
    public bool IsRevoked { get; set; }
    public bool IsUsed { get; set; }
    public DateTime ExpiresAt { get; set; }
}