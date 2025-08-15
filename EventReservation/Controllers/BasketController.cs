using EventReservation_BE.DTOs;
using EventReservation_BE.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation_BE.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BasketController : ControllerBase
{
    private readonly IBasketService _basketService;

    public BasketController(IBasketService basketService)
    {
        _basketService = basketService;
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BasketResponseDto>> GetBasket(Guid id)
    {
        var basket = await _basketService.GetBasketAsync(id);
        return Ok(basket);
    }

    [HttpPost]
    public async Task<ActionResult<BasketResponseDto>> CreateBasket(BasketRequestDto basketRequestDto)
    {
        var createdBasket = await _basketService.CreateBasketAsync(basketRequestDto);
        return CreatedAtAction(nameof(GetBasket), new {id = createdBasket.Id}, createdBasket);
    }
    
    [HttpPut]
    public async Task<ActionResult> AddSeatsToBasket(AddSeatsToBasketDto addSeatsToBasketDto)
    {
        await _basketService.AddSeatsToBasketAsync(addSeatsToBasketDto);
        return NoContent();
    }
    
    [HttpPost("{basketId:guid}/reserve")]
    public async Task<ActionResult<List<ReservationResponseDto>>> ReserveSeatsInBasket(Guid basketId)
    {
        try
        {
            var reservations = await _basketService.ReserveSeatsInBasket(basketId);
            return Ok(reservations);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }
    
    //TODO: FIX foreing key constraint
}