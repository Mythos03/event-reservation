using EventReservation.Core.DTOs;
using EventReservation.Core.Models;
using EventReservation.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation.Be.Controllers;

[Microsoft.AspNetCore.Components.Route("api/[controller]")]
[ApiController]
public class PaymentController(IPaymentService paymentService) : ControllerBase
{
    [HttpPut("{paymentId:guid}")]
    public async Task<ActionResult<Payment>> UpdatePayment(PaymentRequestDto paymentRequestDto, Guid paymentId)
    {
        await paymentService.UpdatePaymentAsync(paymentRequestDto, paymentId);
        return CreatedAtAction(nameof(GetPayment), new {paymentId = paymentId}, paymentRequestDto);
    }

    [HttpGet("{paymentId:guid}")]
    public async Task<ActionResult<Payment>> GetPayment(Guid paymentId)
    {
        var payment = await paymentService.GetByIdAsync(paymentId);
        return Ok(payment);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePayment(Guid id)
    {
        await paymentService.DeletePaymentAsync(id);
        return NoContent();
    }
}