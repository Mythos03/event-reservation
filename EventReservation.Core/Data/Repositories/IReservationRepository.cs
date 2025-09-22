using EventReservation.Core.Models;

namespace EventReservation.Core.Data.Repositories;

public interface IReservationRepository
{
    Task<IEnumerable<Reservation>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Reservation?> GetByIdAsync(Guid id);
    
    Task AddAsync(Reservation reservation);
    
    Task <List<Reservation>> GetUnpaidReservationsCloseToEventStart(TimeSpan beforeStart);
    
    Task DeleteRangeAsync(IEnumerable<Reservation> reservations);
    
    Task DeleteAsync(Reservation reservation);
}