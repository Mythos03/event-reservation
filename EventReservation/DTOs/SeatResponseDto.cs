namespace EventReservation_BE.DTOs;

public class SeatResponseDto
{
    public Guid Id { get; set; }
    public int SeatNumber { get; set; }
    public bool IsReserved { get; set; }
}