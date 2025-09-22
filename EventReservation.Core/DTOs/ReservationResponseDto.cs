namespace EventReservation.Core.DTOs;

public class ReservationResponseDto
{
    public Guid Id { get; set; }
    public DateTime ReservationDate { get; set; }
    public Guid SeatId { get; set; }
}