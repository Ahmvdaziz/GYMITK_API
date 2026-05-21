using FluentValidation;
using GYMAPI.Application.DTOs.WorkoutPlans;

namespace GYMAPI.Application.Validation.WorkoutPlans;

public sealed class WorkoutPlanExerciseInputDtoValidator : AbstractValidator<WorkoutPlanExerciseInputDto>
{
    public WorkoutPlanExerciseInputDtoValidator()
    {
        RuleFor(exercise => exercise.ExerciseId).GreaterThan(0);
        RuleFor(exercise => exercise.DayOfWeek).IsInEnum();
        RuleFor(exercise => exercise.Sets).InclusiveBetween(1, 50);
        RuleFor(exercise => exercise.Reps).InclusiveBetween(1, 500);
        RuleFor(exercise => exercise.RestSeconds).InclusiveBetween(0, 3600).When(exercise => exercise.RestSeconds.HasValue);
        RuleFor(exercise => exercise.SortOrder).GreaterThanOrEqualTo(0);
        RuleFor(exercise => exercise.Notes).MaximumLength(500);
    }
}

public sealed class CreateWorkoutPlanDtoValidator : AbstractValidator<CreateWorkoutPlanDto>
{
    public CreateWorkoutPlanDtoValidator()
    {
        RuleFor(plan => plan.MemberId).GreaterThan(0);
        RuleFor(plan => plan.TrainerId).GreaterThan(0).When(plan => plan.TrainerId.HasValue);
        RuleFor(plan => plan.Name).NotEmpty().MaximumLength(180);
        RuleFor(plan => plan.Goal).MaximumLength(300);
        RuleFor(plan => plan.StartDate).NotEmpty();
        RuleFor(plan => plan.EndDate).GreaterThan(plan => plan.StartDate).When(plan => plan.EndDate.HasValue);
        RuleFor(plan => plan.Notes).MaximumLength(1000);
        RuleFor(plan => plan.Exercises).NotEmpty();
        RuleForEach(plan => plan.Exercises).SetValidator(new WorkoutPlanExerciseInputDtoValidator());
    }
}

public sealed class UpdateWorkoutPlanDtoValidator : AbstractValidator<UpdateWorkoutPlanDto>
{
    public UpdateWorkoutPlanDtoValidator()
    {
        RuleFor(plan => plan.MemberId).GreaterThan(0);
        RuleFor(plan => plan.TrainerId).GreaterThan(0).When(plan => plan.TrainerId.HasValue);
        RuleFor(plan => plan.Name).NotEmpty().MaximumLength(180);
        RuleFor(plan => plan.Goal).MaximumLength(300);
        RuleFor(plan => plan.StartDate).NotEmpty();
        RuleFor(plan => plan.EndDate).GreaterThan(plan => plan.StartDate).When(plan => plan.EndDate.HasValue);
        RuleFor(plan => plan.Notes).MaximumLength(1000);
        RuleFor(plan => plan.Exercises).NotEmpty();
        RuleForEach(plan => plan.Exercises).SetValidator(new WorkoutPlanExerciseInputDtoValidator());
    }
}
