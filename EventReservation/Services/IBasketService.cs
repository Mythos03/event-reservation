using EventReservation_BE.DTOs;

namespace EventReservation_BE.Services;

public interface IBasketService
{
    Task<BasketResponseDto?> GetBasketAsync(Guid id);
    
    Task<BasketResponseDto> CreateBasketAsync(BasketRequestDto basketRequestDto);
    
    Task AddSeatsToBasketAsync(AddSeatsToBasketDto addSeatsToBasketDto);
    
    //Task<List<ReservationResponseDto>> ReserveSeatsInBasket(Guid basketId);
}