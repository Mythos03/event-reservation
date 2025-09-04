using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface IReservationService
{
    Task<IEnumerable<ReservationResponseDto>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Reservation?> GetByIdAsync(Guid id);
    
    Task<ReservationResponseDto> CreateReservationAsync(ReservationRequestDto reservationRequestDto);
    Task DeleteReservationAsync(Guid id);
}