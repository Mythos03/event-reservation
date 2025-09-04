using EventReservation_BE.DTOs;
using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface ISeatService
{
    Task<IEnumerable<Seat>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Seat?> GetByIdAsync(Guid id);
    
    Task<Seat> CreateSeatAsync(SeatRequestDto seatRequestDto);
    
    Task CreateSeatRangeAsync(IEnumerable<Seat> seats);
    
    Task UpdateAsync(Seat seat);
    
    Task UpdateRangeAsync(IEnumerable<Seat> seats);
    Task DeleteSeatAsync(Guid id);
}