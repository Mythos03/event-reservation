using EventReservation_BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation_BE.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("create-from-basket/{basketId:guid}")]
    public async Task<IActionResult> CreateOrderFromBasket(Guid basketId)
    {
        try
        {
            var orderId = await _orderService.CreateOrderFromBasketAsync(basketId);
            return Ok(new { OrderId = orderId });
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An internal error occurred while creating the order.");
        }
    }
}