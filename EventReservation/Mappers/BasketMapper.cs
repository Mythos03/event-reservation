using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Mappers;

public class BasketMapper
{
    public static Basket MapBasketRequestDtoToBasket(BasketRequestDto dto)
    {
        return new Basket
        {
            Seats = new List<Seat>(),
            BasketCreationDate = DateTime.UtcNow,
        };
    }

    public static BasketResponseDto MapBasketToBasketResponseDto(Basket basket)
    {
        return new BasketResponseDto
        {
            Id = basket.Id,
            BasketCreationDate = basket.BasketCreationDate,
            Seats = basket.Seats.Select(SeatMapper.MapToSeatResponseDto)
        };
    }
}