using GYMAPI.Domain.Common;
using GYMAPI.Domain.Enums;

namespace GYMAPI.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int? MembershipId { get; set; }
    public Membership? Membership { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDateUtc { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? TransactionReference { get; set; }
    public string? Notes { get; set; }
}
