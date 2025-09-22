using EventReservation.Core.Enums;

namespace EventReservation.Core.DTOs;

public class SeatResponseDto
{
    public Guid Id { get; set; }
    public int SeatNumber { get; set; }
    public SeatStatus SeatStatus { get; set; }
}