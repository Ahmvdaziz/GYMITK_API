using FluentValidation;
using GYMAPI.Application.DTOs.Exercises;

namespace GYMAPI.Application.Validation.Exercises;

public sealed class CreateExerciseDtoValidator : AbstractValidator<CreateExerciseDto>
{
    public CreateExerciseDtoValidator()
    {
        RuleFor(exercise => exercise.Name).NotEmpty().MaximumLength(180);
        RuleFor(exercise => exercise.MuscleGroup).NotEmpty().MaximumLength(120);
        RuleFor(exercise => exercise.Equipment).MaximumLength(120);
        RuleFor(exercise => exercise.Instructions).NotEmpty().MaximumLength(2000);
    }
}

public sealed class UpdateExerciseDtoValidator : AbstractValidator<UpdateExerciseDto>
{
    public UpdateExerciseDtoValidator()
    {
        RuleFor(exercise => exercise.Name).NotEmpty().MaximumLength(180);
        RuleFor(exercise => exercise.MuscleGroup).NotEmpty().MaximumLength(120);
        RuleFor(exercise => exercise.Equipment).MaximumLength(120);
        RuleFor(exercise => exercise.Instructions).NotEmpty().MaximumLength(2000);
    }
}
