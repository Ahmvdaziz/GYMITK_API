using GYMAPI.Domain.Common;

namespace GYMAPI.Domain.Entities;

public sealed class Exercise : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = string.Empty;
    public string? Equipment { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<WorkoutPlanExercise> WorkoutPlanExercises { get; set; } = new List<WorkoutPlanExercise>();
}
