using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Payments;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class PaymentService(
    IRepository<Payment> payments,
    IRepository<Member> members,
    IRepository<Membership> memberships,
    IMapper mapper)
    : CrudService<Payment, PaymentDto, CreatePaymentDto, UpdatePaymentDto>(payments, mapper), IPaymentService
{
    protected override Task ValidateCreateAsync(CreatePaymentDto dto, CancellationToken cancellationToken) =>
        EnsureReferencesExistAsync(dto.MemberId, dto.MembershipId, cancellationToken);

    protected override Task ValidateUpdateAsync(UpdatePaymentDto dto, CancellationToken cancellationToken) =>
        EnsureReferencesExistAsync(dto.MemberId, dto.MembershipId, cancellationToken);

    private async Task EnsureReferencesExistAsync(int memberId, int? membershipId, CancellationToken cancellationToken)
    {
        if (!await members.ExistsAsync(memberId, cancellationToken))
        {
            throw new NotFoundException($"Member with id {memberId} was not found.");
        }

        if (!membershipId.HasValue)
        {
            return;
        }

        var membership = await memberships.GetByIdAsync(membershipId.Value, cancellationToken)
            ?? throw new NotFoundException($"Membership with id {membershipId.Value} was not found.");

        if (membership.MemberId != memberId)
        {
            throw new RequestValidationException(
                $"Membership with id {membershipId.Value} does not belong to member with id {memberId}.");
        }
    }
}
