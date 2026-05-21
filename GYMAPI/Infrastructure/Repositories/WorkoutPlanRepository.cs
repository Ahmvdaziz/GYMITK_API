using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Domain.Entities;
using GYMAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYMAPI.Infrastructure.Repositories;

public sealed class WorkoutPlanRepository(GymDbContext dbContext)
    : Repository<WorkoutPlan>(dbContext), IWorkoutPlanRepository
{
    public async Task<IReadOnlyCollection<WorkoutPlan>> ListWithExercisesAsync(
        CancellationToken cancellationToken = default) =>
        await DbContext.WorkoutPlans
            .AsNoTracking()
            .Include(plan => plan.Exercises)
            .OrderBy(plan => plan.Id)
            .ToListAsync(cancellationToken);

    public Task<WorkoutPlan?> GetWithExercisesAsync(int id, CancellationToken cancellationToken = default) =>
        DbContext.WorkoutPlans
            .Include(plan => plan.Exercises)
            .FirstOrDefaultAsync(plan => plan.Id == id, cancellationToken);
}
