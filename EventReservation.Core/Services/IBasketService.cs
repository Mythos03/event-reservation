using EventReservation.Core.DTOs;

namespace EventReservation.Core.Services;

public interface IBasketService
{
    Task<BasketResponseDto?> GetBasketAsync(Guid id);
    
    Task<BasketResponseDto> CreateBasketAsync(BasketRequestDto basketRequestDto);
    
    Task AddSeatsToBasketAsync(AddSeatsToBasketDto addSeatsToBasketDto);
    
    //Task<List<ReservationResponseDto>> ReserveSeatsInBasket(Guid basketId);
}