using GYMAPI.Domain.Enums;

namespace GYMAPI.Application.DTOs.Memberships;

public sealed record MembershipDto(
    int Id,
    int MemberId,
    MembershipType Type,
    MembershipStatus Status,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Price);

public sealed record CreateMembershipDto(
    int MemberId,
    MembershipType Type,
    MembershipStatus Status,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Price);

public sealed record UpdateMembershipDto(
    int MemberId,
    MembershipType Type,
    MembershipStatus Status,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Price);
