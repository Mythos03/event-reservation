using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public interface IReservationService
{
    Task<IEnumerable<ReservationResponseDto>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Reservation?> GetByIdAsync(Guid id);
    
    Task<ReservationResponseDto> CreateReservationAsync(ReservationRequestDto reservationRequestDto);
    Task DeleteReservationAsync(Guid id);
}