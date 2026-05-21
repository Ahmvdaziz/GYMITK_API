using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Members;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class MemberService(
    IRepository<Member> members,
    IRepository<Trainer> trainers,
    IMapper mapper)
    : CrudService<Member, MemberDto, CreateMemberDto, UpdateMemberDto>(members, mapper), IMemberService
{
    protected override Task ValidateCreateAsync(CreateMemberDto dto, CancellationToken cancellationToken) =>
        EnsureTrainerExistsAsync(dto.AssignedTrainerId, cancellationToken);

    protected override Task ValidateUpdateAsync(UpdateMemberDto dto, CancellationToken cancellationToken) =>
        EnsureTrainerExistsAsync(dto.AssignedTrainerId, cancellationToken);

    public async Task<MemberDto> AssignTrainerAsync(
        int memberId,
        AssignTrainerDto dto,
        CancellationToken cancellationToken = default)
    {
        var member = await GetEntityAsync(memberId, cancellationToken);
        await EnsureTrainerExistsAsync(dto.TrainerId, cancellationToken);

        member.AssignedTrainerId = dto.TrainerId;
        Repository.Update(member);
        await Repository.SaveChangesAsync(cancellationToken);

        return Mapper.Map<MemberDto>(member);
    }

    private async Task EnsureTrainerExistsAsync(int? trainerId, CancellationToken cancellationToken)
    {
        if (trainerId.HasValue && !await trainers.ExistsAsync(trainerId.Value, cancellationToken))
        {
            throw new NotFoundException($"Trainer with id {trainerId.Value} was not found.");
        }
    }
}
