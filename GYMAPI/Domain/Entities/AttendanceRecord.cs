using GYMAPI.Domain.Common;

namespace GYMAPI.Domain.Entities;

public sealed class AttendanceRecord : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public DateTime CheckInUtc { get; set; }
    public DateTime? CheckOutUtc { get; set; }
    public string? Notes { get; set; }
}
