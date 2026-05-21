using FluentValidation;
using GYMAPI.Application.DTOs.Trainers;

namespace GYMAPI.Application.Validation.Trainers;

public sealed class CreateTrainerDtoValidator : AbstractValidator<CreateTrainerDto>
{
    public CreateTrainerDtoValidator()
    {
        RuleFor(trainer => trainer.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(trainer => trainer.LastName).NotEmpty().MaximumLength(100);
        RuleFor(trainer => trainer.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(trainer => trainer.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(trainer => trainer.Specialty).NotEmpty().MaximumLength(150);
        RuleFor(trainer => trainer.HireDate).NotEmpty();
    }
}

public sealed class UpdateTrainerDtoValidator : AbstractValidator<UpdateTrainerDto>
{
    public UpdateTrainerDtoValidator()
    {
        RuleFor(trainer => trainer.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(trainer => trainer.LastName).NotEmpty().MaximumLength(100);
        RuleFor(trainer => trainer.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(trainer => trainer.PhoneNumber).NotEmpty().MaximumLength(30);
        RuleFor(trainer => trainer.Specialty).NotEmpty().MaximumLength(150);
        RuleFor(trainer => trainer.HireDate).NotEmpty();
    }
}
