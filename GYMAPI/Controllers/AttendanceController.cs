using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Attendance;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/attendance")]
public sealed class AttendanceController(IAttendanceService attendance) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AttendanceRecordDto>>> List(CancellationToken cancellationToken) =>
        Ok(await attendance.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttendanceRecordDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await attendance.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AttendanceRecordDto>> Create(
        CreateAttendanceRecordDto dto,
        CancellationToken cancellationToken)
    {
        var record = await attendance.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AttendanceRecordDto>> Update(
        int id,
        UpdateAttendanceRecordDto dto,
        CancellationToken cancellationToken) =>
        Ok(await attendance.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await attendance.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
