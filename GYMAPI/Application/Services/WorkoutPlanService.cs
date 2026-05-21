using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.WorkoutPlans;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class WorkoutPlanService(
    IWorkoutPlanRepository workoutPlans,
    IRepository<Member> members,
    IRepository<Trainer> trainers,
    IRepository<Exercise> exercises,
    IMapper mapper)
    : IWorkoutPlanService
{
    public async Task<IReadOnlyCollection<WorkoutPlanDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var plans = await workoutPlans.ListWithExercisesAsync(cancellationToken);
        return mapper.Map<IReadOnlyCollection<WorkoutPlanDto>>(plans);
    }

    public async Task<WorkoutPlanDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await GetPlanAsync(id, cancellationToken);
        return mapper.Map<WorkoutPlanDto>(plan);
    }

    public async Task<WorkoutPlanDto> CreateAsync(
        CreateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default)
    {
        await EnsureReferencesExistAsync(dto.MemberId, dto.TrainerId, dto.Exercises, cancellationToken);

        var plan = mapper.Map<WorkoutPlan>(dto);
        ReplaceExercises(plan, dto.Exercises);

        await workoutPlans.AddAsync(plan, cancellationToken);
        await workoutPlans.SaveChangesAsync(cancellationToken);

        return mapper.Map<WorkoutPlanDto>(plan);
    }

    public async Task<WorkoutPlanDto> UpdateAsync(
        int id,
        UpdateWorkoutPlanDto dto,
        CancellationToken cancellationToken = default)
    {
        var plan = await GetPlanAsync(id, cancellationToken);
        await EnsureReferencesExistAsync(dto.MemberId, dto.TrainerId, dto.Exercises, cancellationToken);

        mapper.Map(dto, plan);
        ReplaceExercises(plan, dto.Exercises);
        workoutPlans.Update(plan);
        await workoutPlans.SaveChangesAsync(cancellationToken);

        return mapper.Map<WorkoutPlanDto>(plan);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var plan = await GetPlanAsync(id, cancellationToken);
        workoutPlans.Remove(plan);
        await workoutPlans.SaveChangesAsync(cancellationToken);
    }

    private async Task<WorkoutPlan> GetPlanAsync(int id, CancellationToken cancellationToken) =>
        await workoutPlans.GetWithExercisesAsync(id, cancellationToken)
        ?? throw new NotFoundException($"WorkoutPlan with id {id} was not found.");

    private async Task EnsureReferencesExistAsync(
        int memberId,
        int? trainerId,
        IEnumerable<WorkoutPlanExerciseInputDto> exerciseRows,
        CancellationToken cancellationToken)
    {
        if (!await members.ExistsAsync(memberId, cancellationToken))
        {
            throw new NotFoundException($"Member with id {memberId} was not found.");
        }

        if (trainerId.HasValue && !await trainers.ExistsAsync(trainerId.Value, cancellationToken))
        {
            throw new NotFoundException($"Trainer with id {trainerId.Value} was not found.");
        }

        foreach (var exerciseId in exerciseRows.Select(row => row.ExerciseId).Distinct())
        {
            if (!await exercises.ExistsAsync(exerciseId, cancellationToken))
            {
                throw new NotFoundException($"Exercise with id {exerciseId} was not found.");
            }
        }
    }

    private void ReplaceExercises(WorkoutPlan plan, IEnumerable<WorkoutPlanExerciseInputDto> exerciseRows)
    {
        plan.Exercises.Clear();

        foreach (var row in exerciseRows.OrderBy(row => row.DayOfWeek).ThenBy(row => row.SortOrder))
        {
            plan.Exercises.Add(mapper.Map<WorkoutPlanExercise>(row));
        }
    }
}
