using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Members;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/members")]
public sealed class MembersController(IMemberService members) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<MemberDto>>> List(CancellationToken cancellationToken) =>
        Ok(await members.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await members.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create(
        CreateMemberDto dto,
        CancellationToken cancellationToken)
    {
        var member = await members.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MemberDto>> Update(
        int id,
        UpdateMemberDto dto,
        CancellationToken cancellationToken) =>
        Ok(await members.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await members.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:int}/trainer")]
    public async Task<ActionResult<MemberDto>> AssignTrainer(
        int id,
        AssignTrainerDto dto,
        CancellationToken cancellationToken) =>
        Ok(await members.AssignTrainerAsync(id, dto, cancellationToken));
}
