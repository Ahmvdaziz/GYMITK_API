using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Contracts.Persistence;

public interface IWorkoutPlanRepository : IRepository<WorkoutPlan>
{
    Task<IReadOnlyCollection<WorkoutPlan>> ListWithExercisesAsync(CancellationToken cancellationToken = default);
    Task<WorkoutPlan?> GetWithExercisesAsync(int id, CancellationToken cancellationToken = default);
}
