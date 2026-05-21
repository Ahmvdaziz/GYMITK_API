using GYMAPI.Domain.Common;
using GYMAPI.Domain.Enums;

namespace GYMAPI.Domain.Entities;

public sealed class Membership : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public MembershipType Type { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Active;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal Price { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
