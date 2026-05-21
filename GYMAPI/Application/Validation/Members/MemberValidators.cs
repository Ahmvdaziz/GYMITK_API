using FluentValidation;
using GYMAPI.Application.DTOs.Members;

namespace GYMAPI.Application.Validation.Members;

public sealed class CreateMemberDtoValidator : AbstractValidator<CreateMemberDto>
{
    public CreateMemberDtoValidator()
    {
        RuleFor(member => member.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(member => member.LastName).NotEmpty().MaximumLength(100);
        RuleFor(member => member.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(member => member.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(member => member.DateOfBirth).LessThan(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(member => member.JoinedOn).NotEmpty();
        RuleFor(member => member.AssignedTrainerId).GreaterThan(0).When(member => member.AssignedTrainerId.HasValue);
    }
}

public sealed class UpdateMemberDtoValidator : AbstractValidator<UpdateMemberDto>
{
    public UpdateMemberDtoValidator()
    {
        RuleFor(member => member.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(member => member.LastName).NotEmpty().MaximumLength(100);
        RuleFor(member => member.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(member => member.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(member => member.DateOfBirth).LessThan(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(member => member.JoinedOn).NotEmpty();
        RuleFor(member => member.AssignedTrainerId).GreaterThan(0).When(member => member.AssignedTrainerId.HasValue);
    }
}

public sealed class AssignTrainerDtoValidator : AbstractValidator<AssignTrainerDto>
{
    public AssignTrainerDtoValidator()
    {
        RuleFor(request => request.TrainerId).GreaterThan(0).When(request => request.TrainerId.HasValue);
    }
}
