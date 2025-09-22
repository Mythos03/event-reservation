using EventReservation.Core.DTOs;
using EventReservation.Core.Enums;
using EventReservation.Core.Models;

namespace EventReservation.Core.Mappers;

public class SeatMapper
{
    public static Seat MapToSeat(SeatRequestDto dto)
    {
        return new Seat
        {
            Id = Guid.NewGuid(),
            SeatNumber = dto.SeatNumber,
            EventId = dto.EventId,
            SeatStatus = SeatStatus.FREE,
        };
    }
    
    public static SeatResponseDto MapToSeatResponseDto(Seat @seat)
    {
        return new SeatResponseDto
        {
            Id = @seat.Id,
            SeatNumber = @seat.SeatNumber,
            SeatStatus = @seat.SeatStatus,
        };
    }
}