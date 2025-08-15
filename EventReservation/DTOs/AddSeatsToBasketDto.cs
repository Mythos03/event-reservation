namespace EventReservation_BE.DTOs;

public class AddSeatsToBasketDto
{
    public Guid BasketId { get; set; }

    public List<Guid> SeatIds { get; set; } = [];
}