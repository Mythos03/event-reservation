using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Mappers;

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