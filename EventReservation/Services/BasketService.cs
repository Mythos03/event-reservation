using EventReservation_BE.Data.Repositories;
using EventReservation_BE.DTOs;
using EventReservation_BE.Enums;
using EventReservation_BE.Mappers;

namespace EventReservation_BE.Services;

public class BasketService : IBasketService
{
    private readonly IBasketRepository _basketRepository;
    private readonly ISeatService _seatService;
    
    public BasketService(IBasketRepository basketRepository, ISeatService seatService)
    {
        _basketRepository = basketRepository;
        _seatService = seatService;
    }
    
    public async Task<BasketResponseDto?> GetBasketAsync(Guid id)
    {
        var resBasket = await _basketRepository.GetBasketAsync(id);
        return resBasket == null ? null : BasketMapper.MapToBasketResponseDto(resBasket);
    }

    public async Task<BasketResponseDto> CreateBasketAsync(BasketRequestDto basketRequestDto)
    {
        var newBasket = BasketMapper.MapToBasket(basketRequestDto);
        
        var seat = await _seatService.GetByIdAsync(basketRequestDto.SeatId);
        if (seat != null)
        {
            seat.SeatStatus = SeatStatus.IN_BASKET;
            seat.BasketId = newBasket.Id;
        }

        await _basketRepository.AddBasketAsync(newBasket);
        
        await _seatService.UpdateAsync(seat!);
        
        return BasketMapper.MapToBasketResponseDto(newBasket);
    }

    public async Task AddSeatsToBasketAsync(AddSeatsToBasketDto addSeatsToBasketDto)
    {
        var basket = await _basketRepository.GetBasketAsync(addSeatsToBasketDto.BasketId);

        if (basket == null)
        {
            throw new ArgumentException("Basket not found", nameof(addSeatsToBasketDto.BasketId));
        }

        foreach (var seatId in addSeatsToBasketDto.SeatIds)
        {
            var seat = await _seatService.GetByIdAsync(seatId);
            if (seat == null)
            {
                continue;
            }
            
            seat.SeatStatus = SeatStatus.IN_BASKET;
            await _seatService.UpdateAsync(seat);
            
            basket.Seats.Add(seat);
        }
        await _basketRepository.UpdateBasketAsync(basket);
    }
}