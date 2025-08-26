using EventReservation_BE.Models;

namespace EventReservation_BE.Data.Repositories;

public interface IReservationRepository
{
    Task<IEnumerable<Reservation>> GetAllByEventIdAsync(Guid eventId);
    
    Task<Reservation?> GetByIdAsync(Guid id);
    
    Task AddAsync(Reservation reservation);
    
    Task <IEnumerable<Reservation>> GetUnpaidReservationsCloseToEventStart(TimeSpan beforeStart);
    
    Task DeleteRangeAsync(IEnumerable<Reservation> reservations);
}