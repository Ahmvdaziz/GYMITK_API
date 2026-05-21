namespace GYMAPI.Application.DTOs.Exercises;

public sealed record ExerciseDto(
    int Id,
    string Name,
    string MuscleGroup,
    string? Equipment,
    string Instructions,
    bool IsActive);

public sealed record CreateExerciseDto(
    string Name,
    string MuscleGroup,
    string? Equipment,
    string Instructions,
    bool IsActive);

public sealed record UpdateExerciseDto(
    string Name,
    string MuscleGroup,
    string? Equipment,
    string Instructions,
    bool IsActive);
