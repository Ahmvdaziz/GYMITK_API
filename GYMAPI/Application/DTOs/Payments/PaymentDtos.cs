using GYMAPI.Domain.Enums;

namespace GYMAPI.Application.DTOs.Payments;

public sealed record PaymentDto(
    int Id,
    int MemberId,
    int? MembershipId,
    decimal Amount,
    DateTime PaymentDateUtc,
    PaymentMethod Method,
    PaymentStatus Status,
    string? TransactionReference,
    string? Notes);

public sealed record CreatePaymentDto(
    int MemberId,
    int? MembershipId,
    decimal Amount,
    DateTime PaymentDateUtc,
    PaymentMethod Method,
    PaymentStatus Status,
    string? TransactionReference,
    string? Notes);

public sealed record UpdatePaymentDto(
    int MemberId,
    int? MembershipId,
    decimal Amount,
    DateTime PaymentDateUtc,
    PaymentMethod Method,
    PaymentStatus Status,
    string? TransactionReference,
    string? Notes);
