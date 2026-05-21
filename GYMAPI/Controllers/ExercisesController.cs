using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Exercises;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/exercises")]
public sealed class ExercisesController(IExerciseService exercises) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ExerciseDto>>> List(CancellationToken cancellationToken) =>
        Ok(await exercises.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await exercises.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(
        CreateExerciseDto dto,
        CancellationToken cancellationToken)
    {
        var exercise = await exercises.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, exercise);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> Update(
        int id,
        UpdateExerciseDto dto,
        CancellationToken cancellationToken) =>
        Ok(await exercises.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await exercises.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
