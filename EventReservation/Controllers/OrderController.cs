using EventReservation.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation.Be.Controllers;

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
            
            Console.WriteLine($"---> Successfully created Order ID: {orderId}. Returning HTTP 201 Created.");
            
            return Created($"/api/Order/{orderId}", new { OrderId = orderId });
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteOrder(Guid id)
    {
        try
        {
            var result = await _orderService.DeleteOrderAsync(id);
            if (!result)
            {
                return NotFound($"Order with ID {id} not found.");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An internal error occurred while deleting the order.");
        }
    }
}