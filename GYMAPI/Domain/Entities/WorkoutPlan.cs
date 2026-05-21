using GYMAPI.Domain.Common;

namespace GYMAPI.Domain.Entities;

public sealed class WorkoutPlan : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Goal { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Notes { get; set; }
    public ICollection<WorkoutPlanExercise> Exercises { get; set; } = new List<WorkoutPlanExercise>();
}
