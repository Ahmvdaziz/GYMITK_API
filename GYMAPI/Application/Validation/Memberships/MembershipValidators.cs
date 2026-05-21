using FluentValidation;
using GYMAPI.Application.DTOs.Memberships;

namespace GYMAPI.Application.Validation.Memberships;

public sealed class CreateMembershipDtoValidator : AbstractValidator<CreateMembershipDto>
{
    public CreateMembershipDtoValidator()
    {
        RuleFor(membership => membership.MemberId).GreaterThan(0);
        RuleFor(membership => membership.Type).IsInEnum();
        RuleFor(membership => membership.Status).IsInEnum();
        RuleFor(membership => membership.StartDate).NotEmpty();
        RuleFor(membership => membership.EndDate).GreaterThan(membership => membership.StartDate);
        RuleFor(membership => membership.Price).GreaterThan(0);
    }
}

public sealed class UpdateMembershipDtoValidator : AbstractValidator<UpdateMembershipDto>
{
    public UpdateMembershipDtoValidator()
    {
        RuleFor(membership => membership.MemberId).GreaterThan(0);
        RuleFor(membership => membership.Type).IsInEnum();
        RuleFor(membership => membership.Status).IsInEnum();
        RuleFor(membership => membership.StartDate).NotEmpty();
        RuleFor(membership => membership.EndDate).GreaterThan(membership => membership.StartDate);
        RuleFor(membership => membership.Price).GreaterThan(0);
    }
}
