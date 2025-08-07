using EventReservation_BE.Models;

namespace EventReservation_BE.Services;

public interface ISeatService
{
    Task<IEnumerable<Seat>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Seat?> GetByIdAsync(Guid id);
    
    Task CreateAsync(Seat seat);
    
    Task CreateRangeAsync(IEnumerable<Seat> seats);
    
    Task UpdateAsync(Seat seat);
}