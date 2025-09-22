using EventReservation.Core.DTOs;
using EventReservation.Core.Models;

namespace EventReservation.Core.Services;

public interface ISeatService
{
    Task<IEnumerable<SeatResponseDto>> GetAllByEventIdAsync(Guid eventId);
    
    Task<SeatResponseDto?> GetByIdAsync(Guid id);

    public Task<Seat?> GetSeatEntityByIdAsync(Guid id);
    
    Task<Seat> CreateSeatAsync(SeatRequestDto seatRequestDto);
    
    Task CreateSeatRangeAsync(IEnumerable<Seat> seats);
    
    Task UpdateAsync(Seat seat);
    
    Task UpdateRangeAsync(IEnumerable<Seat> seats);
    Task DeleteSeatAsync(Guid id);
}