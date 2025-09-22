using EventReservation.Core.DTOs;
using EventReservation.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventReservation.Be.Controllers;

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
}