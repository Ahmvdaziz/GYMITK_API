using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Payments;
using Microsoft.AspNetCore.Mvc;

namespace GYMAPI.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController(IPaymentService payments) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<PaymentDto>>> List(CancellationToken cancellationToken) =>
        Ok(await payments.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentDto>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await payments.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<PaymentDto>> Create(
        CreatePaymentDto dto,
        CancellationToken cancellationToken)
    {
        var payment = await payments.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PaymentDto>> Update(
        int id,
        UpdatePaymentDto dto,
        CancellationToken cancellationToken) =>
        Ok(await payments.UpdateAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await payments.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
