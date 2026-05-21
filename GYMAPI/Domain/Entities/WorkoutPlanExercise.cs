using GYMAPI.Domain.Common;

namespace GYMAPI.Domain.Entities;

public sealed class WorkoutPlanExercise : BaseEntity
{
    public int WorkoutPlanId { get; set; }
    public WorkoutPlan WorkoutPlan { get; set; } = null!;
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public DayOfWeek DayOfWeek { get; set; }
    public int Sets { get; set; }
    public int Reps { get; set; }
    public int? RestSeconds { get; set; }
    public int SortOrder { get; set; }
    public string? Notes { get; set; }
}
