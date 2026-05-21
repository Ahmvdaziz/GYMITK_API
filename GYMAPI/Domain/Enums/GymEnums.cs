namespace GYMAPI.Domain.Enums;

public enum MembershipType
{
    Monthly = 1,
    Quarterly = 2,
    Annual = 3
}

public enum MembershipStatus
{
    Active = 1,
    Expired = 2,
    Suspended = 3,
    Cancelled = 4
}

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    BankTransfer = 3,
    Wallet = 4
}

public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4
}
