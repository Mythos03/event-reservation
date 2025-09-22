using EventReservation.Core.Enums;

namespace EventReservation.Core.DTOs;

public class SeatRequestDto
{
    public int SeatNumber { get; set; }
    
    public Guid EventId { get; set; }
    
    public SeatStatus SeatStatus { get; set; }
}