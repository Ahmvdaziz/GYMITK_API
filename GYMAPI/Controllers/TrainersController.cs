using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/trainers")]
public sealed class TrainersController(ITrainerService trainers) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<TrainerDto>>> List(CancellationToken cancellationToken) =>
        Ok(await trainers.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrainerDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await trainers.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<TrainerDto>> Create(
        CreateTrainerDto dto,
        CancellationToken cancellationToken)
    {
        var trainer = await trainers.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = trainer.Id }, trainer);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TrainerDto>> Update(
        int id,
        UpdateTrainerDto dto,
        CancellationToken cancellationToken) =>
        Ok(await trainers.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await trainers.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
