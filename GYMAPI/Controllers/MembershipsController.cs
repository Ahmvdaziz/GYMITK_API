using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Memberships;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/memberships")]
public sealed class MembershipsController(IMembershipService memberships) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<MembershipDto>>> List(CancellationToken cancellationToken) =>
        Ok(await memberships.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MembershipDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await memberships.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<MembershipDto>> Create(
        CreateMembershipDto dto,
        CancellationToken cancellationToken)
    {
        var membership = await memberships.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = membership.Id }, membership);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MembershipDto>> Update(
        int id,
        UpdateMembershipDto dto,
        CancellationToken cancellationToken) =>
        Ok(await memberships.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await memberships.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
