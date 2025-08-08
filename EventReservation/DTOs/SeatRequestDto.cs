namespace EventReservation_BE.DTOs;

public class SeatRequestDto
{
    public int SeatNumber { get; set; }
    
    public Guid EventId { get; set; }
    
    public bool IsReserved { get; set; }
}