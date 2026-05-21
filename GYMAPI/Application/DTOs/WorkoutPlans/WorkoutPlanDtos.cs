namespace GYMAPI.Application.DTOs.WorkoutPlans;

public sealed record WorkoutPlanExerciseDto(
    int Id,
    int ExerciseId,
    DayOfWeek DayOfWeek,
    int Sets,
    int Reps,
    int? RestSeconds,
    int SortOrder,
    string? Notes);

public sealed record WorkoutPlanExerciseInputDto(
    int ExerciseId,
    DayOfWeek DayOfWeek,
    int Sets,
    int Reps,
    int? RestSeconds,
    int SortOrder,
    string? Notes);

public sealed record WorkoutPlanDto(
    int Id,
    int MemberId,
    int? TrainerId,
    string Name,
    string? Goal,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Notes,
    IReadOnlyCollection<WorkoutPlanExerciseDto> Exercises);

public sealed record CreateWorkoutPlanDto(
    int MemberId,
    int? TrainerId,
    string Name,
    string? Goal,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Notes,
    ICollection<WorkoutPlanExerciseInputDto> Exercises);

public sealed record UpdateWorkoutPlanDto(
    int MemberId,
    int? TrainerId,
    string Name,
    string? Goal,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Notes,
    ICollection<WorkoutPlanExerciseInputDto> Exercises);
