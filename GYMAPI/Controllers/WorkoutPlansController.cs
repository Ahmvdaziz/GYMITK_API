using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.WorkoutPlans;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/workout-plans")]
public sealed class WorkoutPlansController(IWorkoutPlanService workoutPlans) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WorkoutPlanDto>>> List(CancellationToken cancellationToken) =>
        Ok(await workoutPlans.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutPlanDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await workoutPlans.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<WorkoutPlanDto>> Create(
        CreateWorkoutPlanDto dto,
        CancellationToken cancellationToken)
    {
        var workoutPlan = await workoutPlans.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = workoutPlan.Id }, workoutPlan);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutPlanDto>> Update(
        int id,
        UpdateWorkoutPlanDto dto,
        CancellationToken cancellationToken) =>
        Ok(await workoutPlans.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await workoutPlans.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
