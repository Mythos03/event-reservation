using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Mappers;

public class ReservationMapper
{
    public static Reservation MapToReservation(ReservationRequestDto dto)
    {
        return new Reservation
        {
            Id = Guid.NewGuid(),
            ReservationDate = DateTime.UtcNow,
            SeatId = dto.SeatId,
        };
    }

    public static ReservationResponseDto MapToReservationResponseDto(Reservation reservation)
    {
        return new ReservationResponseDto
        {
            Id = reservation.Id,
            ReservationDate = reservation.ReservationDate,
            SeatId = reservation.SeatId,
        };
    }
}