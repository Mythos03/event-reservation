using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface ISeatRepository
{
    Task<IEnumerable<Seat>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Seat?> GetByIdAsync(Guid id);
    
    Task AddAsync(Seat seat);
    
    Task AddRangeAsync(IEnumerable<Seat> seats);
    
    Task UpdateAsync(Seat seat);
    Task UpdateRangeAsync(IEnumerable<Seat> seats);
    Task DeleteAsync(Seat seat);
    Task<List<Seat>> GetSeatsByIdsAsync(List<Guid> seatIds);
}