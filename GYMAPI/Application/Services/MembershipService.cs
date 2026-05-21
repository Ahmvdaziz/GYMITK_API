using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Memberships;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class MembershipService(
    IRepository<Membership> memberships,
    IRepository<Member> members,
    IMapper mapper)
    : CrudService<Membership, MembershipDto, CreateMembershipDto, UpdateMembershipDto>(memberships, mapper),
        IMembershipService
{
    protected override Task ValidateCreateAsync(CreateMembershipDto dto, CancellationToken cancellationToken) =>
        EnsureMemberExistsAsync(dto.MemberId, cancellationToken);

    protected override Task ValidateUpdateAsync(UpdateMembershipDto dto, CancellationToken cancellationToken) =>
        EnsureMemberExistsAsync(dto.MemberId, cancellationToken);

    private async Task EnsureMemberExistsAsync(int memberId, CancellationToken cancellationToken)
    {
        if (!await members.ExistsAsync(memberId, cancellationToken))
        {
            throw new NotFoundException($"Member with id {memberId} was not found.");
        }
    }
}
